using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Windows.Forms;
using OOKPLab5.Models;

namespace OOKPLab5.InputStrategies
{
    public class VoiceInputStrategy : IInputStrategy
    {
        public PuzzleContext ProcessInput(string rawInput)
        {
            using (SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US")))
            using (SpeechSynthesizer synthesizer = new SpeechSynthesizer())
            {
                recognizer.SetInputToDefaultAudioDevice();
                synthesizer.SetOutputToDefaultAudioDevice();

                MessageBox.Show("Voice Questionnaire starting.\nPlease ensure your microphone is on and listen to the prompts.", "Voice Input", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    // Question 1: Output Mode
                    string outputMode = AskVoiceQuestion(
                        recognizer, synthesizer,
                        "Would you like to see the full grid, or a specific country?",
                        new[] { "full grid", "specific country" }
                    );

                    string target = "full grid";
                    if (outputMode != "full grid")
                    {
                        // Question 1b: Which Country?
                        string country = AskVoiceQuestion(
                            recognizer, synthesizer,
                            "Which country's poetry are you looking for? Say Ukraine, England, France, Germany, or Sweden.",
                            new[] { "ukraine", "england", "france", "germany", "sweden" }
                        );
                        target = char.ToUpper(country[0]) + country.Substring(1);
                    }

                    // Question 2: Rules
                    string rulesChoice = AskVoiceQuestion(
                        recognizer, synthesizer,
                        "Do you want to use the default Variant 13 rules? Say Yes or No.",
                        new[] { "yes", "no" }
                    );

                    synthesizer.Speak("Questionnaire complete. Calculating results now.");

                    // ==========================================
                    // PROXY PATTERN: Generate Text Script
                    // ==========================================
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Countries: England, France, Ukraine, Sweden, Germany");

                    if (rulesChoice == "yes")
                    {
                        sb.AppendLine("Rule: no student received poetry of their own country");
                        sb.AppendLine("Rule: France sent Germany poetry Sweden");
                        sb.AppendLine("Rule: receiver of Ukraine did not send Germany");
                        sb.AppendLine("Rule: student whose poetry Ukraine received sent Germany to student whose poetry Ukraine sent");
                    }

                    sb.AppendLine($"Question: {target}");

                    // Pass the generated script to our reliable text parser!
                    var textStrategy = new TextInputStrategy();
                    return textStrategy.ProcessInput(sb.ToString());
                }
                catch (Exception ex)
                {
                    throw new Exception("Voice Questionnaire failed or was timed out: " + ex.Message);
                }
            }
        }

        // Helper method to handle a single step of the voice questionnaire
        private string AskVoiceQuestion(SpeechRecognitionEngine recognizer, SpeechSynthesizer synthesizer, string questionText, string[] validAnswers)
        {
            synthesizer.Speak(questionText);

            recognizer.UnloadAllGrammars();
            Choices choices = new Choices(validAnswers);
            recognizer.LoadGrammar(new Grammar(new GrammarBuilder(choices)));

            // Listen for 7 seconds
            RecognitionResult result = recognizer.Recognize(TimeSpan.FromSeconds(7));

            if (result != null && result.Confidence > 0.4f)
            {
                return result.Text;
            }
            else
            {
                throw new Exception($"I did not hear a valid response to: '{questionText}'");
            }
        }
    }
}