/********************************************************************************************
 * Binary Tree - Postorder Traversal (Left Right Root)
 * 
 * Explores as far as possible along a branch before exploring the next branch.
 * Visits left subtree first, then right subtree, then root.
 * 
 * Source     : Geeks for Geeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/dsa/tree-traversals-inorder-preorder-and-postorder/
 *              https://www.youtube.com/shorts/8ZG07luIo00
 *              https://www.youtube.com/watch?v=5NiXlPrLslg
 * Solution   : DFS Approach
 * 
 * Usage      : To delete the tree
 *              To get the postfix expression
 *              Helps in garbage collection algorithms
 *              Memory deallocation in trees
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(h)  h -> Height of the tree (recursion stack)
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.DFS
{
    public class PostOrderTraversal : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("Binary Tree - Postorder Traversal (Left Right Root)");

            // Sample Data: Constructing the binary tree
            BinaryTree tree = new BinaryTree();
            tree.Root = new Node(1);
            tree.Root.Left = new Node(2);
            tree.Root.Right = new Node(3);
            tree.Root.Left.Left = new Node(4);
            tree.Root.Left.Right = new Node(5);

            Console.WriteLine("Postorder traversal: ");
            PostOrder(tree.Root);
            Console.WriteLine();
        }

        /// <summary>
        /// Postorder (Left Right Root)
        /// Recursively traverses left subtree, then right subtree, then visits root
        /// To delete the tree
        /// To get the postfix expression
        /// Helps in garbage collection algorithms
        /// T(n) = T(k) + T(n – k – 1) + c
        /// Where k is the number of nodes on one side of the root 
        /// and n-k-1 on the other side
        /// Time Complexity: O(n) 
        /// </summary>
        public void PostOrder(Node node)
        {
            if (node == null)
                return;

            PostOrder(node.Left);
            PostOrder(node.Right);
            Console.Write(node.Data + " ");
        }
    }
}