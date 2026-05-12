using System;
using OOKPLab5.Models;

namespace OOKPLab5.InputStrategies
{
    public class QuestionnaireInputStrategy : IInputStrategy
    {
        public PuzzleContext ProcessInput(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
                throw new ArgumentException("Questionnaire data is empty.");

            // PROXY PATTERN: Since our QuestionnaireForm generated a formatted text script,
            // we can safely reuse the powerful Regex parser from the TextInputStrategy!
            var textStrategy = new TextInputStrategy();
            return textStrategy.ProcessInput(rawInput);
        }
    }
}