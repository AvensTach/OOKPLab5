using System;
using System.Linq;
using System.Text.RegularExpressions;
using OOKPLab5.Models;

namespace OOKPLab5.InputStrategies
{
    public class TextInputStrategy : IInputStrategy
    {
        public PuzzleContext ProcessInput(string rawInput)
        {
            var context = new PuzzleContext();
            var lines = rawInput.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lines.Length; i++)
            {
                string cleanLine = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(cleanLine)) continue;

                bool isLineValid = false;

                // 1. Parse Countries
                if (cleanLine.StartsWith("Countries:", StringComparison.OrdinalIgnoreCase))
                {
                    string[] parts = cleanLine.Substring(10).Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 0)
                    {
                        context.Countries.AddRange(parts.Select(p => char.ToUpper(p[0]) + p.Substring(1).ToLower()));
                        isLineValid = true;
                    }
                }

                // 2. Parse Dynamic Rules using Regex (NOW SUPPORTING NEGATION)
                else if (cleanLine.StartsWith("Rule:", StringComparison.OrdinalIgnoreCase))
                {
                    // Pattern A: Direct Transfer (e.g., "Rule: France sent Germany..." OR "Rule: France did not send Germany...")
                    var matchA = Regex.Match(cleanLine, @"Rule:\s+(\w+)\s+(sent|did\s+not\s+send)\s+(\w+)\s+poetry\s+(\w+)", RegexOptions.IgnoreCase);
                    if (matchA.Success)
                    {
                        string sender = matchA.Groups[1].Value;
                        bool isNegative = matchA.Groups[2].Value.IndexOf("not", StringComparison.OrdinalIgnoreCase) >= 0;
                        string receiver = matchA.Groups[3].Value;
                        string poetry = matchA.Groups[4].Value;

                        context.Rules.Add(state => {
                            bool condition = state.ContainsKey(sender) &&
                                             state[sender].Receiver.Equals(receiver, StringComparison.OrdinalIgnoreCase) &&
                                             state[sender].Poetry.Equals(poetry, StringComparison.OrdinalIgnoreCase);
                            return isNegative ? !condition : condition;
                        });
                        isLineValid = true;
                    }

                    // Pattern B: Negative/Positive Transfer (e.g., "Rule: receiver of Ukraine did not send Germany" OR "...sent Germany")
                    var matchB = Regex.Match(cleanLine, @"Rule:\s+receiver\s+of\s+(\w+)\s+(sent|did\s+not\s+send)\s+(\w+)", RegexOptions.IgnoreCase);
                    if (!isLineValid && matchB.Success)
                    {
                        string recvPoetry = matchB.Groups[1].Value;
                        bool isNegative = matchB.Groups[2].Value.IndexOf("not", StringComparison.OrdinalIgnoreCase) >= 0;
                        string sentPoetry = matchB.Groups[3].Value;

                        context.Rules.Add(state => {
                            var receiverOfPoetry = state.Values.FirstOrDefault(x => x.Poetry.Equals(recvPoetry, StringComparison.OrdinalIgnoreCase))?.Receiver;
                            if (receiverOfPoetry == null || !state.ContainsKey(receiverOfPoetry)) return false;

                            bool condition = state[receiverOfPoetry].Poetry.Equals(sentPoetry, StringComparison.OrdinalIgnoreCase);
                            return isNegative ? !condition : condition;
                        });
                        isLineValid = true;
                    }

                    // Pattern C: Complex Chain 
                    var matchC = Regex.Match(cleanLine, @"Rule:\s+student\s+whose\s+poetry\s+(\w+)\s+received\s+(sent|did\s+not\s+send)\s+(\w+)\s+to\s+student\s+whose\s+poetry\s+(\w+)\s+sent", RegexOptions.IgnoreCase);
                    if (!isLineValid && matchC.Success)
                    {
                        string country1 = matchC.Groups[1].Value;
                        bool isNegative = matchC.Groups[2].Value.IndexOf("not", StringComparison.OrdinalIgnoreCase) >= 0;
                        string sentPoetry = matchC.Groups[3].Value;
                        string country2 = matchC.Groups[4].Value;

                        context.Rules.Add(state => {
                            var c1Received = state.Values.FirstOrDefault(x => x.Receiver.Equals(country1, StringComparison.OrdinalIgnoreCase))?.Poetry;
                            if (c1Received == null || !state.ContainsKey(c1Received)) return false;

                            if (!state.ContainsKey(country2)) return false;
                            var c2Sent = state[country2].Poetry;

                            var studentWhosePoetryC1Received = state[c1Received];
                            bool condition = studentWhosePoetryC1Received.Poetry.Equals(sentPoetry, StringComparison.OrdinalIgnoreCase) &&
                                             studentWhosePoetryC1Received.Receiver.Equals(c2Sent, StringComparison.OrdinalIgnoreCase);

                            return isNegative ? !condition : condition;
                        });
                        isLineValid = true;
                    }

                    // Pattern D: Self Poetry (e.g., "Rule: no student received..." OR "Rule: students received...")
                    var matchD = Regex.Match(cleanLine, @"Rule:\s+(no\s+student|students)\s+received\s+poetry\s+of\s+their\s+own\s+country", RegexOptions.IgnoreCase);
                    if (!isLineValid && matchD.Success)
                    {
                        bool isNegative = matchD.Groups[1].Value.IndexOf("no", StringComparison.OrdinalIgnoreCase) >= 0;

                        context.Rules.Add(state => {
                            bool anyoneReceivedOwn = state.Values.Any(t => t.Receiver.Equals(t.Poetry, StringComparison.OrdinalIgnoreCase));
                            // If "no student", we want anyoneReceivedOwn to be FALSE (!anyoneReceivedOwn)
                            return isNegative ? !anyoneReceivedOwn : anyoneReceivedOwn;
                        });
                        isLineValid = true;
                    }

                    if (!isLineValid)
                    {
                        throw new FormatException($"Syntax Error on line {i + 1}:\n\"{cleanLine}\"\nThis rule format is not recognized.");
                    }
                }

                // 3. Parse Question
                else if (cleanLine.StartsWith("Question:", StringComparison.OrdinalIgnoreCase))
                {
                    if (cleanLine.IndexOf("full grid", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        context.IsFullGridRequested = true;
                    }
                    else
                    {
                        string[] words = cleanLine.Split(' ');
                        context.TargetPoetryToFind = words.Last().Trim('?');
                        context.TargetPoetryToFind = char.ToUpper(context.TargetPoetryToFind[0]) + context.TargetPoetryToFind.Substring(1).ToLower();
                    }
                    isLineValid = true;
                }

                if (!isLineValid)
                {
                    throw new FormatException($"Invalid Input on line {i + 1}:\n\"{cleanLine}\"\nEvery line must start with 'Countries:', 'Rule:', or 'Question:'.");
                }
            }

            if (context.Countries.Count == 0) throw new Exception("Validation Error: No countries specified.");

            return context;
        }
    }
}