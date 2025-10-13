using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SearchingAlgorithms.Models
{
    public class TitanicDataset
    {
        public List<Passenger> Passengers { get; private set; }

        public TitanicDataset(string path)
        {
            Passengers = LoadDataset(path);
        }

        private List<Passenger> LoadDataset(string path)
        {
            var lines = File.ReadAllLines(path).Skip(1).Take(25).ToList();
            var list = new List<Passenger>();
            foreach (var line in lines)
            {
                var cols = ParseCsvLine(line);
                if (cols.Length < 12) continue;

                list.Add(new Passenger
                {
                    PassengerId = int.Parse(cols[0]),
                    Survived = int.Parse(cols[1]),
                    Pclass = int.Parse(cols[2]),
                    Name = cols[3],
                    Sex = cols[4],
                    Age = string.IsNullOrEmpty(cols[5]) ? 0 : double.Parse(cols[5]),
                    SibSp = int.Parse(cols[6]),
                    Parch = int.Parse(cols[7]),
                    Ticket = cols[8],
                    Fare = string.IsNullOrEmpty(cols[9]) ? 0 : double.Parse(cols[9]),
                    Cabin = cols[10],
                    Embarked = cols[11]
                });
            }
            return list;
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";
            foreach (char c in line)
            {
                if (c == '"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else current += c;
            }
            result.Add(current);
            return result.ToArray();
        }
    }
}
