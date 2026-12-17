/********************************************************************************************
 * Binary Tree - Preorder Traversal (Root Left Right)
 * 
 * Explores as far as possible along a branch before exploring the next branch.
 * Visits root first, then left subtree, then right subtree.
 * 
 * Source     : Geeks for Geeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/dsa/tree-traversals-inorder-preorder-and-postorder/
 *              https://www.youtube.com/shorts/8ZG07luIo00
 *              https://www.youtube.com/watch?v=5NiXlPrLslg
 * Solution   : DFS Approach
 * 
 * Usage      : To create a copy of the tree
 *              To get prefix expressions
 *              Folder hierarchy, Building menus/UI trees
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(h)  h -> Height of the tree (recursion stack)
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.DFS
{
    public class PreOrderTraversal : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("Binary Tree - Preorder Traversal (Root Left Right)");

            // Sample Data: Constructing the binary tree
            BinaryTree tree = new BinaryTree();
            tree.Root = new Node(1);
            tree.Root.Left = new Node(2);
            tree.Root.Right = new Node(3);
            tree.Root.Left.Left = new Node(4);
            tree.Root.Left.Right = new Node(5);

            Console.WriteLine("Preorder traversal: ");
            PreOrder(tree.Root);
            Console.WriteLine();
        }

        /// <summary>
        /// Preorder (Root Left Right)
        /// Visits root node first, then recursively traverses left subtree, then right subtree
        /// T(n) = T(k) + T(n – k – 1) + c
        /// Where k is the number of nodes on one side of the root 
        /// and n-k-1 on the other side
        /// Time Complexity: O(n) 
        /// </summary>
        public void PreOrder(Node node)
        {
            if (node == null)
                return;

            Console.Write(node.Data + " ");
            PreOrder(node.Left);
            PreOrder(node.Right);
        }
    }
}