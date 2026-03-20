using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.Interface;
using Bigbot.Core;
using Bigbot.Core.DBModels;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Bigbot.Core.Repositories
{
    public class LoginRepo : ILoginRepo 
    {
        private readonly BigbotContext _context;

        public LoginRepo(BigbotContext context)
        {
            _context = context;
        }

        public User GetUserByEmailOrPhone(string emailOrPhone)
        {
            // Check if user exists by email or phone
            return _context.Users
                .FirstOrDefault(u => u.Email == emailOrPhone || u.PhoneNumber == emailOrPhone);
            
        }

        public User GetUserByEmail(string emailOrPhone, int? authType)
        {
            // Check if user exists by email or phone
            return _context.Users
                .FirstOrDefault(u => u.Email == emailOrPhone);

        }

        // Create a new user (for signup)
        public void CreateUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }



        // Method to update the password
        public void UpdatePassword(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        // Store verification code temporarily (can be stored in memory or a dedicated table)
        //public void StoreVerificationCode(string emailOrPhone, int code)
        //{
        //    var user = _context.Users.FirstOrDefault(u => u.Email == emailOrPhone || u.PhoneNumber == emailOrPhone);

        //    if (user == null)
        //    {

        //        throw new Exception("User not found");
        //    }

        //    // Store the verification code and the current time in the user record
        //    user.ValidationCode = code;
        //    user.CodeSendTime = DateTime.UtcNow;
        //    user.VerificationCodeStatus = 0;

        //    // Save changes to the database
        //    _context.SaveChanges();
        //}

        // Verify the code entered by the user
        //public bool VerifyVerificationCode(string emailOrPhone, int code)
        //{
        //    var user = _context.Users.FirstOrDefault(u => u.Email == emailOrPhone || u.PhoneNumber == emailOrPhone);

        //    if (user == null)
        //    {
        //        // Handle the case where the user is not found
        //        throw new Exception("User not found");
        //    }

        //    // Check if the verification code matches
        //    if (user.ValidationCode != code)
        //    {
        //        return false; // The code doesn't match
        //    }

        //    // Check if the verification code is still valid (e.g., expires after 10 minutes)
        //    var timeDifference = DateTime.UtcNow - user.CodeSendTime.Value;
        //    if (timeDifference.TotalMinutes > 10) // 10-minute expiration
        //    {
        //        return false; // Code has expired
        //    }

        //    if (user.ValidationCode == code) 
        //    {
        //        user.ValidationCode = null;
        //        user.VerificationCodeStatus = 1;
        //        _context.Users.Update(user);
        //        _context.SaveChanges();
        //    }


        //    return true; // The code matches and is still valid

            
        //}
    }
}
