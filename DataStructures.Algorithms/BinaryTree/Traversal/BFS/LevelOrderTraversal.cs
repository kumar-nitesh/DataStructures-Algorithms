/*/********************************************************************************************
 * Binary Tree - Breadth-First Traversal (BFT)
 * 
 * Explores nodes level by level from top to bottom.
 * 
 * Source     : LeetCode
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/dsa/tree-traversals-inorder-preorder-and-postorder/
 *              https://www.youtube.com/shorts/8ZG07luIo00
 *              https://www.youtube.com/watch?v=5NiXlPrLslg
 * Solution   : BFS Approach
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(w)  w -> Maximum width of the tree
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.BFS
{
    public class LevelOrderTraversal : IExecute
    {
        /// <summary>
        /// Level Order in a Binary Tree - Using Queue.
        /// </summary>
        /// Time Complexity: O(n) where n is no. of nodes.
        /// Space Complexity: O(n) where n is no. of nodes.
        public IList<IList<int>> LevelOrder(Node root)
        {
            var result = new List<IList<int>>();

            if(root == null)
            {
                return result;
            }

            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);
            
            while (queue.Count > 0)
            {
                // Get the number of nodes at the current level
                int levelSize = queue.Count;

                var level = new List<int>();

                // Traverse all nodes at the current level
                for (int i = 0; i < levelSize; i++)
                {
                    Node node = queue.Dequeue();
                    level.Add(node.Data);

                    if (node.Left != null)
                        queue.Enqueue(node.Left);

                    if (node.Right != null)
                        queue.Enqueue(node.Right);
                }

                result.Add(level);
            }

            //result.Reverse(); // leetcode 107. Binary Tree Level Order Traversal II

            return result;
        }

        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("102. Binary Tree Level Order Traversal");

            // Sample Data: Constructing the binary tree
            /*
                    1
                  /   \
                 2     3
                / \   / \
               4  5  6  7
            */

            BinaryTree tree = new BinaryTree();
            tree.Root = new Node(1);

            tree.Root.Left = new Node(2);
            tree.Root.Right = new Node(3);

            tree.Root.Left.Left = new Node(4);
            tree.Root.Left.Right = new Node(5);

            tree.Root.Right.Left = new Node(6);
            tree.Root.Right.Right = new Node(7);

            Console.WriteLine("Level Order Traversal of binary tree is - ");
            var result = LevelOrder(tree.Root);

            foreach (var level in result)
            {
                Console.Write("[ ");

                foreach (var value in level)
                {
                    Console.Write(value + " ");
                }

                Console.WriteLine("]");
            }
        }
    }
}