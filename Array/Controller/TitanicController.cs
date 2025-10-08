using System;
using TitanicArrayApp.Model;
using TitanicArrayApp.View;

namespace TitanicArrayApp.Controller
{
    public class TitanicController
    {
        private TitanicData _model;
        private ConsoleView _view;

        public TitanicController(TitanicData model, ConsoleView view)
        {
            _model = model;
            _view = view;
        }

        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Titanic Array App ---");
                Console.WriteLine("1. View all passengers");
                Console.WriteLine("2. Linear Search Passenger");
                Console.WriteLine("3. Binary Search Passenger");
                Console.WriteLine("4. Sort Passengers");
                Console.WriteLine("5. Frequency Analysis (Gender)");
                Console.WriteLine("6. Frequency Analysis (Class)");
                Console.WriteLine("7. Display 2D Array");
                Console.WriteLine("0. Exit");
                Console.Write("Select: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _view.ShowAllPassengers(_model.passengers1D);
                        break;
                    case "2":
                        Console.Write("Enter name: ");
                        string name = Console.ReadLine();
                        var p1 = _model.LinearSearch(name);
                        _view.ShowPassenger(p1);
                        break;
                    case "3":
                        Console.Write("Enter name: ");
                        string bname = Console.ReadLine();
                        var p2 = _model.BinarySearchByName(bname);
                        _view.ShowPassenger(p2);
                        break;
                    case "4":
                        Console.Write("Sort by (age/fare/survived): ");
                        string criteria = Console.ReadLine();
                        _model.SortBy(criteria);
                        _view.ShowAllPassengers(_model.passengers1D);
                        break;
                    case "5":
                        Console.Write("Enter gender (male/female): ");
                        string g = Console.ReadLine();
                        var freqG = _model.FrequencyByGender(g);
                        _view.ShowFrequency($"Gender: {g}", freqG.survived, freqG.notSurvived);
                        break;
                    case "6":
                        Console.Write("Enter class (1/2/3): ");
                        int cls = int.Parse(Console.ReadLine());
                        var freqC = _model.FrequencyByClass(cls);
                        _view.ShowFrequency($"Class: {cls}", freqC.survived, freqC.notSurvived);
                        break;
                    case "7": 
                        var arr2D = _model.Get2DArray();   
                        _view.Display2DArray(arr2D);       
                        break;
                    case "0":
                        exit = true;
                        break;
                }
            }
        }
    }
}
