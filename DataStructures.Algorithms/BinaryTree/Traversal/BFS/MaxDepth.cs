/********************************************************************************************
 * Maximum Depth of Binary Tree or Height of a Binary Tree
 * 
 * Source     : LeetCode
 * Difficulty : Easy
 * Problem    : https://leetcode.com/problems/maximum-depth-of-binary-tree
 * Solution   : BFS Approach - Because it processes nodes level by level using a queue
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(w)  w -> Maximum width of the tree
 ********************************************************************************************/

using DataStructures.Algorithms.Tries;

namespace DataStructures.Algorithms.BinaryTree.Traversal.BFS
{
    public class MaxDepth : IExecute
    {
        /// <summary>
        /// Depth of the deepest node.
        /// </summary>
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("104. Maximum Depth of Binary Tree");

            // Sample Data: Constructing the binary tree
            BinaryTree tree = new BinaryTree();
            tree.Root = new Node(1);
            tree.Root.Left = new Node(2);
            tree.Root.Right = new Node(3);
            tree.Root.Left.Left = new Node(4);
            tree.Root.Left.Right = new Node(5);

            Console.WriteLine("Maximum Depth of Binary Tree: " + Depth(tree.Root));
        }

        public int Depth(Node root)
        {
            if (root == null)
                return 0;

            Queue<Node> queue = new();
            queue.Enqueue(root);
            int depth = 0;

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;

                for (int i = 0; i < levelSize; i++)
                {
                    Node node = queue.Dequeue();

                    if (node.Left != null)
                        queue.Enqueue(node.Left);

                    if (node.Right != null)
                        queue.Enqueue(node.Right);
                }

                depth++;
            }

            return depth;
        }
    }
}