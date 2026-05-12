using OOKPLab5.Models;

namespace OOKPLab5.Logic
{
    public interface IInferenceEngine
    {
        string GetAnswerToQuestion(PuzzleContext context);
    }
}