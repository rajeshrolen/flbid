using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bigbot.Infrastructure.CustomModals
{
    public class UserResponse
    {
        public int UserId { get; set; }

        public bool? IsActive { get; set; }

        public string Email { get; set; } = null!;

        public string? Token { get; set; }
    }
}
