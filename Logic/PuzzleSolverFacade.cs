using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OOKPLab5.Logic.Subsystems;
using OOKPLab5.Models;

namespace OOKPLab5.Logic
{
    public class PuzzleSolverFacade : IInferenceEngine
    {
        private readonly CombinatoricsEngine _combinatorics;
        private readonly StateBuilder _stateBuilder;
        private readonly RuleValidator _ruleValidator;

        public PuzzleSolverFacade()
        {
            _combinatorics = new CombinatoricsEngine();
            _stateBuilder = new StateBuilder();
            _ruleValidator = new RuleValidator();
        }

        public string GetAnswerToQuestion(PuzzleContext context)
        {
            var solutions = SolvePuzzle(context);

            if (solutions == null || solutions.Count == 0)
                return "No valid solutions found based on the provided dynamic rules.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"[ SUCCESS ] Found {solutions.Count} valid solution(s)!\r\n");

            // Loop through ALL found solutions
            for (int i = 0; i < solutions.Count; i++)
            {
                sb.AppendLine($"--- SOLUTION {i + 1} ---");

                if (context.IsFullGridRequested)
                {
                    sb.AppendLine(GenerateFullSolutionGrid(solutions[i], context.Countries));
                }
                else if (!string.IsNullOrEmpty(context.TargetPoetryToFind))
                {
                    var targetTransfer = solutions[i].FirstOrDefault(t => t.Poetry.Equals(context.TargetPoetryToFind, StringComparison.OrdinalIgnoreCase));
                    if (targetTransfer != null)
                    {
                        sb.AppendLine($"The volume of {context.TargetPoetryToFind} poetry was sent by a student from: {targetTransfer.Sender}.\r\n");
                    }
                }
            }

            return sb.ToString();
        }

        // Modified to return a List of Solutions
        private List<List<Transfer>> SolvePuzzle(PuzzleContext context)
        {
            var validSolutions = new List<List<Transfer>>();
            string[] countries = context.Countries.ToArray();
            var allPermutations = _combinatorics.GetPermutations(countries).ToList();

            foreach (var receivers in allPermutations)
            {
                if (_stateBuilder.HasSelfTransfer(countries, receivers)) continue;

                foreach (var poetries in allPermutations)
                {
                    var state = _stateBuilder.Build(countries, receivers, poetries);

                    // If state passes all user-defined rules, add it to our list of solutions
                    if (_ruleValidator.IsValid(state, context.Rules))
                    {
                        validSolutions.Add(state.Values.ToList());
                    }
                }
            }

            return validSolutions.Count > 0 ? validSolutions : null;
        }

        private string GenerateFullSolutionGrid(List<Transfer> solution, List<string> countries)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var country in countries)
            {
                var sentTransfer = solution.FirstOrDefault(t => t.Sender.Equals(country, StringComparison.OrdinalIgnoreCase));
                var receivedTransfer = solution.FirstOrDefault(t => t.Receiver.Equals(country, StringComparison.OrdinalIgnoreCase));

                if (sentTransfer != null && receivedTransfer != null)
                {
                    sb.AppendLine($"{country} sent {sentTransfer.Poetry} poetry to {sentTransfer.Receiver}");
                    sb.AppendLine($"   └─ and received {receivedTransfer.Poetry} poetry from {receivedTransfer.Sender}.");
                }
            }
            sb.AppendLine();
            return sb.ToString();
        }
    }
}