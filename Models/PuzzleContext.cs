using System;
using System.Collections.Generic;

namespace OOKPLab5.Models
{
    // Holds the dynamic state, rules, and goals for the puzzle
    public class PuzzleContext
    {
        public List<string> Countries { get; set; } = new List<string>();
        public List<Predicate<Dictionary<string, Transfer>>> Rules { get; set; } = new List<Predicate<Dictionary<string, Transfer>>>();

        public string TargetPoetryToFind { get; set; }
        public bool IsFullGridRequested { get; set; }
    }
}