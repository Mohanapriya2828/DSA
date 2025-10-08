using TitanicArrayApp.Model;
using TitanicArrayApp.View;
using TitanicArrayApp.Controller;

namespace TitanicArrayApp
{
    class Program
    {
        static void Main(string[] args)
        {
            TitanicData model = new TitanicData();
            ConsoleView view = new ConsoleView();
            TitanicController controller = new TitanicController(model, view);

            controller.Run();
        }
    }
}
