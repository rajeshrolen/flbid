using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupController : ControllerBase
{
    private readonly ILookupService _lookupService;
    private readonly ILogger<LookupController> _logger;

    public LookupController(
        ILookupService lookupService,
        ILogger<LookupController> logger)
    {
        _lookupService = lookupService;
        _logger = logger;
    }

    /// <summary>
    /// Get all active countries
    /// </summary>
    [HttpGet("countries")]
    public async Task<ActionResult<List<CountryDto>>> GetCountries()
    {
        try
        {
            var countries = await _lookupService.GetActiveCountriesAsync();
            return Ok(countries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching countries");
            return StatusCode(500, new { error = "Error fetching countries" });
        }
    }

    /// <summary>
    /// Get all active professional titles
    /// </summary>
    [HttpGet("professional-titles")]
    public async Task<ActionResult<List<ProfessionalTitleDto>>> GetProfessionalTitles()
    {
        try
        {
            var titles = await _lookupService.GetActiveProfessionalTitlesAsync();
            return Ok(titles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching professional titles");
            return StatusCode(500, new { error = "Error fetching professional titles" });
        }
    }
}
