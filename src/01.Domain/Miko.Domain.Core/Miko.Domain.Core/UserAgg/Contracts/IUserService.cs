using Miko.Domain.Core._common.Entities;
using Miko.Domain.Core.UserAgg.Dtos;
using Miko.Domain.Core.UserAgg.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Core.UserAgg.Contracts
{
    public interface IUserService
    {
        Task<Result<UserRegisterDto>> Register(UserRegisterDto model, CancellationToken cancellationToken);
        Task<Result<UserLoginResponseDto>> Login(UserLoginDto model, CancellationToken cancellationToken);
        
    }
}
