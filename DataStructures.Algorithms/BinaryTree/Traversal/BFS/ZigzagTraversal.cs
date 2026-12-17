/********************************************************************************************
 * Binary Tree Zigzag(Spiral) Level Order Traversal
 * 
 * Source     : LeetCode
 * Difficulty : Medium
 * Problem    : https://leetcode.com/problems/binary-tree-zigzag-level-order-traversal
 * Solution   : BFS Approach - Because it processes nodes level by level using a queue
 * 
 * Time Complexity  : O(n)  n -> Number of Nodes in the tree      
 * Space complexity : O(w)  w -> Maximum width of the tree
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.BFS
{
    public class ZigzagTraversal : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("103. Binary Tree Zigzag Level Order Traversal");

            // Sample Data: Constructing the binary tree
            Node root = new Node(3)
            {
                Left = new Node(9),
                Right = new Node(20)
                {
                    Left = new Node(15),
                    Right = new Node(7)
                }
            };

            var result = ZigzagLevelOrder(root);
            foreach (IList<int> level in result)
            {
                Console.WriteLine("[" + string.Join(", ", level) + "]");
            }
        }

        public IList<IList<int>> ZigzagLevelOrder(Node root)
        {
            var result = new List<IList<int>>();

            if (root == null)
                return result;

            var queue = new Queue<Node>();
            queue.Enqueue(root);

            bool leftToRight = true;

            while (queue.Count > 0)
            {
                int size = queue.Count;
                var level = new int[size];

                // Traverse all nodes at the current level
                for (int i = 0; i < size; i++)
                {
                    var node = queue.Dequeue();

                    int index = leftToRight ? i : size - 1 - i;
                    level[index] = node.Data;

                    if (node.Left != null)
                        queue.Enqueue(node.Left);

                    if (node.Right != null)
                        queue.Enqueue(node.Right);
                }

                result.Add(level);
                leftToRight = !leftToRight;
            }

            return result;
        }
    }
}
