using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Models;
using AccessProfileImporter.Api.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AccessProfileImporter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExcelService _excelService;
    private readonly IMapper _mapper;

    public ProfilesController(IUnitOfWork unitOfWork, IExcelService excelService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _excelService = excelService;
        _mapper = mapper;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Invalid file format. Only .xlsx is supported.");

        try
        {
            using var stream = file.OpenReadStream();
            var dtos = _excelService.ReadProfilesFromExcel(stream);
            var profiles = _mapper.Map<IEnumerable<Models.Profile>>(dtos);

            await _unitOfWork.Profiles.AddRangeAsync(profiles);
            await _unitOfWork.CompleteAsync();

            return Ok(new { count = profiles.Count(), message = "Profiles uploaded successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("download")]
    public async Task<IActionResult> Download()
    {
        try
        {
            var profiles = await _unitOfWork.Profiles.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ProfileExcelDto>>(profiles);
            var excelData = _excelService.WriteProfilesToExcel(dtos);

            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Profiles.xlsx");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
