/********************************************************************************************
 * Binary Tree - Inorder Traversal (Left Root Right)
 * 
 * Explores as far as possible along a branch before exploring the next branch.
 * Visits left subtree first, then root, then right subtree.
 * 
 * Source     : Geeks for Geeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/dsa/tree-traversals-inorder-preorder-and-postorder/
 *              https://www.youtube.com/shorts/8ZG07luIo00
 *              https://www.youtube.com/watch?v=5NiXlPrLslg
 * Solution   : DFS Approach
 * 
 * Usage      : In BST, it gives nodes in non-decreasing order
 *              To get infix expressions
 *              Expression tree evaluation
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(h)  h -> Height of the tree (recursion stack)
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.DFS
{
    public class InOrderTraversal : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("Binary Tree - Inorder Traversal (Left Root Right)");

            // Sample Data: Constructing the binary tree
            BinaryTree tree = new BinaryTree();
            tree.Root = new Node(1);
            tree.Root.Left = new Node(2);
            tree.Root.Right = new Node(3);
            tree.Root.Left.Left = new Node(4);
            tree.Root.Left.Right = new Node(5);

            Console.WriteLine("Inorder traversal: ");
            InOrder(tree.Root);
            Console.WriteLine();
        }

        /// <summary>
        /// Inorder (Left Root Right)
        /// Recursively traverses left subtree, visits root, then traverses right subtree
        /// In BST, it gives nodes in non-decreasing order
        /// T(n) = T(k) + T(n – k – 1) + c
        /// Where k is the number of nodes on one side of the root 
        /// and n-k-1 on the other side
        /// Time Complexity: O(n) 
        /// </summary>
        public void InOrder(Node node)
        {
            if (node == null)
                return;

            InOrder(node.Left);
            Console.Write(node.Data + " ");
            InOrder(node.Right);
        }
    }
}