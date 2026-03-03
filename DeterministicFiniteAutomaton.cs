using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RegexToDFA.Core
{
    public class DeterministicFiniteAutomaton
    {
        public List<string> States { get; } = new();
        public List<char> Sigma { get; } = new();
        public Dictionary<string, Dictionary<char, string>> Transitions { get; } = new();
        public List<string> FinalStates { get; } = new();
        public string StartState => "q0";

        public void AddTransition(string from, char symbol, string to)
        {
            if (!Transitions.ContainsKey(from)) Transitions[from] = new Dictionary<char, string>();
            Transitions[from][symbol] = to;
        }

        public bool CheckWord(string word)
        {
            string current = StartState;
            foreach (char c in word)
            {
                if (!Transitions.TryGetValue(current, out var stateTransitions) || !stateTransitions.TryGetValue(c, out current))
                    return false;
            }
            return FinalStates.Contains(current);
        }

        public void Print(TextWriter writer)
        {
            writer.WriteLine("DFA Transition Table:");
            writer.Write("State	");
            foreach (var symbol in Sigma) writer.Write($"{symbol}	");
            writer.WriteLine();

            foreach (var state in States)
            {
                string prefix = FinalStates.Contains(state) ? "*" : " ";
                writer.Write($"{prefix}{state}	");
                foreach (var symbol in Sigma)
                {
                    string to = (Transitions.TryGetValue(state, out var trans) && trans.TryGetValue(symbol, out var target)) ? target : "-";
                    writer.Write($"{to}	");
                }
                writer.WriteLine();
            }
        }
    }
}
