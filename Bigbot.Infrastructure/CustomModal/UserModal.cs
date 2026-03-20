using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModals;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Bigbot.Infrastructure.CustomModal
{
    public class UserModal
    {
       // [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive integer.")]
        public int UserID { get; set; }
        public string? Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? country { get; set; } = null;
        public string? Phone { get; set; }    
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsActive { get; set; }
        public string? Token { get; set; } 
     }

 

   
}
