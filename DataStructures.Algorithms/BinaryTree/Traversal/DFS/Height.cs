using DataStructures.Algorithms.Tries;

namespace DataStructures.Algorithms.BinaryTree.Traversal.DFS
{
    internal class Height : IExecute
    {
        public void Execute()
        {
            /*
                 1
                / \
               2   3
              /
             4

           Height / Max Depth = 3
           */

            Node root = new Node(1);

            root.Left = new Node(2);
            root.Right = new Node(3);

            root.Left.Left = new Node(4);

            int depth = FindHeight(root);
            Console.WriteLine($"Height using DFS Recursion = {depth}");
        }

        /// <summary>
        /// Longest path from the root to a leaf node.
        /// </summary>
        public int FindHeight(Node root)
        {
            if (root == null)
                return 0;

            int leftHeight = FindHeight(root.Left);
            int rightHeight = FindHeight(root.Right);
            int height = Math.Max(leftHeight, rightHeight) + 1;
            return height;
        }
    }
}
