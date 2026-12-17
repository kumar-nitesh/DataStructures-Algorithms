/********************************************************************************************
 * Diameter of Binary Tree
 * 
 * Source     : LeetCode
 * Difficulty : Medium
 * Problem    : https://leetcode.com/problems/diameter-of-binary-tree
 * Solution   : DFS Approach
 * 
 * Time Complexity  : O(n)  
 * Space complexity : O(h)
 ********************************************************************************************/

using DataStructures.Algorithms.Tries;

namespace DataStructures.Algorithms.BinaryTree
{
    public class Diameter : IExecute
    {
        int currentDiameter = 0;

        /// <summary>
        /// Longest path between any two nodes.
        /// </summary>
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("543. Diameter of Binary Tree");

            /*
                   1
                  / \
                 2   3
                / \
               4   5

            Longest Path:

            4 -> 2 -> 1 -> 3

            Diameter = 3 edges
            */

            Node root = new Node(1);

            root.Left = new Node(2);
            root.Right = new Node(3);

            root.Left.Left = new Node(4);
            root.Left.Right = new Node(5);

            int diameter = DiameterOfBinaryTree(root);

            Console.WriteLine($"Diameter = {diameter}");
        }

        /// <summary>
        /// Time Complexity : O(n * n)
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public int DiameterOfBinaryTree(Node root)
        {
            Height(root);

            return currentDiameter;
        }

        /// <summary>
        /// Time Complexity : O(n)
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public int Height(Node root)
        {
            if (root == null)
                return 0;

            int leftHeight = Height(root.Left);
            int rightHeight = Height(root.Right);
            int height = Math.Max(leftHeight, rightHeight) + 1;

            // current diameter of the node = leftHeight + rightHeight
            currentDiameter = Math.Max(currentDiameter, leftHeight + rightHeight);

            return height;
        }

    }
}