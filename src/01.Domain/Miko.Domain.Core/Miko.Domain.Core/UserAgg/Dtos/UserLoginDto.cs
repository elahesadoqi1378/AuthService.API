using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Core.UserAgg.Dtos
{
    public class UserLoginDto
    {
        //public int Id { get; set; } karbar moqe login id nmide
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? UserName { get; set; }
        public string Password { get; set; }
    }
}
