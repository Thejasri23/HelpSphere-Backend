// HelpSphere.Application/Services/TicketLookupService.cs
using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.Common.Mapping;
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Services;

public class TicketLookupService(
    ITicketStatusRepository statusRepository,
    ITicketPriorityRepository priorityRepository,
    ITicketCategoryRepository categoryRepository)
{
    public async Task<List<TicketStatusDto>> GetStatusesAsync(CancellationToken ct = default)
    {
        var statuses = await statusRepository.GetAllAsync(ct);
        var counts = await statusRepository.GetTicketCountsByStatusAsync(ct);

        return statuses.OrderBy(s => s.DisplayOrder)
            .Select(s => s.ToDto(counts.GetValueOrDefault(s.Id, 0)))
            .ToList();
    }

    public async Task<TicketStatusDto> CreateStatusAsync(string name, string color, bool changeableByCustomer,
        bool isResolvedState, int displayOrder, CancellationToken ct = default)
    {
        var status = new TicketStatus(name, color, isBuiltIn: false, changeableByCustomer, isResolvedState, displayOrder);
        await statusRepository.AddAsync(status, ct);
        await statusRepository.SaveChangesAsync(ct);
        return status.ToDto(0);
    }

    public async Task<TicketStatusDto> UpdateStatusAsync(int statusId, string name, string color, CancellationToken ct = default)
    {
        var status = await statusRepository.GetByIdAsync(statusId, ct)
            ?? throw new NotFoundException(nameof(TicketStatus), statusId);

        status.Rename(name);
        status.SetColor(color);

        statusRepository.Update(status);
        await statusRepository.SaveChangesAsync(ct);

        var counts = await statusRepository.GetTicketCountsByStatusAsync(ct);
        return status.ToDto(counts.GetValueOrDefault(status.Id, 0));
    }

    public async Task DeleteStatusAsync(int statusId, CancellationToken ct = default)
    {
        var status = await statusRepository.GetByIdAsync(statusId, ct)
            ?? throw new NotFoundException(nameof(TicketStatus), statusId);

        if (status.IsBuiltIn)
            throw new ForbiddenException("Built-in statuses cannot be deleted.");

        if (await statusRepository.IsInUseAsync(statusId, ct))
            throw new ForbiddenException("Cannot delete a status that is currently assigned to tickets.");

        statusRepository.Remove(status);
        await statusRepository.SaveChangesAsync(ct);
    }

    public async Task<List<TicketPriorityDto>> GetPrioritiesAsync(CancellationToken ct = default)
    {
        var priorities = await priorityRepository.GetAllAsync(ct);
        var counts = await priorityRepository.GetTicketCountsByPriorityAsync(ct);

        return priorities.OrderBy(p => p.Weight)
            .Select(p => p.ToDto(counts.GetValueOrDefault(p.Id, 0)))
            .ToList();
    }

    public async Task<TicketPriorityDto> CreatePriorityAsync(string name, string color, int weight,
        bool selectableByCustomer, CancellationToken ct = default)
    {
        var priority = new TicketPriority(name, color, weight, selectableByCustomer);
        await priorityRepository.AddAsync(priority, ct);
        await priorityRepository.SaveChangesAsync(ct);
        return priority.ToDto(0);
    }

    public async Task DeletePriorityAsync(int priorityId, CancellationToken ct = default)
    {
        var priority = await priorityRepository.GetByIdAsync(priorityId, ct)
            ?? throw new NotFoundException(nameof(TicketPriority), priorityId);

        if (await priorityRepository.IsInUseAsync(priorityId, ct))
            throw new ForbiddenException("Cannot delete a priority that is currently assigned to tickets.");

        priorityRepository.Remove(priority);
        await priorityRepository.SaveChangesAsync(ct);
    }

    public async Task<List<TicketCategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await categoryRepository.GetAllAsync(ct);
        var counts = await categoryRepository.GetTicketCountsByCategoryAsync(ct);

        return categories.Select(c => c.ToDto(counts.GetValueOrDefault(c.Id, 0))).ToList();
    }

    public async Task<TicketCategoryDto> CreateCategoryAsync(string name, bool isPublic,
        int? defaultPriorityId, bool autoAssign, int? defaultDueDateDays, CancellationToken ct = default)
    {
        var category = new TicketCategory(name, isPublic, defaultPriorityId, autoAssign, defaultDueDateDays);
        await categoryRepository.AddAsync(category, ct);
        await categoryRepository.SaveChangesAsync(ct);
        return category.ToDto(0);
    }

    public async Task DeleteCategoryAsync(int categoryId, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(categoryId, ct)
            ?? throw new NotFoundException(nameof(TicketCategory), categoryId);

        if (await categoryRepository.IsInUseAsync(categoryId, ct))
            throw new ForbiddenException("Cannot delete a category that has tickets assigned to it.");

        categoryRepository.Remove(category);
        await categoryRepository.SaveChangesAsync(ct);
    }
}