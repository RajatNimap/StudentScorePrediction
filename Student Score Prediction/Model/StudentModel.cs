using Student_Score_Prediction.Data.Entities;

namespace Student_Score_Prediction.Model
{
    public class StudentModel
    {
        public string Name { get; set; }
        public int standard { get; set; }
        public string Gender { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
    }
}
