using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace TitanicArrayApp.Model
{
    public class TitanicData
    {
        public Passenger[] passengers1D;
        public string[,] passengers2D;
        public string[][] passengersJagged;

        private string _filePath = "titanic.csv";

        public TitanicData()
        {
            LoadDataFromCsv();
            BuildArrayStructures();
        }

        private void LoadDataFromCsv()
        {
            List<Passenger> list = new List<Passenger>();

            if (!File.Exists(_filePath))
            {
                Console.WriteLine($"CSV file not found at {_filePath}");
                return;
            }

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines.Skip(1))
            {
                var parts = SplitCsvLine(line);

                try
                {
                    var passenger = new Passenger
                    {
                        PassengerId = int.Parse(parts[0]),
                        Survived = int.Parse(parts[1]),
                        PClass = int.Parse(parts[2]),
                        Name = parts[3],
                        Gender = parts[4],
                        Age = string.IsNullOrWhiteSpace(parts[5]) ? 0 : double.Parse(parts[5]),
                        Fare = string.IsNullOrWhiteSpace(parts[6]) ? 0 : double.Parse(parts[6])
                    };
                    list.Add(passenger);
                }
                catch { }
            }

            passengers1D = list.ToArray();
        }

        private void BuildArrayStructures()
        {
            passengers2D = new string[passengers1D.Length, 3];
            for (int i = 0; i < passengers1D.Length; i++)
            {
                passengers2D[i, 0] = passengers1D[i].PassengerId.ToString();
                passengers2D[i, 1] = passengers1D[i].Name;
                passengers2D[i, 2] = passengers1D[i].Age.ToString();
            }

            passengersJagged = new string[passengers1D.Length][];
            for (int i = 0; i < passengers1D.Length; i++)
            {
                passengersJagged[i] = new string[]
                {
                    passengers1D[i].PassengerId.ToString(),
                    passengers1D[i].Name,
                    passengers1D[i].PClass.ToString(),
                    passengers1D[i].Gender,
                    passengers1D[i].Age.ToString(),
                    passengers1D[i].Fare.ToString(),
                    passengers1D[i].Survived.ToString()
                };
            }
        }

        private string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '\"') inQuotes = !inQuotes;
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

        public Passenger LinearSearch(string name)
        {
            for (int i = 0; i < passengers1D.Length; i++)
            {
                if (passengers1D[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return passengers1D[i];
            }
            return null;
        }

        public Passenger BinarySearchByName(string name)
        {
            var sorted = passengers1D.OrderBy(p => p.Name).ToArray();
            int low = 0, high = sorted.Length - 1;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                int cmp = string.Compare(sorted[mid].Name, name, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return sorted[mid];
                if (cmp < 0) low = mid + 1;
                else high = mid - 1;
            }
            return null;
        }

        public string[,] Get2DArray()
        {
            return passengers2D;
        }

        public void SortBy(string criteria)
        {
            int n = passengers1D.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    bool swap = false;
                    switch (criteria.ToLower())
                    {
                        case "age":
                            if (passengers1D[j].Age > passengers1D[j + 1].Age) swap = true;
                            break;
                        case "fare":
                            if (passengers1D[j].Fare > passengers1D[j + 1].Fare) swap = true;
                            break;
                        case "survived":
                            if (passengers1D[j].Survived < passengers1D[j + 1].Survived) swap = true;
                            break;
                    }
                    if (swap)
                    {
                        var temp = passengers1D[j];
                        passengers1D[j] = passengers1D[j + 1];
                        passengers1D[j + 1] = temp;
                    }
                }
            }
        }

        public (int survived, int notSurvived) FrequencyByGender(string gender)
        {
            var filtered = passengers1D.Where(p => p.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase));
            int survived = filtered.Count(p => p.Survived == 1);
            int notSurvived = filtered.Count(p => p.Survived == 0);
            return (survived, notSurvived);
        }

        public (int survived, int notSurvived) FrequencyByClass(int pclass)
        {
            var filtered = passengers1D.Where(p => p.PClass == pclass);
            int survived = filtered.Count(p => p.Survived == 1);
            int notSurvived = filtered.Count(p => p.Survived == 0);
            return (survived, notSurvived);
        }
    }
}
