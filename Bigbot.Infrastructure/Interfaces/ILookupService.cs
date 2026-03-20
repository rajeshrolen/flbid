using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface ILookupService
{
    Task<List<CountryDto>> GetActiveCountriesAsync();
    Task<List<ProfessionalTitleDto>> GetActiveProfessionalTitlesAsync();
}
