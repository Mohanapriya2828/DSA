using SearchingAlgorithms.Models;
using SearchingAlgorithms.Views;
using System.Linq;

namespace SearchingAlgorithms.Controllers
{
    public class LinearSearchController
    {
        private readonly TitanicDataset _dataset;
        private readonly LinearSearchModel _model;
        private readonly LinearSearchView _view;

        public LinearSearchController(TitanicDataset dataset)
        {
            _dataset = dataset;
            _model = new LinearSearchModel();
            _view = new LinearSearchView();
        }

        public void Run(string name)
        {
            var result = _model.LinearSearch(_dataset.Passengers, name);
            _view.Display(result);
        }
    }
}
