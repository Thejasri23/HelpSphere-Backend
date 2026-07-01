// HelpSphere.Api/Controllers/CustomFieldsController.cs
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Services;
using HelpSphere.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/custom-fields")]
[Authorize(Roles = "Administrator")]
public class CustomFieldsController(CustomFieldService customFieldService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CustomFieldDto>>> GetAll(CancellationToken ct) =>
        Ok(await customFieldService.GetAllAsync(ct));

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<List<CustomFieldDto>>> GetByCategory(int categoryId, CancellationToken ct) =>
        Ok(await customFieldService.GetByCategoryAsync(categoryId, ct));

    [HttpPost]
    public async Task<ActionResult<CustomFieldDto>> Create(
        [FromBody] CreateCustomFieldRequest request, CancellationToken ct) =>
        Ok(await customFieldService.CreateAsync(
            request.CategoryId, request.FieldName, request.Type,
            request.IsStaffOnly, request.IsRequired, request.OptionsCsv, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomFieldDto>> Update(
        int id, [FromBody] UpdateCustomFieldRequest request, CancellationToken ct) =>
        Ok(await customFieldService.UpdateAsync(
            id, request.FieldName, request.IsStaffOnly, request.IsRequired, request.OptionsCsv, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await customFieldService.DeleteAsync(id, ct);
        return NoContent();
    }
}

public record CreateCustomFieldRequest(
    int CategoryId, string FieldName, CustomFieldType Type, bool IsStaffOnly, bool IsRequired, string? OptionsCsv);
public record UpdateCustomFieldRequest(string FieldName, bool IsStaffOnly, bool IsRequired, string? OptionsCsv);