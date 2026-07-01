// HelpSphere.Application/DTOs/Rules/EscalationPolicyDto.cs
namespace HelpSphere.Application.DTOs.Rules;

public record EscalationPolicyDto(
    int Id, string Name, string? Description, bool IsActive, int? CategoryId,
    bool RepeatEnabled, int RepeatCount, int RepeatWaitMinutes, List<EscalationLevelDto> Levels);