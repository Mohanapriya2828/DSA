using System.Linq;
using SearchingAlgorithms.Models;
using SearchingAlgorithms.Views;

namespace SearchingAlgorithms.Controllers
{
	public class BinarySearchController
	{
		private readonly TitanicDataset _dataset;
		private readonly BinarySearchModel _model;
		private readonly BinarySearchView _view;

		public BinarySearchController(TitanicDataset dataset)
		{
			_dataset = dataset;
			_model = new BinarySearchModel();
			_view = new BinarySearchView();
		}

		public void Run(double fare)
		{
			var sorted = _dataset.Passengers.OrderBy(p => p.Fare).ToList();
			var result = _model.BinarySearchByFare(sorted, fare);
			_view.Display(result);
		}
	}
}
