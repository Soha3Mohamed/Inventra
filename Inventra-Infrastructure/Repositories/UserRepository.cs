using Inventra_Core.Entities;
using Inventra_Core.Interfaces;
using Inventra_Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Infrastructure.Repositories
{
    internal class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task AddAsync(User user) ///////////////////////
        {
           await _dbContext.Users.AddAsync(user);
        }

        public async Task DeleteAsync(int id) ///////////////////////
        {
            //why does FindAsync() works with async method but not FirstOrDefault()?
            var user = await _dbContext.Users.FindAsync(id);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
            }
        }

        public async Task<IEnumerable<User>> GetAllAsync() ///////////////////////
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email) ///////////////////////
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(int id) ///////////////////////
        {
            return await _dbContext.Users.FindAsync(id);
        }

        public async Task SaveChangesAsync() ///////////////////////
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user) ///////////////////////
        {
             _dbContext.Users.Update(user);
        }
    }
}
