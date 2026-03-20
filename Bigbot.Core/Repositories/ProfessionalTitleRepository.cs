
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;

namespace Bigbot.Core.Repositories;

public class ProfessionalTitleRepository : GenericRepository<ProfessionalTitle, int>, IProfessionalTitleRepository
{
    public ProfessionalTitleRepository(BigbotContext context) : base(context)
    {
    }
}
