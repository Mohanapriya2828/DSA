using System.Linq;
using SearchingAlgorithms.Models;
using SearchingAlgorithms.Views;

namespace SearchingAlgorithms.Controllers
{
    public class JumpSearchController
    {
        private readonly TitanicDataset _dataset;
        private readonly JumpSearchModel _model;
        private readonly JumpSearchView _view;

        public JumpSearchController(TitanicDataset dataset)
        {
            _dataset = dataset;
            _model = new JumpSearchModel();
            _view = new JumpSearchView();
        }

        public void Run(int id)
        {
            var sorted = _dataset.Passengers.OrderBy(p => p.PassengerId).ToList();
            var result = _model.JumpSearchById(sorted, id);
            _view.Display(result);
        }
    }
}
