using System;
using System.Collections.Generic;
using System.Linq;

namespace RegexToDFA.Core
{
    /// <summary>
    /// Represents a leaf or internal node in the Regex Syntax Tree.
    /// </summary>
    public class SyntaxNode
    {
        public char Symbol { get; }
        public SyntaxNode Left { get; }
        public SyntaxNode Right { get; }
        public int Position { get; set; } = -1;

        public bool IsNullable { get; set; }
        public HashSet<int> FirstPos { get; } = new HashSet<int>();
        public HashSet<int> LastPos { get; } = new HashSet<int>();

        public SyntaxNode(char symbol, SyntaxNode left = null, SyntaxNode right = null)
        {
            Symbol = symbol;
            Left = left;
            Right = right;
        }

        public bool IsLeaf => Left == null && Right == null;
    }
}
