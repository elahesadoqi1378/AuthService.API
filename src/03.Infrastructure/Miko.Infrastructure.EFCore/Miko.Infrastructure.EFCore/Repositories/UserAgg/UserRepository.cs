using Microsoft.EntityFrameworkCore;
using Miko.Domain.Core.UserAgg.Contracts;
using Miko.Domain.Core.UserAgg.Dtos;
using Miko.Domain.Core.UserAgg.Entities;
using Miko.Infrastructure.EFCore.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Infrastructure.EFCore.Repositories.UserAgg
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(User user, CancellationToken cancellationToken)
        {
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync();
            return user.Id;
        }

       
             


        public async Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            return await _context.Users.ToListAsync(cancellationToken);
            
        }

        public async Task<User> GetUserByIdAsync(int id, CancellationToken cancellationToken)
        {
            var user = _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
            return await user;

            
        }

        public async Task<UserUpdateDto> UpdateAsync(UserUpdateDto model, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (user == null)
                return null;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.Mobile = model.Mobile;
       
            
            await _context.SaveChangesAsync(cancellationToken);

            return new UserUpdateDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile
            };
           
        }
    }
}
