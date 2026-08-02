// HelpSphere.Infrastructure/Persistence/Seed/DbSeeder.cs
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public const string SystemUsername = "system";
    public const string SystemEmail = "thejasriharirajan@gmail.com";

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        Console.WriteLine("Seeding started...");
        await SeedSystemUserAsync(context, passwordHasher);
        Console.WriteLine("System user seeding done.");
        await SeedStatusesAsync(context);
        Console.WriteLine("Statuses seeding done.");
        await SeedPrioritiesAsync(context);
        Console.WriteLine("Priorities seeding done.");
        await SeedCategoriesAsync(context);
        Console.WriteLine("Categories seeding done.");
        await context.SaveChangesAsync();
        Console.WriteLine("Seeding finished and changes saved.");
    }

    private static async Task SeedSystemUserAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        var exists = await context.Users.AnyAsync(u => u.Username == SystemUsername);
        if (exists) return;

        var anyUsersExist = await context.Users.AnyAsync();
        if (anyUsersExist)
            throw new InvalidOperationException(
                "DbSeeder.SeedSystemUserAsync expected an empty Users table so the System user gets Id=1. " +
                "Found existing users — seeding order has been violated. Fix seeding order before continuing.");

        var hash = passwordHasher.Hash("Kim@123!");

        var systemUser = new User(
            "System",
            SystemEmail,
            SystemUsername,
            hash,
            UserRole.Administrator);

        await context.Users.AddAsync(systemUser);
    }

    private static async Task SeedStatusesAsync(AppDbContext context)
    {
        if (await context.TicketStatuses.AnyAsync()) return;
        Console.WriteLine("Seeding statuses...");

        var statuses = new[]
        {
        new TicketStatus("New", "#2757C2", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: false, displayOrder: 1, isDefaultNew: true),
        new TicketStatus("Waiting Reply", "#F59E0B", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: false, displayOrder: 2),
        new TicketStatus("Replied", "#14B6DB", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: false, displayOrder: 3),
        new TicketStatus("In Progress", "#8B5CF6", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: false, displayOrder: 4),
        new TicketStatus("On Hold", "#FB923C", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: false, displayOrder: 5),
        new TicketStatus("Resolved", "#22C55E", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: true, displayOrder: 6),
        new TicketStatus("Closed", "#5B6472", isBuiltIn: true, isChangeableByCustomer: false,
            isResolvedState: true, displayOrder: 7),
    };

        await context.TicketStatuses.AddRangeAsync(statuses);
        Console.WriteLine("Statuses added.");
    }

    private static async Task SeedPrioritiesAsync(AppDbContext context)
    {
        if (await context.TicketPriorities.AnyAsync()) return;
        Console.WriteLine("Seeding priorities...");

        var priorities = new[]
        {
            new TicketPriority("Low", "#71a5cc", weight: 0, isSelectableByCustomer: true),
            new TicketPriority("Medium", "#3bbb7a", weight: 1, isSelectableByCustomer: true),
            new TicketPriority("High", "#f0c000", weight: 2, isSelectableByCustomer: true),
            new TicketPriority("Critical", "#dc4441", weight: 3, isSelectableByCustomer: false),
        };

        await context.TicketPriorities.AddRangeAsync(priorities);
        Console.WriteLine("Priorities added.");
    }

    private static async Task SeedCategoriesAsync(AppDbContext context)
    {
        if (await context.Set<TicketCategory>().AnyAsync()) return;
        Console.WriteLine("Seeding categories...");

        var categories = new[]
        {
            new TicketCategory("Technical Support", isPublic: true, autoAssign: false, defaultDueDateDays: 2),
            new TicketCategory("Billing & Payments", isPublic: true, autoAssign: false, defaultDueDateDays: 3),
            new TicketCategory("Account & Access", isPublic: true, autoAssign: false, defaultDueDateDays: 1),
            new TicketCategory("Feature Request", isPublic: true, autoAssign: false, defaultDueDateDays: 7),
            new TicketCategory("General Inquiry", isPublic: true, autoAssign: false, defaultDueDateDays: 3),
        };

        await context.Set<TicketCategory>().AddRangeAsync(categories);
        Console.WriteLine("Categories added.");
    }
}