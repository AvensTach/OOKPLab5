using System;

namespace OOKPLab5.InputStrategies
{
    // Factory Method Pattern: Creates the appropriate strategy based on the selected type
    public static class InputFactory
    {
        public static IInputStrategy CreateStrategy(string inputType)
        {
            switch (inputType.ToLower())
            {
                case "text":
                    return new TextInputStrategy();
                case "voice":
                    return new VoiceInputStrategy();
                case "questionnaire":
                    return new QuestionnaireInputStrategy();
                default:
                    throw new NotSupportedException("Unknown input format.");
            }
        }
    }
}