using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AccessProfileImporter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProfilesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromBody] IEnumerable<ProfileExcelDto> dtos)
    {
        if (dtos == null || !dtos.Any())
            return BadRequest("No profiles provided.");

        try
        {
            int addedCount = 0;
            int updatedCount = 0;

            var idsToUpdate = dtos.Where(d => d.Id.HasValue && d.Id.Value > 0).Select(d => d.Id!.Value).Distinct().ToList();
            var existingProfiles = (await _unitOfWork.Profiles.FindAsync(p => idsToUpdate.Contains(p.Id)))
                                    .ToDictionary(p => p.Id);

            foreach (var dto in dtos)
            {
                Models.Profile? existingProfile = null;
                if (dto.Id.HasValue && existingProfiles.TryGetValue(dto.Id.Value, out existingProfile))
                {
                    // Update existing
                    _mapper.Map(dto, existingProfile);
                    _unitOfWork.Profiles.Update(existingProfile);
                    updatedCount++;
                }
                else
                {
                    // Add new
                    var newProfile = _mapper.Map<Models.Profile>(dto);
                    await _unitOfWork.Profiles.AddAsync(newProfile);
                    addedCount++;
                }
            }

            await _unitOfWork.CompleteAsync();

            return Ok(new 
            { 
                addedCount, 
                updatedCount, 
                message = $"Import completed. Added: {addedCount}, Updated: {updatedCount}." 
            });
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
            
            return Ok(dtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
