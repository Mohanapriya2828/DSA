using System;
using System.Collections.Generic;
using System.IO;
using LinkedListApp.Model;

namespace LinkedListApp.Controller
{
    public class MovieController
    {
        private MovieLinkedList singly = new MovieLinkedList();
        private DoublyMovieLinkedList doubly = new DoublyMovieLinkedList();
        private CircularMovieLinkedList circular = new CircularMovieLinkedList();

        public void LoadCSV(string fileName)
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("CSV file not found!");
                return;
            }
            singly.LoadFromCSV(fileName);
            foreach (var m in singly.GetAll())
            {
                doubly.Insert(m);
                circular.Insert(m);
            }
        }

        public MovieLinkedList GetSingly() => singly;
        public DoublyMovieLinkedList GetDoubly() => doubly;
        public CircularMovieLinkedList GetCircular() => circular;
    }
}
