using System;
using System.Collections.Generic;

namespace TextAnalyzerTree
{
    internal class WordRecord
    {
        private string word;
        private int frequency;
        private List<int> lineNumbers;

        public string Word
        {
            get { return word; }
            set { word = value; }
        }
        public int Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }
        public List<int> LineNumbers
        {
            get { return lineNumbers; }
            set { lineNumbers = value; }
        }
        public WordRecord(string word, int lineNumber)
        {
            Word = word;
            Frequency = 1;
            LineNumbers = new List<int> { lineNumber };
        }
        public void AddOccurrence(int lineNumber)
        {
            Frequency++;
            if (!LineNumbers.Contains(lineNumber))
                LineNumbers.Add(lineNumber);
        }
    }
}
