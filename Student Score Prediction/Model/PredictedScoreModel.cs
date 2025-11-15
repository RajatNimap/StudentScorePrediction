using Microsoft.ML.Data;

namespace Student_Score_Prediction.Model
{
    public class PredictedScoreModel
    {

        [ColumnName("Score")]
        public float ExamScore { get; set; }
    }
}
