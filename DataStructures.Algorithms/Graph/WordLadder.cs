/********************************************************************************************
 * Word Ladder Problem
 * 
 * Source     : Leetcode
 * Difficulty : Graph - Hard
 * Problem    : https://leetcode.com/problems/word-ladder
 * Solution   : https://www.youtube.com/watch?v=ZVJ3asMoZ18
 * 
 * Time Complexity  : O(N × L²)       
 * Space Complexity : O(N × L) 
 ********************************************************************************************/


namespace DataStructures.Algorithms.Graph
{
    public class WordLadder : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("127. Word Ladder");

            string beginWord = "hit";
            string endWord = "cog";
            var wordList = new List<string>
            {
                "hot", "dot", "dog", "lot", "log", "cog"
            };
            var result = LadderLength(beginWord, endWord, wordList);
            Console.WriteLine(result);  
        }

        public int LadderLength(string beginWord, string endWord, IList<string> wordList)
        {
            HashSet<string> wordSet = new HashSet<string>(wordList);

            if (!wordSet.Contains(endWord))
                return 0;

            Queue<(string word, int length)> queue = new Queue<(string, int)>();
            queue.Enqueue((beginWord, 1));

            HashSet<string> visited = new HashSet<string>();
            visited.Add(beginWord);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                string word = current.word;
                int length = current.length;

                if(word == endWord)
                    return length;

                var wordArray = word.ToCharArray();

                for (int i = 0; i < wordArray.Length; i++)
                {
                    char originalChar = wordArray[i];

                    for (char c = 'a'; c <= 'z'; c++)
                    {
                        if (c == originalChar)
                            continue;

                        wordArray[i] = c;
                        string nextWord = new string(wordArray);

                        if(wordSet.Contains(nextWord) && !visited.Contains(nextWord))
                        {
                            visited.Add(nextWord);
                            queue.Enqueue((nextWord, length + 1));
                        }
                    }

                    wordArray[i] = originalChar;
                }
            }        

            return 0;
        }   
    }
}
