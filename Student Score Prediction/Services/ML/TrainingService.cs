using Microsoft.ML;
using Student_Score_Prediction.Model;

namespace Student_Score_Prediction.Services.ML
{
    public class TrainingService
    {
        private readonly string _csvPath = Path.Combine("CsvData", "student.csv");
        private readonly string _modelPath = Path.Combine("CsvData", "studentModel.zip");
        

        public void TrainModel()
        {
            var mlContext = new MLContext();

            // Load CSV from root automatically
            var data1 = Directory.GetCurrentDirectory();

            var data = mlContext.Data.LoadFromTextFile<StudentDataModel>(
                path: _csvPath,
                hasHeader: true,
                separatorChar: ','
            );

            // Convert text columns to numeric using OneHotEncoding
            var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(new[]
                {
                    new InputOutputColumnPair("Gender"),
                    new InputOutputColumnPair("Part_Time_Job"),
                    new InputOutputColumnPair("Diet_Quality"),
                    new InputOutputColumnPair("Parental_Education_Level"),
                    new InputOutputColumnPair("Internet_Quality"),
                    new InputOutputColumnPair("Extracurricular_Participation")
                })
                .Append(mlContext.Transforms.Concatenate("Features",
                    "Age",
                    "Study_Hours_Per_Day",
                    "Social_Media_Hours",
                    "Netflix_Hours",
                    "Attendance_Percentage",
                    "Sleep_Hours",
                    "Exercise_Frequency",
                    "Mental_Health_Rating",
                    "Gender",
                    "Part_Time_Job",
                    "Diet_Quality",
                    "Parental_Education_Level",
                    "Internet_Quality",
                    "Extracurricular_Participation"))
                .Append(mlContext.Regression.Trainers.FastTree());

            var model = pipeline.Fit(data);

            // Save model
            mlContext.Model.Save(model, data.Schema, _modelPath);
        }
    }
}
