using System;
using System.Collections.Generic;

namespace LinkedListApp.Model
{
    public class DoublyMovieLinkedList
    {
        private MovieNode head;

        public DoublyMovieLinkedList() { }

        public void Insert(Movie movie)
        {
            MovieNode node = new MovieNode(movie);
            if (head == null) head = node;
            else
            {
                MovieNode temp = head;
                while (temp.Next != null) temp = temp.Next;
                temp.Next = node;
                node.Prev = temp;
            }
        }

        public bool Delete(string title)
        {
            MovieNode temp = head;
            while (temp != null && !temp.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                temp = temp.Next;
            if (temp == null) return false;
            if (temp.Prev != null) temp.Prev.Next = temp.Next;
            else head = temp.Next;
            if (temp.Next != null) temp.Next.Prev = temp.Prev;
            return true;
        }

        public bool Update(string title, double newRating)
        {
            MovieNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    temp.Data.Rating = newRating;
                    return true;
                }
                temp = temp.Next;
            }
            return false;
        }

        public List<Movie> GetAll()
        {
            var list = new List<Movie>();
            MovieNode temp = head;
            while (temp != null)
            {
                list.Add(temp.Data);
                temp = temp.Next;
            }
            return list;
        }

        public void Reverse()
        {
            MovieNode temp = null, current = head;
            while (current != null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev;
            }
            if (temp != null) head = temp.Prev;
        }
    }
}
