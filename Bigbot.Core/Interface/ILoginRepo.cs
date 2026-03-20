using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Interface
{
    public interface ILoginRepo
    {
        User GetUserByEmailOrPhone(string emailOrPhone);
        User GetUserByEmail(string emailOrPhone, int? authType);
        void CreateUser(User user);
        void UpdatePassword(User user);

        //void StoreVerificationCode(string emailOrPhone, int code);
        //bool VerifyVerificationCode(string emailOrPhone, int code);
        Task UpdateUserAsync(User user);

    }
}
