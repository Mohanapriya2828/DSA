
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace LinkedListApp.Model
{
    public class MovieLinkedList
    {
        private MovieNode head;

        public MovieLinkedList() { }

        public void LoadFromCSV(string filePath)
        {
            if (!File.Exists(filePath)) return;
            using var reader = new StreamReader(filePath);
            reader.ReadLine();
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] f = ParseCsvLine(line);
                if (f.Length < 16) continue;
                Movie movie = new Movie
                {
                    PosterLink = f[0],
                    Title = f[1],
                    Year = int.TryParse(f[2], out int y) ? y : 0,
                    Certificate = f[3],
                    Runtime = f[4],
                    Genre = f[5],
                    Rating = double.TryParse(f[6], NumberStyles.Any, CultureInfo.InvariantCulture, out double r) ? r : 0,
                    Overview = f[7],
                    MetaScore = f[8],
                    Director = f[9],
                    Star1 = f[10],
                    Star2 = f[11],
                    Star3 = f[12],
                    Star4 = f[13],
                    NoOfVotes = f[14],
                    Gross = f[15]
                };
                Insert(movie);
            }
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var sb = new System.Text.StringBuilder();
            foreach (char c in line)
            {
                if (c == '\"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else sb.Append(c);
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }

        public void Insert(Movie movie)
        {
            MovieNode node = new MovieNode(movie);
            if (head == null) head = node;
            else
            {
                MovieNode temp = head;
                while (temp.Next != null) temp = temp.Next;
                temp.Next = node;
            }
        }

        public bool Delete(string title)
        {
            if (head == null) return false;
            if (head.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                head = head.Next;
                return true;
            }
            MovieNode current = head;
            while (current.Next != null && !current.Next.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                current = current.Next;
            if (current.Next == null) return false;
            current.Next = current.Next.Next;
            return true;
        }

        public bool Update(string title, double newRating)
        {
            MovieNode node = head;
            while (node != null)
            {
                if (node.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    node.Data.Rating = newRating;
                    return true;
                }
                node = node.Next;
            }
            return false;
        }

        public List<Movie> GetAll()
        {
            var list = new List<Movie>();
            MovieNode node = head;
            while (node != null)
            {
                list.Add(node.Data);
                node = node.Next;
            }
            return list;
        }

        public void Reverse()
        {
            MovieNode prev = null, current = head;
            while (current != null)
            {
                MovieNode next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }
            head = prev;
        }
    }
}
