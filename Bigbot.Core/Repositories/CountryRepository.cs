
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;

namespace Bigbot.Core.Repositories;

public class CountryRepository : GenericRepository<Country, int >, ICountryRepository
{
    public CountryRepository(BigbotContext context) : base(context)
    {
    }
}
