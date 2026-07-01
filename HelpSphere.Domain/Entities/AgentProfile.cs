// HelpSphere.Domain/Entities/AgentProfile.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class AgentProfile : BaseEntity
{
    public int UserId { get; private set; }
    public User? User { get; private set; }
    public string AgentId { get; private set; } = default!;
    public string Department { get; private set; } = default!;

    private AgentProfile() { }

    public AgentProfile(int userId, string agentId, string department)
    {
        UserId = userId;
        AgentId = Guard.NotEmpty(agentId, nameof(agentId));
        Department = Guard.NotEmpty(department, nameof(department));
    }

    public void UpdateDepartment(string department) =>
        Department = Guard.NotEmpty(department, nameof(department));
}