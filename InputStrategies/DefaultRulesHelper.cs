using System.Linq;
using OOKPLab5.Models;

namespace OOKPLab5.InputStrategies
{
    public static class DefaultRulesHelper
    {
        // Loads the standard puzzle rules for Voice and Questionnaire modes
        public static void LoadDefaultPuzzle(PuzzleContext context)
        {
            context.Countries.AddRange(new[] { "England", "France", "Ukraine", "Sweden", "Germany" });

            // Rule 1: No student receives the poetry of their own country
            context.Rules.Add(state => !state.Values.Any(t => t.Receiver == t.Poetry));

            // Rule 2: France sent Germany poetry Sweden
            context.Rules.Add(state => state.ContainsKey("France") && state["France"].Receiver == "Germany" && state["France"].Poetry == "Sweden");

            // Rule 3: German poems were not sent by the student who received Ukrainian poetry
            context.Rules.Add(state => {
                var ukrReceiver = state.Values.FirstOrDefault(x => x.Poetry == "Ukraine")?.Receiver;
                if (ukrReceiver == null) return false;
                return state[ukrReceiver].Poetry != "Germany";
            });

            // Rule 4: The student whose poetry Ukr received sent German poems to the student whose poetry Ukr sent
            context.Rules.Add(state => {
                if (!state.Values.Any(x => x.Receiver == "Ukraine") || !state.ContainsKey("Ukraine")) return false;

                var poetryUkrReceived = state.Values.First(x => x.Receiver == "Ukraine").Poetry;
                var poetryUkrSent = state["Ukraine"].Poetry;

                if (!state.ContainsKey(poetryUkrReceived)) return false;
                var transferFromUkrReceivedCountry = state[poetryUkrReceived];

                return transferFromUkrReceivedCountry.Poetry == "Germany" && transferFromUkrReceivedCountry.Receiver == poetryUkrSent;
            });
        }
    }
}