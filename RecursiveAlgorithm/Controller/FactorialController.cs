using RecursiveAlgorithms.Models;
using RecursiveAlgorithms.Views;

namespace RecursiveAlgorithms.Controllers
{
    public class FactorialController
    {
        private readonly FactorialModel _model;
        private readonly FactorialView _view;

        public FactorialController(int number)
        {
            _model = new FactorialModel(number);
            _view = new FactorialView();
        }

        public void Run()
        {
            long result = _model.CalculateFactorial(_model.Number);
            _view.DisplayResult(_model.Number, result);
        }
    }
}
