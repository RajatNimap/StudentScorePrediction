using Student_Score_Prediction.Data.Entities;
using Student_Score_Prediction.Model;

namespace Student_Score_Prediction.Services.UserService
{
    public interface IUserService
    {

        Task<User> GetUserByIdAsync(int id);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> CreateUserAsync(UserModel createUserModel);
        Task<bool> UpdateUserAsync(int id, UserModel updateUserModel);
        Task<bool> DeleteUserAsync(int id);
    }
}
