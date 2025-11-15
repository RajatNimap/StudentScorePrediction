using Microsoft.ML;
using Student_Score_Prediction.Model;

namespace Student_Score_Prediction.Services.ML
{
    public class PredictionService
    {
        private readonly string _modelPath = Path.Combine("CsvData", "studentModel.zip");
        private readonly MLContext _mlContext;
        private PredictionEngine<StudentDataModel, PredictedScoreModel>? _prediction;

        public PredictionService()
        {
            _mlContext = new MLContext();

            // Ensure folder exists
            Directory.CreateDirectory("CsvData");

            // If model not found → Automatically train it
            if (!File.Exists(_modelPath))
            {
                var trainer = new TrainingService();
                trainer.TrainModel();
            }

            // Load model after ensuring it exists
            LoadModel();
        }

        private void LoadModel()
        {
            var model = _mlContext.Model.Load(_modelPath, out _);
            _prediction = _mlContext.Model.CreatePredictionEngine<StudentDataModel, PredictedScoreModel>(model);
        }

        public float Predict(StudentPredictionInput input)
        {
            if (_prediction == null)
                LoadModel();

            var data = new StudentDataModel
            {
                Student_Id = input.Student_Id,
                Age = input.Age,
                Gender = input.Gender,
                Study_Hours_Per_Day = input.Study_Hours_Per_Day,
                Social_Media_Hours = input.Social_Media_Hours,
                Netflix_Hours = input.Netflix_Hours,
                Part_Time_Job = input.Part_Time_Job,
                Attendance_Percentage = input.Attendance_Percentage,
                Sleep_Hours = input.Sleep_Hours,
                Diet_Quality = input.Diet_Quality,
                Exercise_Frequency = input.Exercise_Frequency,
                Parental_Education_Level = input.Parental_Education_Level,
                Internet_Quality = input.Internet_Quality,
                Mental_Health_Rating = input.Mental_Health_Rating,
                Extracurricular_Participation = input.Extracurricular_Participation
            };

            return _prediction!.Predict(data).ExamScore;
        }
    }
}
