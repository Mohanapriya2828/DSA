using RecursiveAlgorithms.Models;
using RecursiveAlgorithms.Views;

namespace RecursiveAlgorithms.Controllers
{
    public class TowerOfHanoiController
    {
        private readonly TowerOfHanoiModel _model;
        private readonly TowerOfHanoiView _view;

        public TowerOfHanoiController(int disks)
        {
            _model = new TowerOfHanoiModel(disks);
            _view = new TowerOfHanoiView();
        }

        public void Run()
        {
            _view.DisplayHeader(_model.DiskCount);
            _model.Solve(_model.DiskCount, 'A', 'B', 'C');
        }
    }
}
