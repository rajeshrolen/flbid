using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Infrastructure.Services;

public class LookupService : ILookupService
{
    private readonly ICountryRepository _countryRepository;
    private readonly IProfessionalTitleRepository _professionalTitleRepository;

    public LookupService(
        ICountryRepository countryRepository,
        IProfessionalTitleRepository professionalTitleRepository)
    {
        _countryRepository = countryRepository;
        _professionalTitleRepository = professionalTitleRepository;
    }

    public async Task<List<CountryDto>> GetActiveCountriesAsync()
    {
        var DBModels = await _countryRepository.GetAllAsync();
        return DBModels.Select(c => new CountryDto
        {
            Code = c.Code,
            Name = c.Name
        }).ToList();
    }

    public async Task<List<ProfessionalTitleDto>> GetActiveProfessionalTitlesAsync()
    {
        var DBModels = await _professionalTitleRepository.GetAllAsync();
        return DBModels.Select(t => new ProfessionalTitleDto
        {
            Id = t.Id,
            Title = t.Title
        }).ToList();
    }
}
