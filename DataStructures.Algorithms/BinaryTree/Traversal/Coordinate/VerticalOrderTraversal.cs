/********************************************************************************************
 * Binary Tree Vertical Traversal
 * 
 * Source     : GeeksforGeeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/problems/print-a-binary-tree-in-vertical-order
 * Solution   : 
 * 
 * Time Complexity  : O(n log n)     
 * Space complexity : O(n)
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal
{
    internal class VerticalOrderTraversal : IExecute
    {
        private int minColumn = 0;
        private int maxColumn = 0;

        public void Execute()
        {
            /*
                    1
                  /   \
                 2     3
                  \   /
                   4 5

               Coordinates:

               1-> (0, 0)
               2-> (-1, 1)
               3-> (1, 1)
               4-> (0, 2)
               5-> (0, 2)

               Expected:

               [
                   [2],
                   [1,4,5],
                   [3]
               ]
             */

            Node root = new Node(1);
            root.Left = new Node(2);
            root.Right = new Node(3);

            root.Left.Right = new Node(4);
            root.Right.Left = new Node(5);

            var result = VerticalTraversal(root);

            foreach (var column in result)
            {
                Console.Write("[ ");

                foreach (var value in column)
                {
                    Console.Write(value + " ");
                }

                Console.WriteLine("]");
            }

        }

        /// <summary>
        /// Left  child => (col - 1, row + 1)
        /// Right child => (col + 1, row + 1)
        /// Traversal O(n) + Coordinate collection O(n log n) + Sorting O(n)
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<IList<int>> VerticalTraversal(Node root)
        {
            var result = new List<IList<int>>();
            var map = new Dictionary<int, List<int>>();

            DFS(root, 0, map);

            for (int col = minColumn; col <= maxColumn; col++)
            {
                if (map.ContainsKey(col))
                {
                    result.Add(map[col]);
                }
            }

            return result;
        }

        private void DFS(Node node, int col, Dictionary<int, List<int>> map)
        {
            if (node == null)
                return;

            minColumn = Math.Min(minColumn, col);
            maxColumn = Math.Max(maxColumn, col);

            if (!map.ContainsKey(col))
                map[col] = new List<int>();

            map[col].Add(node.Data);

            DFS(node.Left, col - 1, map);
            DFS(node.Right, col + 1, map);
        }
    }
}