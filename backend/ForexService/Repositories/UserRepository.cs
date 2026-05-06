using ForexService.Data;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ForexService.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email) =>
            await context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

        public async Task<User?> GetByIdAsync(int id) =>
            await context.Users.FindAsync(id);

        public async Task<bool> EmailExistsAsync(string email) =>
            await context.Users.AnyAsync(u => u.Email == email.ToLower());

        public async Task AddAsync(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }
    }
}
