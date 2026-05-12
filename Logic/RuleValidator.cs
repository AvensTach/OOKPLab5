using System;
using System.Collections.Generic;
using System.Linq;
using OOKPLab5.Models;

namespace OOKPLab5.Logic.Subsystems
{
    // Subsystem 3: Validates the state against the dynamic business rules
    public class RuleValidator
    {
        public bool IsValid(Dictionary<string, Transfer> state, List<Predicate<Dictionary<string, Transfer>>> rules)
        {
            // The state is valid ONLY if all dynamic rules return true
            return rules.All(rulePredicate => rulePredicate(state));
        }
    }
}