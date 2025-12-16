using System;
using System.Collections.Generic;

namespace TextAnalyzerTree
{
    internal class BinaryTree
    {
        private TreeNode root;

        public BinaryTree()
        {
            root = null;
        }

        public void Insert(string word, int lineNumber)
        {
            word = word.ToLower();
            root = InsertRec(root, word, lineNumber);
        }

        private TreeNode InsertRec(TreeNode node, string word, int lineNumber)
        {
            if (node == null)                
                return new TreeNode(new WordRecord(word, lineNumber));

            int comparison = string.Compare(word, node.WordData.Word);

            if (comparison == 0)
            {
                node.WordData.AddOccurrence(lineNumber);
            }
            else if (comparison < 0)
            {
                node.Left = InsertRec(node.Left, word, lineNumber);
            }
            else
            {
                node.Right = InsertRec(node.Right, word, lineNumber);
            }

            return node;
        }
        public void DisplayAnyOrder()
        {
            DisplayUnordered(root);
        }

        private void DisplayUnordered(TreeNode node)
        {
            if (node != null)
            {
                Console.WriteLine($"{node.WordData.Word}: {node.WordData.Frequency} times");
                DisplayUnordered(node.Left);
                DisplayUnordered(node.Right);
            }
        }
        public void DisplayInOrder()
        {
            InOrderTraversal(root);
        }

        private void InOrderTraversal(TreeNode node)
        {
            if (node != null)
            {
                InOrderTraversal(node.Left);
                Console.WriteLine($"{node.WordData.Word}: {node.WordData.Frequency} times");
                InOrderTraversal(node.Right);
            }
        }

        public int CountUniqueWords()
        {
            return CountNodes(root);
        }

        private int CountNodes(TreeNode node)
        {
            if (node == null)
                return 0;

            return 1 + CountNodes(node.Left) + CountNodes(node.Right);
        }

        public WordRecord GetLongestWord()
        {
            return FindLongestWord(root, null);
        }

        private WordRecord FindLongestWord(TreeNode node, WordRecord currentLongest)
        {
            if (node == null)
                return currentLongest;

            if (currentLongest == null || node.WordData.Word.Length > currentLongest.Word.Length)
                currentLongest = node.WordData;

            currentLongest = FindLongestWord(node.Left, currentLongest);
            currentLongest = FindLongestWord(node.Right, currentLongest);

            return currentLongest;
        }

        public WordRecord GetMostFrequentWord()
        {
            return FindMostFrequentWord(root, null);
        }

        private WordRecord FindMostFrequentWord(TreeNode node, WordRecord currentMax)
        {
            if (node == null)
                return currentMax;

            if (currentMax == null || node.WordData.Frequency > currentMax.Frequency)
                currentMax = node.WordData;

            currentMax = FindMostFrequentWord(node.Left, currentMax);
            currentMax = FindMostFrequentWord(node.Right, currentMax);

            return currentMax;
        }

        public WordRecord FindWord(string word)
        {
            return FindWordRec(root, word.ToLower());
        }

        private WordRecord FindWordRec(TreeNode node, string word)
        {
            if (node == null)
                return null;

            int comparison = string.Compare(word, node.WordData.Word);

            if (comparison == 0)
                return node.WordData;
            else if (comparison < 0)
                return FindWordRec(node.Left, word);
            else
                return FindWordRec(node.Right, word);
        }

        public void DisplayAnyOrder(StreamWriter writer)
        {
            DisplayUnorderedToFile(root, writer);
        }
        private void DisplayUnorderedToFile(TreeNode node, StreamWriter writer)
        {
            if (node != null)
            {
                writer.WriteLine($"{node.WordData.Word}: {node.WordData.Frequency} times");
                DisplayUnorderedToFile(node.Left, writer);
                DisplayUnorderedToFile(node.Right, writer);
            }
        }

        public void DisplayInOrder(StreamWriter writer)
        {
            DisplayInOrderToFile(root, writer);
        }

        private void DisplayInOrderToFile(TreeNode node, StreamWriter writer)
        {
            if (node != null)
            {
                DisplayInOrderToFile(node.Left, writer);
                writer.WriteLine($"{node.WordData.Word}: {node.WordData.Frequency} times");
                DisplayInOrderToFile(node.Right, writer);
            }
        }
    }
}
