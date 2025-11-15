namespace Student_Score_Prediction.Data.Entities
{
    public class Student
    {
        public int Id { get; set; } 
        public string Name { get; set; }    
        public int standard { get; set; }
        public string Gender {  get; set; }   
        public int UserId { get; set; } 
        public User user { get; set; }
        
    }
}
