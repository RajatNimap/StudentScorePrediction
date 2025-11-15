using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Student_Score_Prediction.Data;
using Student_Score_Prediction.Data.Entities;
using Student_Score_Prediction.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Student_Score_Prediction.Services.Authentication
{
    public class Authentication : IAuthentication
    {
        private readonly DataContext _database;
        private readonly IConfiguration config;

        public Authentication(DataContext database,IConfiguration _config) 
        {
            _database = database;   
            config = _config;   
        }
        public async Task<string> IsAuthenticated(LoginModel login)
        {

            var user = await _database.users.FirstOrDefaultAsync(x => x.Email == login.Email);
            if (user == null) {
                return "";
            }
            if(user.Password == login.Password)
            {
                return JwtAccessToken(user);
            }
            return "";

        }
        private string JwtAccessToken(User user)
        {
            var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Key"]));
            var Credential = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
            var Claims = new[]
            {

                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim (JwtRegisteredClaimNames.Email,user.Email),
                new Claim (JwtRegisteredClaimNames.Name,user.Name),
                new Claim (ClaimTypes.Role,user.Role)

            };
            var Token = new JwtSecurityToken(

                issuer: config["JWT:Issuer"],
                audience: config["JWT:Audience"],
                claims: Claims,
                expires: DateTime.UtcNow.AddDays(30),
                signingCredentials: Credential

            );

            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }
}
