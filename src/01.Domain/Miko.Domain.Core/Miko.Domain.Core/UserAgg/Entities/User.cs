using Miko.Domain.Core._common.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Core.UserAgg.Entities
{
    public class User : IdentityUser<int>
    {
        public User()
        {
            IsActive = true;
        }
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get ; set ; } 
        public int? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime DeletedAt { get; set; }
        public int? DeletedBy { get; set; }



        //public string? UserName { get; set; } in 3 ta prop has to identity
        //public string Password { get; set; }
        //public string? Email { get; set; }
    }
}
