using Microsoft.EntityFrameworkCore;
using Student_Score_Prediction.Data;
using Student_Score_Prediction.Data.Entities;
using Student_Score_Prediction.Model;

namespace Student_Score_Prediction.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly DataContext _context;

        public UserService(DataContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateUserAsync(UserModel createUserModel)
        {

            if (createUserModel == null)
                throw new ArgumentNullException(nameof(createUserModel));

            var existingUser = await _context.users
                .FirstOrDefaultAsync(u => u.Email == createUserModel.Email);


            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

           
            var user = new User
            {
                Name = createUserModel.Name,
                phone = createUserModel.phone,
                Email = createUserModel.Email,
                Password = createUserModel.Password, 
                Role = createUserModel.Role
            };

            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.users.FindAsync(id);
            if (user == null)
                return false;

            _context.users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> UpdateUserAsync(int id, UserModel updateUserModel)
        {
            if (updateUserModel == null)
                throw new ArgumentNullException(nameof(updateUserModel));

            var user = await _context.users.FirstOrDefaultAsync(x=>x.Id == id);
            if (user == null)
                return false;

            if (user.Email != updateUserModel.Email)
            {
                var existingUser = await _context.users
                    .FirstOrDefaultAsync(u => u.Email == updateUserModel.Email && u.Id != id);

                if (existingUser != null)
                    throw new InvalidOperationException("Another user with this email already exists.");
            }

            user.Name = updateUserModel.Name;
            user.phone = updateUserModel.phone;
            user.Email = updateUserModel.Email;
            user.Password = updateUserModel.Password; 
            user.Role = updateUserModel.Role;

            await _context.SaveChangesAsync();

            return true;
        }

      
     
    }
}