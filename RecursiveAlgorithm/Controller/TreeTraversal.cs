using RecursiveAlgorithms.Models;
using RecursiveAlgorithms.Views;

namespace RecursiveAlgorithms.Controllers
{
    public class TreeTraversalController
    {
        private readonly TreeTraversalView _view;

        public TreeTraversalController()
        {
            _view = new TreeTraversalView();
        }

        public void Run()
        {
            TreeNode ceo = new TreeNode("CEO");
            TreeNode manager1 = new TreeNode("Manager 1");
            TreeNode manager2 = new TreeNode("Manager 2");
            TreeNode emp1 = new TreeNode("Employee 1");
            TreeNode emp2 = new TreeNode("Employee 2");
            TreeNode emp3 = new TreeNode("Employee 3");

            manager1.AddSubordinate(emp1);
            manager1.AddSubordinate(emp2);
            manager2.AddSubordinate(emp3);
            ceo.AddSubordinate(manager1);
            ceo.AddSubordinate(manager2);

            _view.DisplayHeader();
            _view.DisplayTraversal("Preorder", ceo, PreOrder);
        }

        private void PreOrder(TreeNode node)
        {
            if (node == null) return;

            System.Console.WriteLine(node.EmployeeName);
            foreach (var subordinate in node.Subordinates)
            {
                PreOrder(subordinate);
            }
        }
    }
}
