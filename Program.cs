using System;
using System.IO;

namespace RegexToDFA
{
    class Program
    {
        static void Main(string[] args)
        {
            string regex = "";
            try
            {
                if (File.Exists("input.txt"))
                    regex = File.ReadAllText("input.txt").Trim();
                else
                {
                    Console.WriteLine("File input.txt not found.");
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading input.txt: " + ex.Message);
                return;
            }

            Console.WriteLine("Original Regex: " + regex);

            try
            {
                // Augment the regex with an end marker '#'
                string augmented = "(" + regex + ")#";
                string prepared = RegexUtils.Preprocess(augmented);
                string postfix = RegexUtils.GetPostfix(prepared);

                Node root;
                var dfa = RegexUtils.BuildDFA(postfix, out root);

                while (true)
                {
                    Console.WriteLine("
Menu:");
                    Console.WriteLine("1. Show Postfix (Reverse Polish) Notation");
                    Console.WriteLine("2. Show Syntax Tree (Preorder)");
                    Console.WriteLine("3. Show DFA Transition Table (Console & Export)");
                    Console.WriteLine("4. Check Word Acceptance");
                    Console.WriteLine("5. Exit");
                    Console.Write("Choice: ");

                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("Postfix: " + postfix);
                            break;
                        case "2":
                            Console.WriteLine("Syntax Tree Structure:");
                            RegexUtils.PrintTree(root, 0);
                            break;
                        case "3":
                            dfa.PrintAutomaton();
                            dfa.PrintAutomatonToFile("output.txt");
                            Console.WriteLine("
DFA exported to output.txt");
                            break;
                        case "4":
                            Console.Write("Enter word to check: ");
                            string word = Console.ReadLine();
                            if (dfa.CheckWord(word))
                                Console.WriteLine(">>> Accepted!");
                            else
                                Console.WriteLine(">>> Rejected!");
                            break;
                        case "5":
                            return;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Processing Error: " + ex.Message);
            }
        }
    }
}
