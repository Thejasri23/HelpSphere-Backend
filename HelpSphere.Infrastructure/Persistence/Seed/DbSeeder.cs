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
            SystemEmail,        // ← using the constant, not a hardcoded string
            SystemUsername,     // ← using the constant
            hash,
            UserRole.Administrator);

        //systemUser.Deactivate();

        await context.Users.AddAsync(systemUser);
    }

    private static async Task SeedStatusesAsync(AppDbContext context)
    {
        if (await context.TicketStatuses.AnyAsync()) return;
        Console.WriteLine("Seeding statuses...");

        var statuses = new[]
        {
            new TicketStatus("New", ".open", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: false, displayOrder: 1, isDefaultNew: true),
            new TicketStatus("Waiting Reply", ".waitingreply", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: false, displayOrder: 2),
            new TicketStatus("Replied", ".replied", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: false, displayOrder: 3),
            new TicketStatus("In Progress", ".inprogress", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: false, displayOrder: 4),
            new TicketStatus("On Hold", ".onhold", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: false, displayOrder: 5),
            new TicketStatus("Resolved", ".resolved", isBuiltIn: true, isChangeableByCustomer: false,
                isResolvedState: true, displayOrder: 6),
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
}