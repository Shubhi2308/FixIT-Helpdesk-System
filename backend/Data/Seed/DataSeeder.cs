using FixIt.Api.Data;
using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using FixIt.Api.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FixIt.Api.Data.Seed;

public static class DataSeeder
{
    private const string DefaultPassword = "FixIt@2024";
    private const int TargetUsers = 100;
    private const int TargetTickets = 500;

    private static readonly string[] FirstNames =
    [
        "James", "Mary", "Robert", "Patricia", "John", "Jennifer", "Michael", "Linda",
        "David", "Elizabeth", "William", "Barbara", "Richard", "Susan", "Joseph", "Jessica",
        "Thomas", "Sarah", "Charles", "Karen", "Daniel", "Lisa", "Matthew", "Nancy"
    ];

    private static readonly string[] LastNames =
    [
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
        "Rodriguez", "Martinez", "Hernandez", "Lopez", "Wilson", "Anderson", "Thomas", "Taylor"
    ];

    private static readonly string[] Departments =
    [
        "Engineering", "Finance", "Human Resources", "Marketing", "Operations",
        "Sales", "Support", "IT", "Other"
    ];

    private static readonly string[] TicketTitles =
    [
        "Laptop not booting", "Cannot access shared drive", "Email sync issues", "VPN connection failed",
        "Printer offline", "Software license expired", "Password reset required", "Monitor flickering",
        "Slow network performance", "Application crash on startup", "Need admin access", "Keyboard not working",
        "Security alert investigation", "New employee onboarding", "Database connection error",
        "Phone system not working", "Wi-Fi disconnecting frequently", "Backup failed overnight",
        "Suspicious email reported", "Projector not displaying"
    ];

    private static readonly string[] CommentMessages =
    [
        "Looking into this issue now.",
        "Can you provide more details about when this started?",
        "I've restarted the service — please try again.",
        "Escalating to the network team.",
        "This should be resolved. Let me know if the issue persists.",
        "Scheduled a maintenance window for tonight.",
        "Waiting for vendor response.",
        "Applied the latest patch.",
        "Internal note: related to recent infrastructure change."
    ];

    public static async Task SeedDemoDataAsync(IServiceProvider services, IConfiguration configuration)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = services.GetRequiredService<ILogger<ApplicationDbContext>>();
        var environment = services.GetRequiredService<IWebHostEnvironment>();
        var uploadSettings = services.GetRequiredService<IOptions<FileUploadSettings>>().Value;

        var seedEnabled = configuration.GetValue<bool>("SeedData:Enabled");
        if (!seedEnabled)
        {
            return;
        }

        if (await context.Tickets.CountAsync() >= TargetTickets)
        {
            logger.LogInformation("Demo data already seeded — skipping.");
            return;
        }

        logger.LogInformation("Starting demo data seed ({Users} users, {Tickets} tickets)...", TargetUsers, TargetTickets);

        var random = new Random(42);
        var employees = new List<ApplicationUser>();
        var agents = new List<ApplicationUser>();
        var supervisors = new List<ApplicationUser>();

        for (var i = 1; i <= TargetUsers; i++)
        {
            var email = $"user{i:D3}@fixit.com";
            if (await userManager.FindByEmailAsync(email) != null)
            {
                continue;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = $"{FirstNames[random.Next(FirstNames.Length)]} {LastNames[random.Next(LastNames.Length)]}",
                Department = Departments[random.Next(Departments.Length)],
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-random.Next(365)),
                UpdatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, DefaultPassword);
            if (!result.Succeeded)
            {
                continue;
            }

            string role;
            if (i <= 70)
            {
                role = AppRoles.Employee;
                employees.Add(user);
            }
            else if (i <= 95)
            {
                role = AppRoles.Agent;
                agents.Add(user);
            }
            else
            {
                role = AppRoles.Supervisor;
                supervisors.Add(user);
            }

            await userManager.AddToRoleAsync(user, role);
        }

        // Reload users if continuing partial seed
        if (employees.Count == 0)
        {
            var allUsers = await userManager.Users.Where(u => u.Email!.EndsWith("@fixit.com")).ToListAsync();
            foreach (var u in allUsers)
            {
                var roles = await userManager.GetRolesAsync(u);
                if (roles.Contains(AppRoles.Employee)) employees.Add(u);
                if (roles.Contains(AppRoles.Agent)) agents.Add(u);
                if (roles.Contains(AppRoles.Supervisor)) supervisors.Add(u);
            }
        }

        if (employees.Count == 0 || agents.Count == 0)
        {
            logger.LogWarning("Insufficient seeded users to create tickets.");
            return;
        }

        var slaRules = await context.SLARules.AsNoTracking().ToListAsync();
        var categories = await context.Categories.AsNoTracking().ToListAsync();
        var statuses = Enum.GetValues<TicketStatus>();
        var priorities = Enum.GetValues<TicketPriority>();

        var ticketsToCreate = TargetTickets - await context.Tickets.CountAsync();
        var ticketDateCounters = new Dictionary<string, int>();

        for (var i = 0; i < ticketsToCreate; i++)
        {
            var priority = priorities[random.Next(priorities.Length)];
            var sla = slaRules.First(r => r.Priority == priority);
            var createdAt = DateTime.UtcNow.AddDays(-random.Next(1, 180)).AddHours(-random.Next(0, 24));
            var dateKey = createdAt.ToString("yyyyMMdd");
            ticketDateCounters.TryGetValue(dateKey, out var dayCount);
            dayCount++;
            ticketDateCounters[dateKey] = dayCount;

            var status = PickWeightedStatus(random, i, ticketsToCreate);
            var creator = employees[random.Next(employees.Count)];
            ApplicationUser? assignee = status != TicketStatus.Open
                ? agents[random.Next(agents.Count)]
                : null;

            var ticket = new Ticket
            {
                TicketNumber = $"FIX-{dateKey}-{dayCount:D4}",
                Title = TicketTitles[random.Next(TicketTitles.Length)],
                Description = $"Demo ticket #{i + 1}. User reported an IT issue requiring attention. Priority: {priority}.",
                Priority = priority,
                Status = status,
                CategoryId = categories[random.Next(categories.Count)].CategoryId,
                CreatedByUserId = creator.Id,
                AssignedToUserId = assignee?.Id,
                CreatedAt = createdAt,
                UpdatedAt = createdAt.AddHours(random.Next(1, 48)),
                DueDate = createdAt.AddHours(sla.HoursToResolve),
                Escalated = false
            };

            if (status is TicketStatus.Resolved or TicketStatus.Closed)
            {
                ticket.ResolvedAt = ticket.UpdatedAt.AddHours(random.Next(1, sla.HoursToResolve));
            }

            if (status == TicketStatus.Closed)
            {
                ticket.ClosedAt = ticket.ResolvedAt?.AddHours(random.Next(1, 24));
            }

            if (random.NextDouble() < 0.12 && status is not TicketStatus.Resolved and not TicketStatus.Closed)
            {
                ticket.Escalated = true;
                ticket.EscalatedAt = ticket.DueDate.AddHours(random.Next(1, 12));
            }

            await context.Tickets.AddAsync(ticket);
            await context.SaveChangesAsync();

            await context.AuditLogs.AddAsync(new AuditLog
            {
                TicketId = ticket.TicketId,
                NewStatus = TicketStatus.Open,
                Action = "Created",
                Details = $"Ticket {ticket.TicketNumber} created.",
                ChangedBy = creator.Id,
                ChangedAt = createdAt
            });

            if (assignee != null)
            {
                await context.AuditLogs.AddAsync(new AuditLog
                {
                    TicketId = ticket.TicketId,
                    Action = "Assigned",
                    Details = $"Assigned to {assignee.FullName}.",
                    ChangedBy = assignee.Id,
                    ChangedAt = ticket.UpdatedAt
                });
            }

            var commentCount = random.Next(0, 4);
            for (var c = 0; c < commentCount; c++)
            {
                var commenter = random.NextDouble() < 0.6 && assignee != null ? assignee : creator;
                await context.Comments.AddAsync(new Comment
                {
                    TicketId = ticket.TicketId,
                    UserId = commenter.Id,
                    Message = CommentMessages[random.Next(CommentMessages.Length)],
                    IsInternal = commenter == assignee && random.NextDouble() < 0.3,
                    CreatedAt = createdAt.AddHours(random.Next(1, 72))
                });
            }

            if (random.NextDouble() < 0.2)
            {
                await CreateSampleAttachmentAsync(context, environment, uploadSettings, ticket, creator, random);
            }

            if (i % 50 == 0)
            {
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded {Count}/{Total} tickets...", i + 1, ticketsToCreate);
            }
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Demo data seed completed successfully.");
        logger.LogInformation("Demo login: user001@fixit.com / {Password} (Employee)", DefaultPassword);
        logger.LogInformation("Demo agent:   user071@fixit.com / {Password} (Agent)", DefaultPassword);
        logger.LogInformation("Demo supervisor: user096@fixit.com / {Password} (Supervisor)", DefaultPassword);
    }

    private static TicketStatus PickWeightedStatus(Random random, int index, int total)
    {
        var ratio = (double)index / total;
        return ratio switch
        {
            < 0.20 => TicketStatus.Open,
            < 0.44 => TicketStatus.InProgress,
            < 0.60 => TicketStatus.Pending,
            < 0.80 => TicketStatus.Resolved,
            _ => TicketStatus.Closed
        };
    }

    private static async Task CreateSampleAttachmentAsync(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        FileUploadSettings uploadSettings,
        Ticket ticket,
        ApplicationUser uploader,
        Random random)
    {
        var extensions = new[] { ".txt", ".pdf", ".png", ".jpg" };
        var ext = extensions[random.Next(extensions.Length)];
        var fileName = $"screenshot_{ticket.TicketNumber}{ext}";

        var uploadDir = Path.Combine(environment.ContentRootPath, uploadSettings.UploadPath, ticket.TicketId.ToString());
        Directory.CreateDirectory(uploadDir);

        var storedName = $"{Guid.NewGuid():N}_{fileName}";
        var fullPath = Path.Combine(uploadDir, storedName);
        await File.WriteAllTextAsync(fullPath, $"Sample attachment for ticket {ticket.TicketNumber}\nGenerated by FixIt seed data.");

        var relativePath = Path.Combine(uploadSettings.UploadPath, ticket.TicketId.ToString(), storedName)
            .Replace('\\', '/');

        await context.Attachments.AddAsync(new Attachment
        {
            TicketId = ticket.TicketId,
            FileName = fileName,
            FilePath = relativePath,
            ContentType = ext == ".txt" ? "text/plain" : "application/octet-stream",
            FileSizeBytes = new FileInfo(fullPath).Length,
            UploadedByUserId = uploader.Id,
            UploadedAt = ticket.CreatedAt.AddHours(1)
        });
    }
}
