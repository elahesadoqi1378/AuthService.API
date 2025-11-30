using Miko.Domain.Core._common.Entities;
using Miko.Domain.Core.UserAgg.Contracts;
using Miko.Domain.Core.UserAgg.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.AppServices.UserAgg
{

    public class UserAppService :IUserAppService
    {
        private readonly IUserService _userService;
        public UserAppService(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<UserLoginResponseDto>> Login(UserLoginDto model, CancellationToken cancellationToken)

            => await _userService.Login(model, cancellationToken);

        public async Task<Result<UserRegisterDto>> Register(UserRegisterDto model, CancellationToken cancellationToken)

            => await _userService.Register(model, cancellationToken);
    }
}
