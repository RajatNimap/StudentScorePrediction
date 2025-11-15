using Student_Score_Prediction.Data.Entities;

namespace Student_Score_Prediction.Model
{
    public class TeacherModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
    }
}
