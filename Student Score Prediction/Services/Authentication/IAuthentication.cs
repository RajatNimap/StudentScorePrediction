using Student_Score_Prediction.Model;

namespace Student_Score_Prediction.Services.Authentication
{
    public interface IAuthentication
    {
        Task<string> IsAuthenticated(LoginModel login);
    }
}
    