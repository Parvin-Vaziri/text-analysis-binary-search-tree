using System;

namespace TextAnalyzerTree
{
    internal class TreeNode
    {
        public WordRecord wordData;
        public TreeNode left;
        public TreeNode right;
        public WordRecord WordData
        {
            get { return wordData; }
            set { wordData = value; }
        }
        public TreeNode Left
        {
            get { return left; }
            set { left = value; }
        }
        public TreeNode Right
        {
            get { return right; }
            set { right = value; }
        }
        public TreeNode(WordRecord wordData)
        {
            WordData = wordData;
            Left = null;
            Right = null;
        }
    }
}
