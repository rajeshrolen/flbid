using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal;
using System.Security.Cryptography;
//using Bigbot.Services.Helper;
using System.Net;
using Bigbot.Infrastructure.Authorization;
using Microsoft.Extensions.Logging;
using Bigbot.Core;


namespace Bigbot.Infrastructure.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepo _loginRepo;
        private readonly JWTAuthManager _jWTAuthManager;
        //private readonly IUserRepo _userRepo;
        private readonly ILogger<LoginService> _logger;

        public LoginService(ILoginRepo loginRepo, JWTAuthManager jWTAuthManager,  ILogger<LoginService> logger)
        {
            _loginRepo = loginRepo;
            _jWTAuthManager = jWTAuthManager;
            _logger = logger;
        }

        // Hash the password for storage (SHA256 used here)
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Handle login
        public ResponseModel<UserModal> Login(string emailOrPhone, string password)
        {
            try
            {
                _logger.LogInformation("IN Login service.");
                var user = _loginRepo.GetUserByEmailOrPhone(emailOrPhone);

                if (user == null)
                {
                    // Use constructor for statusCode + optional message; Data will be null automatically
                    return new ResponseModel<UserModal>(404, "User not found.");
                }

                if (user.PasswordHash != HashPassword(password))
                {
                    // 400 Bad Request, no data needed
                    return (new ResponseModel<UserModal>(400, "Invalid credentials."));
                }

                var userDto = new UserModal
                {
                    UserID = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    country = user.Country,
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,

                };
                _logger.LogInformation($"User DTO {userDto}");
                if (userDto != null)
                {
                    // Generate the JWT token
                    var token = _jWTAuthManager.GetJWT(userDto);
                    userDto.Token = token;

                    user.FreelancerOauthToken = token;
                    var userUpdated = _loginRepo.UpdateUserAsync(user);

                    _logger.LogInformation("Result send successfully");
                    return new ResponseModel<UserModal>(userDto);

                }
               
                return new ResponseModel<UserModal>(userDto);
                
            }
            catch(Exception ex) 
            {
                _logger.LogInformation(ex.Message);

                throw ex;
            }

            
        }

        // Handle signup
        public ResponseModel<(int UserId, string FirstName, string LastName, string Email)?> Signup(int FK_RoleID, string firstName, string lastName, string country, string email, string password)
        {
            var existingUser = _loginRepo.GetUserByEmailOrPhone(email);
            if (existingUser != null)
            {
                return new ResponseModel<(int, string, string, string)?>(400, "User with this email already exists.");
                //return new ResponseModal(false, "User with this email already exists.", null, HttpStatusCode.BadRequest);
            }

            var newUser = new User
            {
                
                FirstName = firstName,
                LastName = lastName,
                Country =  country,
                Email = email,
                PasswordHash = HashPassword(password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _loginRepo.CreateUser(newUser);
            return (new ResponseModel<(int, string, string, string)?>(newUser));

            //return new ResponseModal(true, "User created successfully", new { newUser.UserId, newUser.FirstName, newUser.LastName, newUser.Email }, HttpStatusCode.OK);
        }

        // Generate a random verification code
        private int GenerateVerificationCode()
        {
            Random random = new Random();
            int v = random.Next(100000, 999999); // 6-digit verification code
            return v;
        }

        // Forget Password: Send verification code to the user's email/phone
        //public async Task<ResponseModel<bool>> ForgetPassword(ForgetPasswordRequest request)
        //{
        //    var user = _loginRepo.GetUserByEmail(request.Email, request.fkRoleID);
        //    if (user == null)
        //    {
        //        return new ResponseModel<bool>(400, "User Not Found");
        //    }

        //    int verificationCode = GenerateVerificationCode();
        //    _loginRepo.StoreVerificationCode(request.Email, verificationCode);

        //    string subject = "Your Password Reset Verification Code";
        //    string plainTextContent = $"Your verification code is: {verificationCode}";
        //    string htmlContent = $"<strong>Your verification code is: {verificationCode}</strong>";

        //    bool emailSent = await _emailService.SendEmailAsync(request.Email, subject, plainTextContent, htmlContent);
        //    if (!emailSent)
        //    {
        //        return new ResponseModel<bool>(500, "Failed to send verification code. Please try again later.");
        //    }
        //    return new ResponseModel<bool>(200, "Verification code sent to your email.");
        //}

        //// Verify Code: Check if the code matches
        //public ResponseModel<bool> VerifyCode(VerifyCodeRequest request)
        //{
        //    var user = _loginRepo.GetUserByEmailOrPhone(request.Email);
        //    if (user == null)
        //    {
        //        return new ResponseModel<bool>(404, "User not found.");
        //    }

        //    if (!_loginRepo.VerifyVerificationCode(request.Email, Convert.ToInt32(request.VerificationCode)))
        //    {
        //        return new ResponseModel<bool>(400, "Invalid verification code.");
        //    }

        //    return new ResponseModel<bool>(200, "Code verified successfully.");
        //}

        //// Reset Password: Update the new password
        //public ResponseModel<bool> ResetPassword(ResetPasswordModal request)
        //{
        //    var user = _loginRepo.GetUserByEmailOrPhone(request.Email);
        //    if (user == null)
        //    {
        //        return new ResponseModel<bool>(404, "User not found.");
        //    }

        //    if (request.NewPassword != request.ConfirmNewPassword)
        //    {
        //        return new ResponseModel<bool>(400, "Passwords do not match.");
        //    }

        //    if(user.VerificationCodeStatus == 0 || user.VerificationCodeStatus == null)
        //    {
        //        return new ResponseModel<bool>(400, "Verification code must be verified.");
        //    }

        //    user.VerificationCodeStatus = 0;

        //    user.Password = HashPassword(request.NewPassword); // Update the password with the new one
        //    _loginRepo.UpdatePassword(user); // Save to database

        //    return new ResponseModel<bool>(200, "Password updated successfully.");
        //}

    }
}
