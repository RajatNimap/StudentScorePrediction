namespace Student_Score_Prediction.Model
{
    public class StudentPredictionInput
    {
        public string? Student_Id { get; set; }
        public float Age { get; set; }
        public string? Gender { get; set; }
        public float Study_Hours_Per_Day { get; set; }
        public float Social_Media_Hours { get; set; }
        public float Netflix_Hours { get; set; }
        public string? Part_Time_Job { get; set; }
        public float Attendance_Percentage { get; set; }
        public float Sleep_Hours { get; set; }
        public string? Diet_Quality { get; set; }
        public float Exercise_Frequency { get; set; }
        public string? Parental_Education_Level { get; set; }
        public string? Internet_Quality { get; set; }
        public float Mental_Health_Rating { get; set; }
        public string? Extracurricular_Participation { get; set; }
    }
}
