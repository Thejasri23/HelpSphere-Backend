        // HelpSphere.Application/Services/TicketService.cs
        using HelpSphere.Application.Common;
        using HelpSphere.Application.Common.Exceptions;
        using HelpSphere.Application.Common.Mapping;
        using HelpSphere.Application.DTOs.Tickets;
        using HelpSphere.Application.Interfaces.Persistence;
        using HelpSphere.Application.Interfaces.Services;
        using HelpSphere.Domain.Entities;
        using HelpSphere.Domain.Enums;

        namespace HelpSphere.Application.Services;

        public class TicketService(
            ITicketRepository ticketRepository,
            ITicketCategoryRepository categoryRepository,
            ITicketStatusRepository statusRepository,
            IUserRepository userRepository,
            ITrackingIdGenerator trackingIdGenerator,
            INotificationService notificationService,
            IEmailService emailService)
        {
            public async Task<TicketDetailDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
            {
                var category = await categoryRepository.GetByIdWithCustomFieldsAsync(request.CategoryId, ct)
                    ?? throw new NotFoundException(nameof(TicketCategory), request.CategoryId);

                var raiser = await userRepository.GetByIdAsync(request.RaisedByUserId, ct)
                    ?? throw new NotFoundException(nameof(User), request.RaisedByUserId);

                var defaultStatus = await statusRepository.GetDefaultNewStatusAsync(ct);

                var priorityId = request.PriorityId ?? category.DefaultPriorityId
                    ?? throw new ValidationException(new Dictionary<string, string[]>
                    {
                        ["priorityId"] = ["Priority is required when the category has no default priority."]
                    });

                var dueDate = category.DefaultDueDateDays.HasValue
                    ? DateTime.UtcNow.AddDays(category.DefaultDueDateDays.Value)
                    : (DateTime?)null;

                var ticket = new Ticket(
                    trackingIdGenerator.Generate(), request.Subject, TicketSource.WebPortal,
                    request.RaisedByUserId, defaultStatus.Id, priorityId, request.CategoryId, dueDate);

                ticket.AddReply(request.RaisedByUserId, request.Message, isStaffReply: false);

                if (request.CustomFieldValues is not null)
                {
                    foreach (var (fieldId, value) in request.CustomFieldValues)
                        ticket.SetCustomFieldValue(fieldId, value);
                }

                await ticketRepository.AddAsync(ticket, ct);
                await ticketRepository.SaveChangesAsync(ct);

                var saved = await ticketRepository.GetByIdWithDetailsAsync(ticket.Id, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticket.Id);

                await emailService.SendTemplateAsync(raiser.Email, "new_ticket", new
                {
                    TrackingId = saved.TrackingId,
                    Subject = saved.Subject
                }, ct);

                if (category.AutoAssign)
                    await notificationService.NotifyRoleAsync("Staff", "TicketCreated", saved.ToSummaryDto(), ct);

                return saved.ToDetailDto();
            }

            public async Task<TicketDetailDto> GetByIdAsync(int id, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(id, ct)
                    ?? throw new NotFoundException(nameof(Ticket), id);
                return ticket.ToDetailDto();
            }

            public async Task<PagedResult<TicketSummaryDto>> GetPagedAsync(
                TicketFilterParams filter, CancellationToken ct = default)
            {
                var paged = await ticketRepository.GetPagedAsync(filter, ct);
                return new PagedResult<TicketSummaryDto>
                {
                    Items = paged.Items.Select(t => t.ToSummaryDto()).ToList(),
                    TotalCount = paged.TotalCount,
                    Page = paged.Page,
                    PageSize = paged.PageSize
                };
            }

            public async Task<TicketDetailDto> AssignAsync(AssignTicketRequest request, CancellationToken ct = default) =>
                await AssignAsync(request.TicketId, request.AssigneeUserId, request.AssignedByUserId, ct);

            public async Task<TicketDetailDto> AssignAsync(
                int ticketId, int assigneeUserId, int assignedByUserId, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                var assignee = await userRepository.GetByIdAsync(assigneeUserId, ct)
                    ?? throw new NotFoundException(nameof(User), assigneeUserId);

                ticket.AssignTo(assigneeUserId, assignedByUserId);

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);

                await notificationService.NotifyUserAsync(assignee.Id, "TicketAssigned", ticket.ToSummaryDto(), ct);

                return ticket.ToDetailDto();
            }

            public async Task<TicketDetailDto> ChangeStatusAsync(ChangeTicketStatusRequest request, CancellationToken ct = default) =>
                await ChangeStatusAsync(request.TicketId, request.NewStatusId, ct);

            public async Task<TicketDetailDto> ChangeStatusAsync(
                int ticketId, int newStatusId, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                var newStatus = await statusRepository.GetByIdAsync(newStatusId, ct)
                    ?? throw new NotFoundException(nameof(TicketStatus), newStatusId);

                ticket.ChangeStatus(newStatus.Id, newStatus.IsResolvedState);

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);

                if (newStatus.IsResolvedState)
                {
                    await emailService.SendTemplateAsync(ticket.RaisedBy.Email, "ticket_resolved", new
                    {
                        TrackingId = ticket.TrackingId
                    }, ct);
                }

                await notificationService.NotifyUserAsync(ticket.RaisedByUserId, "TicketStatusChanged", ticket.ToSummaryDto(), ct);

                return ticket.ToDetailDto();
            }
            public async Task<TicketDetailDto> CloseTicketAsync(
            int ticketId,
            int currentUserId,
            bool isAdministrator,
            CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                if (!isAdministrator && ticket.RaisedByUserId != currentUserId)
                    throw new ForbiddenException("Only the ticket owner can close this ticket.");

                if (ticket.ResolvedAt is null)
                    throw new ValidationException(new Dictionary<string, string[]>
                    {
                        ["ticket"] = ["This ticket must be resolved before it can be closed."]
                    });

                if (ticket.ClosedAt is not null)
                    throw new ValidationException(new Dictionary<string, string[]>
                    {
                        ["ticket"] = ["This ticket is already closed."]
                    });

                // The ticket is already in the Resolved status.
                // Closing it only records the ClosedAt timestamp.
                ticket.Close(DateTime.UtcNow);

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);

                if (ticket.AssigneeId.HasValue)
                {
                    await notificationService.NotifyUserAsync(
                        ticket.AssigneeId.Value,
                        "TicketClosedByCustomer",
                        new
                        {
                            ticket.TrackingId,
                            ticket.Subject
                        },
                        ct);
                }

                return ticket.ToDetailDto();
            }

            public async Task<TicketDetailDto> ChangePriorityAsync(
                int ticketId, int newPriorityId, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                ticket.ChangePriority(newPriorityId);

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);

                return ticket.ToDetailDto();
            }

            public async Task<TicketReplyDto> AddReplyAsync(AddTicketReplyRequest request, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdWithDetailsAsync(request.TicketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

                var author = await userRepository.GetByIdAsync(request.AuthorUserId, ct)
                    ?? throw new NotFoundException(nameof(User), request.AuthorUserId);

                var reply = ticket.AddReply(request.AuthorUserId, request.Message, request.IsStaffReply);

                TicketAttachment? attachment = null;
                if (!string.IsNullOrWhiteSpace(request.AttachmentUrl))
                {
                    attachment = new TicketAttachment(
                        ticket.Id, request.AttachmentFileName ?? "attachment",
                        request.AttachmentUrl, request.AttachmentSizeInBytes ?? 0,
                        request.AttachmentContentType ?? "application/octet-stream", reply.Id);
                    ticket.AddAttachment(attachment);
                }

                if (request.MarkAsResolved)
                {
                    var resolvedStatus = await statusRepository.GetResolvedStatusAsync(ct);
                    ticket.ChangeStatus(resolvedStatus.Id, isResolvedState: true);
                }

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);

                var notifyUserId = request.IsStaffReply ? ticket.RaisedByUserId : ticket.AssigneeId;
                if (notifyUserId.HasValue)
                    await notificationService.NotifyUserAsync(notifyUserId.Value, "NewTicketReply",
                        new { ticket.TrackingId, request.Message }, ct);

                var recipientEmail = request.IsStaffReply ? ticket.RaisedBy.Email : ticket.Assignee?.Email;
                if (!string.IsNullOrWhiteSpace(recipientEmail))
                {
                    await emailService.SendTemplateAsync(recipientEmail, "new_reply", new
                    {
                        ticket.TrackingId,
                        request.Message
                    }, ct);
                }

                return reply.ToDto(attachment);
            }

            public async Task AddTimeWorkedAsync(int ticketId, TimeSpan duration, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                ticket.AddTimeWorked(duration);

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);
            }

            public async Task DeleteAsync(int ticketId, CancellationToken ct = default)
            {
                var ticket = await ticketRepository.GetByIdAsync(ticketId, ct)
                    ?? throw new NotFoundException(nameof(Ticket), ticketId);

                ticket.SoftDelete();

                ticketRepository.Update(ticket);
                await ticketRepository.SaveChangesAsync(ct);
            }
        }