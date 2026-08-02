using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class AgentProfile : BaseEntity
{
    public int UserId { get; private set; }
    public User User { get; private set; } = default!;
    public string AgentId { get; private set; } = default!;
    public string Department { get; private set; } = default!;
    public DateTime JoinedDate { get; private set; }

    private AgentProfile() { }

    public AgentProfile(int userId, string agentId, string department, DateTime joinedDate)
    {
        UserId = userId;
        AgentId = Guard.NotEmpty(agentId, nameof(agentId));
        Department = Guard.NotEmpty(department, nameof(department));
        JoinedDate = joinedDate;
    }

    public void UpdateDetails(string department, DateTime joinedDate)
    {
        Department = Guard.NotEmpty(department, nameof(department));
        JoinedDate = joinedDate;
    }

    public int CalculateYearsOfExperience(DateTime asOfUtc)
    {
        var years = asOfUtc.Year - JoinedDate.Year;
        if (asOfUtc < JoinedDate.AddYears(years)) years--;
        return Math.Max(0, years);
    }
}