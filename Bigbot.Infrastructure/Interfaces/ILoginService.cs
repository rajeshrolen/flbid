using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Infrastructure.CustomModal;

namespace Bigbot.Infrastructure.Interfaces
{
    public interface ILoginService
    {
        ResponseModel<UserModal> Login(string emailOrPhone, string password);
        ResponseModel<(int UserId, string FirstName, string LastName, string Email)?> Signup( int FK_RoleID, string firstName, string lastName, string country, string email, string password);
        //Task<ResponseModel<bool>> ForgetPassword(ForgetPasswordRequest request);
        //ResponseModel<bool> VerifyCode(VerifyCodeRequest request);
        //ResponseModel<bool> ResetPassword(ResetPasswordModal request);

    }
}
