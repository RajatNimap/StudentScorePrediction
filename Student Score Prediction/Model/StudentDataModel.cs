using Microsoft.ML.Data;

namespace Student_Score_Prediction.Model
{
    public class StudentDataModel
    {
        [LoadColumn(0)]
        public string? Student_Id { get; set; }

        [LoadColumn(1)]
        public float Age { get; set; }

        [LoadColumn(2)]
        public string? Gender { get; set; }

        [LoadColumn(3)]
        public float Study_Hours_Per_Day { get; set; }

        [LoadColumn(4)]
        public float Social_Media_Hours { get; set; }

        [LoadColumn(5)]
        public float Netflix_Hours { get; set; }

        [LoadColumn(6)]
        public string? Part_Time_Job { get; set; }

        [LoadColumn(7)]
        public float Attendance_Percentage { get; set; }

        [LoadColumn(8)]
        public float Sleep_Hours { get; set; }

        [LoadColumn(9)]
        public string? Diet_Quality { get; set; }

        [LoadColumn(10)]
        public float Exercise_Frequency { get; set; }

        [LoadColumn(11)]
        public string? Parental_Education_Level { get; set; }

        [LoadColumn(12)]
        public string? Internet_Quality { get; set; }

        [LoadColumn(13)]
        public float Mental_Health_Rating { get; set; }

        [LoadColumn(14)]
        public string? Extracurricular_Participation { get; set; }

        [LoadColumn(15), ColumnName("Label")]
        public float Exam_Score { get; set; }
    }
}
