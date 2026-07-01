// HelpSphere.Domain/Entities/ClientProfile.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class ClientProfile : BaseEntity
{
    public int UserId { get; private set; }
    public User? User { get; private set; } 
    public string CompanyName { get; private set; } = default!;

    private ClientProfile() { }

    public ClientProfile(int userId, string companyName)
    {
        UserId = userId;
        CompanyName = Guard.NotEmpty(companyName, nameof(companyName));
    }

    public void UpdateCompanyName(string companyName) =>
        CompanyName = Guard.NotEmpty(companyName, nameof(companyName));
}