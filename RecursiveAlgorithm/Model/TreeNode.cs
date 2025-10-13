using System;
using System.Collections.Generic;

namespace RecursiveAlgorithms.Models
{
    public class TreeNode
    {
        public string EmployeeName { get; set; }
        public List<TreeNode> Subordinates { get; set; }

        public TreeNode(string name)
        {
            EmployeeName = name;
            Subordinates = new List<TreeNode>();
        }

        public void AddSubordinate(TreeNode node)
        {
            Subordinates.Add(node);
        }
    }
}
