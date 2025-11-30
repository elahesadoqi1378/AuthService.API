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
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken);
        Task<User> GetUserByIdAsync(int id, CancellationToken cancellationToken);
        Task<int> AddAsync(User user, CancellationToken cancellationToken);
        Task<UserUpdateDto> UpdateAsync(UserUpdateDto model, CancellationToken cancellationToken);
      

    }
}
