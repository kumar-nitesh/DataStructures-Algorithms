/********************************************************************************************
 * Binary Tree Diagonal Traversal
 * 
 * Source     : GeeksforGeeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/problems/diagonal-traversal-of-binary-tree
 * Solution   : DFS Approach
 * 
 * Time Complexity  : O(n)  
 * Space complexity : O(n)
 ********************************************************************************************/

using DataStructures.Algorithms.Tries;

namespace DataStructures.Algorithms.BinaryTree.Traversal
{
    internal class DiagonalTraversal : IExecute
    {
        int maxDiagonal = 0;

        public void Execute()
        {
            /*
                  1
                /   \
               2     3
              / \   / \
             4   5 6   7

            Diagonal 0: 1 3 7
            Diagonal 1: 2 5 6
            Diagonal 2: 4

            Output:
            1 3 7 2 5 6 4
            */

            Node root = new Node(1);

            root.Left = new Node(2);
            root.Right = new Node(3);

            root.Left.Left = new Node(4);
            root.Left.Right = new Node(5);

            root.Right.Left = new Node(6);
            root.Right.Right = new Node(7);

            var result = Traversal(root);

            Console.WriteLine("Diagonal Traversal:");

            foreach (var value in result)
            {
                Console.Write(value + " ");
            }

            Console.WriteLine();
        }

        public IList<int> Traversal(Node root)
        {
            var result = new List<int>();
            var map = new Dictionary<int, List<int>>();

            DFS(root, 0, map);

            for (int diagonal = 0; diagonal <= maxDiagonal; diagonal++)
            {
                result.AddRange(map[diagonal]);
            }

            return result;
        }

        /// <summary>
        /// Left  = diagonal + 1
        /// Right = same diagonal
        /// </summary>
        private void DFS(Node node,int diagonal, Dictionary<int, List<int>> map)
        {
            if (node == null)
                return;

            maxDiagonal = Math.Max(maxDiagonal, diagonal);

            if (!map.ContainsKey(diagonal))
            {
                map[diagonal] = new List<int>();
            }

            map[diagonal].Add(node.Data);

            // Left child -> next diagonal
            DFS(node.Left, diagonal + 1, map);

            // Right child -> same diagonal
            DFS(node.Right, diagonal, map);
        }
    }
}
