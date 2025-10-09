using System;
using LinkedListApp.View;
using LinkedListApp.Controller;
using LinkedListApp.Model;
using System.Collections.Generic;

namespace LinkedListApp
{
    internal class Program
    {
        static void Main()
        {
            string csvFileName = "Data/movies.csv";
            MovieController controller = new MovieController();
            controller.LoadCSV(csvFileName);

            MovieView view = new MovieView();

            Console.WriteLine("Select Linked List type:\n1. Singly\n2. Doubly\n3. Circular");
            string choice = Console.ReadLine();

            MovieLinkedList singly = null;
            DoublyMovieLinkedList doubly = null;
            CircularMovieLinkedList circular = null;

            if (choice == "1") singly = controller.GetSingly();
            else if (choice == "2") doubly = controller.GetDoubly();
            else if (choice == "3") circular = controller.GetCircular();
            else { Console.WriteLine("Invalid choice!"); return; }

            while (true)
            {
                Console.WriteLine("\nMenu:\n1. Insert Movie\n2. Display Movies\n3. Delete Movie\n4. Update Movie Rating\n5. Reverse List\n6. Exit");
                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Movie movie = view.GetMovieInput();
                        if (singly != null) singly.Insert(movie);
                        else if (doubly != null) doubly.Insert(movie);
                        else if (circular != null) circular.Insert(movie);
                        view.ShowMessage("Movie inserted!");
                        break;

                    case "2":
                        List<Movie> movies = new List<Movie>();
                        if (singly != null) movies = singly.GetAll();
                        else if (doubly != null) movies = doubly.GetAll();
                        else if (circular != null) movies = circular.GetAll();
                        view.DisplayMovies(movies);
                        break;

                    case "3":
                        string delTitle = view.GetMovieTitleInput("Enter movie title to delete: ");
                        bool deleted = false;
                        if (singly != null) deleted = singly.Delete(delTitle);
                        else if (doubly != null) deleted = doubly.Delete(delTitle);
                        else if (circular != null) deleted = circular.Delete(delTitle);
                        view.ShowMessage(deleted ? "Deleted!" : "Not found!");
                        break;

                    case "4":
                        string updTitle = view.GetMovieTitleInput("Enter movie title to update rating: ");
                        double newRating = view.GetRatingInput("Enter new rating: ");
                        bool updated = false;
                        if (singly != null) updated = singly.Update(updTitle, newRating);
                        else if (doubly != null) updated = doubly.Update(updTitle, newRating);
                        else if (circular != null) updated = circular.Update(updTitle, newRating);
                        view.ShowMessage(updated ? "Updated!" : "Not found!");
                        break;

                    case "5":
                        if (singly != null) singly.Reverse();
                        else if (doubly != null) doubly.Reverse();
                        else if (circular != null) circular.Reverse();
                        view.ShowMessage("Reversed!");
                        break;

                    case "6": return;

                    default: Console.WriteLine("Invalid option!"); break;
                }
            }
        }
    }
}
