using System.Collections.Generic;
using System.Linq;

namespace OOKPLab5.Logic.Subsystems
{
    // Subsystem 1: Handles mathematical permutations
    public class CombinatoricsEngine
    {
        public IEnumerable<string[]> GetPermutations(string[] values)
        {
            if (values.Length == 1) return new[] { values };

            return values.SelectMany(v => GetPermutations(values.Where(x => x != v).ToArray()),
                (v, p) => new[] { v }.Concat(p).ToArray());
        }
    }
}