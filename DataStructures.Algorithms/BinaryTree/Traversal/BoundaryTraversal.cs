/********************************************************************************************
 * Binary Tree Boundary Traversal
 * 
 * Source     : GeeksforGeeks
 * Difficulty : Medium
 * Problem    : https://www.geeksforgeeks.org/problems/boundary-traversal-of-binary-tree
 * Solution   : https://www.hellointerview.com/community/questions/binary-tree-boundary/cm5eguhab02fj838olr9v1nrq
 * 
 * Time Complexity  : O(n log n)    
 * Space complexity : O(n)
 ********************************************************************************************/

namespace DataStructures.Algorithms.BinaryTree.Traversal.Traversal
{
    public class BoundaryTraversal : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################GeeksforGeeks#####################");
            Console.WriteLine("Boundary Traversal of Binary Tree");

            /*
                    1
                  /   \
                 2     3
                / \   / \
               4   5 6   7
                  / \
                 8   9
 
            Expected: 1 2 4 8 9 6 7 3
            */

            Node root = new(1);

            root.Left = new Node(2);
            root.Right = new Node(3);

            root.Left.Left = new Node(4);
            root.Left.Right = new Node(5);

            root.Right.Left = new Node(6);
            root.Right.Right = new Node(7);

            root.Left.Right.Left = new Node(8);
            root.Left.Right.Right = new Node(9);

            IList<int> boundary = Traversal(root);

            Console.WriteLine("Boundary Traversal:");

            foreach (int value in boundary)
            {
                Console.Write(value + " ");
            }

            Console.WriteLine();

        }

        /// <summary>
        /// Root + Left Boundary + Leaf Traversal + Right Boundary(reversed)
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<int> Traversal(Node root)
        {
            var result = new List<int>();

            if (root == null)
                return result;

            if(!IsLeaf(root))
                result.Add(root.Data);

            AddLeftBoundary(root.Left, result);
            LeafTraversal(root, result);
            AddRightBoundary(root.Right, result);

            return result;
        }

        private void AddLeftBoundary(Node node, List<int> result)
        {
            while(node != null)
            {
                if (!IsLeaf(node))
                    result.Add(node.Data);

                if (node.Left != null)
                    node = node.Left;
                else
                    node = node.Right;
            }
        }

        private void LeafTraversal(Node node, List<int> result)
        {
            if (node == null)
                return;

            if (IsLeaf(node))
            {
                result.Add(node.Data);
                return;
            }

            LeafTraversal(node.Left, result);
            LeafTraversal(node.Right, result);
        }

        private void AddRightBoundary(Node node, List<int> result)
        {
            var temp = new List<int>();

            while (node != null)
            {
                if (!IsLeaf(node))
                    temp.Add(node.Data);

                if (node.Right != null)
                    node = node.Right;
                else
                    node = node.Left;
            }

            for (int i = temp.Count - 1; i >= 0; i--)
            {
                result.Add(temp[i]);
            }
        }

        private bool IsLeaf(Node node)
        {
            return node.Left == null && node.Right == null;
        }
    }
}
