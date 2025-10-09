using System;
using System.Collections.Generic;
using LinkedListApp.Model;

namespace LinkedListApp.View
{
    public class MovieView
    {
        public void DisplayMovies(List<Movie> movies)
        {
            if (movies.Count == 0) Console.WriteLine("No movies found!");
            foreach (var m in movies)
                Console.WriteLine(m);
        }

        public Movie GetMovieInput()
        {
            Movie m = new Movie();
            Console.Write("Title: "); m.Title = Console.ReadLine();
            Console.Write("Year: "); m.Year = int.Parse(Console.ReadLine());
            Console.Write("Certificate: "); m.Certificate = Console.ReadLine();
            Console.Write("Runtime: "); m.Runtime = Console.ReadLine();
            Console.Write("Genre: "); m.Genre = Console.ReadLine();
            Console.Write("Rating: "); m.Rating = double.Parse(Console.ReadLine());
            Console.Write("Overview: "); m.Overview = Console.ReadLine();
            Console.Write("MetaScore: "); m.MetaScore = Console.ReadLine();
            Console.Write("Director: "); m.Director = Console.ReadLine();
            Console.Write("Star1: "); m.Star1 = Console.ReadLine();
            Console.Write("Star2: "); m.Star2 = Console.ReadLine();
            Console.Write("Star3: "); m.Star3 = Console.ReadLine();
            Console.Write("Star4: "); m.Star4 = Console.ReadLine();
            Console.Write("NoOfVotes: "); m.NoOfVotes = Console.ReadLine();
            Console.Write("Gross: "); m.Gross = Console.ReadLine();
            return m;
        }

        public string GetMovieTitleInput(string msg)
        {
            Console.Write(msg);
            return Console.ReadLine();
        }

        public double GetRatingInput(string msg)
        {
            Console.Write(msg);
            return double.Parse(Console.ReadLine());
        }

        public void ShowMessage(string msg)
        {
            Console.WriteLine(msg);
        }
    }
}
