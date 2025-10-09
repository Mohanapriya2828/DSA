using System;
using System.Collections.Generic;

namespace LinkedListApp.Model
{
    public class CircularMovieLinkedList
    {
        private MovieNode head;

        public CircularMovieLinkedList() { }

        public void Insert(Movie movie)
        {
            MovieNode node = new MovieNode(movie);
            if (head == null)
            {
                head = node;
                node.Next = head;
                return;
            }
            MovieNode temp = head;
            while (temp.Next != head) temp = temp.Next;
            temp.Next = node;
            node.Next = head;
        }

        public bool Delete(string title)
        {
            if (head == null) return false;
            MovieNode current = head;
            MovieNode prev = null;

            do
            {
                if (current.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    if (prev != null) prev.Next = current.Next;
                    else
                    {
                        MovieNode last = head;
                        while (last.Next != head) last = last.Next;
                        head = head.Next;
                        last.Next = head;
                    }
                    return true;
                }
                prev = current;
                current = current.Next;
            } while (current != head);
            return false;
        }

        public bool Update(string title, double newRating)
        {
            if (head == null) return false;
            MovieNode current = head;
            do
            {
                if (current.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    current.Data.Rating = newRating;
                    return true;
                }
                current = current.Next;
            } while (current != head);
            return false;
        }

        public List<Movie> GetAll()
        {
            var list = new List<Movie>();
            if (head == null) return list;
            MovieNode current = head;
            do
            {
                list.Add(current.Data);
                current = current.Next;
            } while (current != head);
            return list;
        }

        public void Reverse()
        {
            if (head == null || head.Next == head) return;
            MovieNode prev = null, current = head, next;
            do
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            } while (current != head);
            head.Next = prev;
            head = prev;
        }
    }
}
