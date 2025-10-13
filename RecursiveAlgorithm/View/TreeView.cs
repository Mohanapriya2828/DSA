using System;
using RecursiveAlgorithms.Models;

namespace RecursiveAlgorithms.Views
{
    public class TreeTraversalView
    {
        public void DisplayHeader()
        {
            Console.WriteLine("Company Hierarchy Tree Traversal");
        }

        public void DisplayTraversal(string type, TreeNode root, Action<TreeNode> traversal)
        {
            Console.WriteLine($"\n{type} Traversal:");
            traversal(root);
        }
    }
}
