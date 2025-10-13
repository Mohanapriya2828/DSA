using ElectionDPProject.Model;
using System;
using System.Collections.Generic;

namespace ElectionDPProject.Controller
{
    public class KnapsackController
    {
        private KnapsackModel model;

        public KnapsackController()
        {
            model = new KnapsackModel();
        }

        public void RunKnapsack(List<Candidate> candidates, int capacity)
        {
            int maxVotes = model.SolveKnapsack(candidates, capacity);
            var selected = model.GetSelectedCandidates(candidates, capacity);

            Console.WriteLine($"Maximum Votes achievable: {maxVotes}");
            Console.WriteLine("Selected Candidates:");
            foreach (var c in selected)
                Console.WriteLine($"{c.CandidateName} ({c.PartyName}) - Votes: {c.Votes}, Cost: {c.Cost}");
        }
    }
}
