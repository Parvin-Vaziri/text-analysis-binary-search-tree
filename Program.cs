using System.Text.RegularExpressions;

namespace TextAnalyzerTree
{
    internal class Program
    {
        static string[] linesInFile = Array.Empty<string>();
        static BinaryTree binaryTree = new BinaryTree();

        static void Main(string[] args)
        {
            Console.Write("Enter the name of the text file (e.g. sherlock.txt or mobydick.txt): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("\nInvalid input. Program will exit.");
                return;
            }

            string fileName = input.Trim();

            if (!File.Exists(fileName))
            {
                Console.WriteLine("\nError: The file \"{0}\" was not found. Please check the name and try again.\n", fileName);
                return;
            }

            LoadFileIntoBinaryTree(fileName);
            ShowMenu();
        }

        static void LoadFileIntoBinaryTree(string fileName)
        {
            linesInFile = File.ReadAllLines(fileName);
            int lineNumber = 0;
            int numberWords = 0;
            char[] delimiters = {
                ' ', ',', '"', ':', ';', '?', '!', '-', '.', '\'', '*',
                '(', ')', '[', ']', '{', '}', '/', '\\'
            };

            foreach (string line in linesInFile)
            {
                lineNumber++;
                string[] wordsInLine = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in wordsInLine)
                {
                    if (isWord(word))
                    {
                        numberWords++;
                        binaryTree.Insert(word.ToLower(), lineNumber);
                    }
                }
            }

            Console.WriteLine("\nFile loaded successfully. {0} words processed.\n", numberWords);
        }

        static void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Display number of unique words");
                Console.WriteLine("2. Display all words and their frequency (any order)");
                Console.WriteLine("3. Display all words and their frequency (alphabetical order)");
                Console.WriteLine("4. Show longest word");
                Console.WriteLine("5. Show most frequent word");
                Console.WriteLine("6. Find line numbers of a specific word");
                Console.WriteLine("7. Check frequency of a specific word");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option (0-7): ");

                string? rawChoice = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(rawChoice))
                {
                    string choice = rawChoice.Trim();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine($"\nNumber of unique words: {binaryTree.CountUniqueWords()}");
                            break;

                        case "2":
                            Console.WriteLine("\nWords (any order):");
                            binaryTree.DisplayAnyOrder();
                            using (StreamWriter writerUnordered = new StreamWriter("words_unordered.txt"))
                            {
                                writerUnordered.WriteLine("Words (any order):\n");
                                binaryTree.DisplayAnyOrder(writerUnordered);
                            }
                            Console.WriteLine("\nWords saved to 'words_unordered.txt'.");
                            break;

                        case "3":
                            Console.WriteLine("\nWords (alphabetical order):");
                            binaryTree.DisplayInOrder();
                            using (StreamWriter writerOrdered = new StreamWriter("words_ordered.txt"))
                            {
                                writerOrdered.WriteLine("Words (alphabetical order):\n");
                                binaryTree.DisplayInOrder(writerOrdered);
                            }
                            Console.WriteLine("\nWords saved to 'words_ordered.txt'.");
                            break;

                        case "4":
                            WordRecord longest = binaryTree.GetLongestWord();
                            Console.WriteLine($"\nLongest word: {longest.Word} ({longest.Frequency} times)");
                            break;

                        case "5":
                            WordRecord mostFrequent = binaryTree.GetMostFrequentWord();
                            Console.WriteLine($"\nMost frequent word: {mostFrequent.Word} ({mostFrequent.Frequency} times)");
                            break;

                        case "6":
                            Console.Write("\nEnter a word to find line numbers: ");
                            string? searchinput = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(searchinput))
                            {
                                string word = searchinput.Trim().ToLower();
                                WordRecord result = binaryTree.FindWord(word);
                                if (result != null)
                                    Console.WriteLine($"\n'{result.Word}' found on lines: {string.Join(", ", result.LineNumbers)}");
                                else
                                    Console.WriteLine($"\n'{word}' not found in the text.");
                            }
                            else
                            {
                                Console.WriteLine("\nInvalid input.");
                            }
                            break;

                        case "7":
                            Console.Write("\nEnter a word to check frequency: ");
                            string? freqinput = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(freqinput))
                            {
                                string freqWord = freqinput.Trim().ToLower();
                                WordRecord freqResult = binaryTree.FindWord(freqWord);
                                if (freqResult != null)
                                    Console.WriteLine($"\n'{freqResult.Word}' occurred {freqResult.Frequency} times.");
                                else
                                    Console.WriteLine($"\n'{freqWord}' not found in the text.");
                            }
                            else
                            {
                                Console.WriteLine("\nInvalid input.");
                            }
                            break;

                        case "0":
                            Console.WriteLine("\nGoodbye!");
                            return;

                        default:
                            Console.WriteLine("\nInvalid choice. Please enter a number between 0 and 7.");
                            break;
                    }
                }
            }
        }

        static Boolean isWord(string str)
        {
            return Regex.IsMatch(str, @"\b(?:[a-z]{2,}|[ai])\b", RegexOptions.IgnoreCase);
        }
    }
}
