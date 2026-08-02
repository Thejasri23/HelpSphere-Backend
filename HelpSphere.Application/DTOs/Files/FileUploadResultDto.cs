namespace HelpSphere.Application.DTOs.Files;

public record FileUploadResultDto(string Url, string FileName, long SizeInBytes, string ContentType);