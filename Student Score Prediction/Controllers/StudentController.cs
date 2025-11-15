using Microsoft.AspNetCore.Mvc;
using Student_Score_Prediction.Model;
using Student_Score_Prediction.Services.ML;

[ApiController]
[Route("api/student")]
public class StudentController : ControllerBase
{
    private readonly TrainingService _trainingService;
    private readonly PredictionService _predictionService;

    public StudentController(TrainingService training, PredictionService prediction)
    {
        _trainingService = training;
        _predictionService = prediction;
    } 

    [HttpPost("train")]
    public IActionResult Train()
    {
        _trainingService.TrainModel();
        return Ok("Model trained successfully!");
    }

    [HttpPost("predict")]
    public IActionResult Predict(StudentPredictionInput input)
    {
        var score = _predictionService.Predict(input);
        return Ok(new { Predicted_Exam_Score = score });
    }
}
