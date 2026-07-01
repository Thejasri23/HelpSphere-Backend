// HelpSphere.Infrastructure/Common/DateTimeProvider.cs
using HelpSphere.Application.Interfaces.Services;

namespace HelpSphere.Infrastructure.Common;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}