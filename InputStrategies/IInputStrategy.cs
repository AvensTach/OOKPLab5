using OOKPLab5.Models;

namespace OOKPLab5.InputStrategies
{
    public interface IInputStrategy
    {
        PuzzleContext ProcessInput(string rawInput);
    }
}