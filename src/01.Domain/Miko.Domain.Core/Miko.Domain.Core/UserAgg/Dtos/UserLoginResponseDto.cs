using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Core.UserAgg.Dtos
{
    public class UserLoginResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpireAt { get; set; }
        public string FullName { get; set; }
    }
}
