using Microsoft.EntityFrameworkCore;
using Student_Score_Prediction.Data.Entities;

namespace Student_Score_Prediction.Data
{
    public class DataContext :DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        public DbSet<Student> student { get; set; }
        public DbSet<Teacher> teachers { get; set; }    
        public DbSet<User> users { get; set; }
    } 
}
