using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bigbot.Infrastructure.Interfaces
{
    public interface IFreelancerAuthService
    {
        string BuildAuthorizeUrl(string appUserId);
        Task HandleCallbackAsync(string appUserId, string code, CancellationToken ct);
        Task<string> GetValidAccessTokenAsync(string appUserId, CancellationToken ct);
        Task<long> GetFreelancerUserIdAsync(string appUserId, CancellationToken ct);
    }
}
