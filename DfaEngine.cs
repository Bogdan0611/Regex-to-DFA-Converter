using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RegexToDFA.Core
{
    public class DfaEngine
    {
        private int _positionCounter = 1;
        private readonly Dictionary<int, char> _leafMap = new();
        private readonly Dictionary<int, HashSet<int>> _followPos = new();

        public DeterministicFiniteAutomaton Build(string regex, out SyntaxNode root)
        {
            var augmented = $"({regex})#";
            var prepared = Preprocess(augmented);
            var postfix = ToPostfix(prepared);
            
            root = BuildSyntaxTree(postfix);
            CalculateFunctions(root);
            ComputeFollowPos(root);

            return ConstructDfa(root);
        }

        private string Preprocess(string regex)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < regex.Length; i++)
            {
                char current = regex[i];
                sb.Append(current);
                if (i + 1 < regex.Length)
                {
                    char next = regex[i + 1];
                    // Add dot operator for concatenation
                    if ((char.IsLetterOrDigit(current) || current == '*' || current == ')' || current == '#') &&
                        (char.IsLetterOrDigit(next) || next == '(' || next == '#'))
                    {
                        sb.Append('.');
                    }
                }
            }
            return sb.ToString();
        }

        private string ToPostfix(string regex)
        {
            var postfix = new StringBuilder();
            var stack = new Stack<char>();
            var precedence = new Dictionary<char, int> { { '*', 3 }, { '.', 2 }, { '|', 1 } };

            foreach (var c in regex)
            {
                if (char.IsLetterOrDigit(c) || c == '#') postfix.Append(c);
                else if (c == '(') stack.Push(c);
                else if (c == ')')
                {
                    while (stack.Peek() != '(') postfix.Append(stack.Pop());
                    stack.Pop();
                }
                else
                {
                    while (stack.Count > 0 && stack.Peek() != '(' && precedence[stack.Peek()] >= precedence[c])
                        postfix.Append(stack.Pop());
                    stack.Push(c);
                }
            }
            while (stack.Count > 0) postfix.Append(stack.Pop());
            return postfix.ToString();
        }

        private SyntaxNode BuildSyntaxTree(string postfix)
        {
            var stack = new Stack<SyntaxNode>();
            foreach (var c in postfix)
            {
                if (char.IsLetterOrDigit(c) || c == '#')
                {
                    var node = new SyntaxNode(c) { Position = _positionCounter++ };
                    _leafMap[node.Position] = c;
                    _followPos[node.Position] = new HashSet<int>();
                    stack.Push(node);
                }
                else if (c == '*') stack.Push(new SyntaxNode(c, stack.Pop()));
                else
                {
                    var right = stack.Pop();
                    var left = stack.Pop();
                    stack.Push(new SyntaxNode(c, left, right));
                }
            }
            return stack.Pop();
        }

        private void CalculateFunctions(SyntaxNode node)
        {
            if (node == null) return;

            CalculateFunctions(node.Left);
            CalculateFunctions(node.Right);

            if (node.IsLeaf)
            {
                node.IsNullable = false;
                node.FirstPos.Add(node.Position);
                node.LastPos.Add(node.Position);
            }
            else if (node.Symbol == '|')
            {
                node.IsNullable = node.Left.IsNullable || node.Right.IsNullable;
                node.FirstPos.UnionWith(node.Left.FirstPos);
                node.FirstPos.UnionWith(node.Right.FirstPos);
                node.LastPos.UnionWith(node.Left.LastPos);
                node.LastPos.UnionWith(node.Right.LastPos);
            }
            else if (node.Symbol == '.')
            {
                node.IsNullable = node.Left.IsNullable && node.Right.IsNullable;
                node.FirstPos.UnionWith(node.Left.FirstPos);
                if (node.Left.IsNullable) node.FirstPos.UnionWith(node.Right.FirstPos);
                node.LastPos.UnionWith(node.Right.LastPos);
                if (node.Right.IsNullable) node.LastPos.UnionWith(node.Left.LastPos);
            }
            else if (node.Symbol == '*')
            {
                node.IsNullable = true;
                node.FirstPos.UnionWith(node.Left.FirstPos);
                node.LastPos.UnionWith(node.Left.LastPos);
            }
        }

        private void ComputeFollowPos(SyntaxNode node)
        {
            if (node == null) return;
            if (node.Symbol == '.')
            {
                foreach (int i in node.Left.LastPos) _followPos[i].UnionWith(node.Right.FirstPos);
            }
            else if (node.Symbol == '*')
            {
                foreach (int i in node.Left.LastPos) _followPos[i].UnionWith(node.Left.FirstPos);
            }
            ComputeFollowPos(node.Left);
            ComputeFollowPos(node.Right);
        }

        private DeterministicFiniteAutomaton ConstructDfa(SyntaxNode root)
        {
            var dfa = new DeterministicFiniteAutomaton();
            var alphabet = _leafMap.Values.Where(c => c != '#').Distinct().ToList();
            dfa.Sigma.AddRange(alphabet);

            var statesMap = new List<HashSet<int>>();
            var queue = new Queue<HashSet<int>>();

            var startSet = root.FirstPos;
            statesMap.Add(startSet);
            queue.Enqueue(startSet);

            dfa.States.Add("q0");
            if (startSet.Any(p => _leafMap[p] == '#')) dfa.FinalStates.Add("q0");

            while (queue.Count > 0)
            {
                var currentSet = queue.Dequeue();
                var currentName = "q" + statesMap.FindIndex(s => s.SetEquals(currentSet));

                foreach (var symbol in alphabet)
                {
                    var nextSet = new HashSet<int>();
                    foreach (var pos in currentSet)
                    {
                        if (_leafMap[pos] == symbol) nextSet.UnionWith(_followPos[pos]);
                    }

                    if (nextSet.Count == 0) continue;

                    int existingIdx = statesMap.FindIndex(s => s.SetEquals(nextSet));
                    string nextName;

                    if (existingIdx == -1)
                    {
                        nextName = "q" + statesMap.Count;
                        statesMap.Add(nextSet);
                        dfa.States.Add(nextName);
                        queue.Enqueue(nextSet);
                        if (nextSet.Any(p => _leafMap[p] == '#')) dfa.FinalStates.Add(nextName);
                    }
                    else nextName = "q" + existingIdx;

                    dfa.AddTransition(currentName, symbol, nextName);
                }
            }
            return dfa;
        }
    }
}
