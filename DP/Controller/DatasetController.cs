using ElectionDPProject.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace ElectionDPProject.Controller
{
    public class DatasetController
    {
        public List<Candidate> LoadCandidates(string filePath)
        {
            var candidates = new List<Candidate>();
            using (var reader = new StreamReader(filePath))
            {
                string header = reader.ReadLine(); 
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    int ward = int.TryParse(values[1], out int w) ? w : 1;
                    int votes = int.TryParse(values[5], out int v) ? v : 0;

                    candidates.Add(new Candidate
                    {
                        Division = values[0],
                        Ward = ward,
                        CandidateNo = int.Parse(values[2]),
                        CandidateName = values[3],
                        PartyName = values[4],
                        Votes = votes,
                        Cost = (ward % 10) + 1 
                    });
                }
            }
            return candidates;
        }
    }
}
