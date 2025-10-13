using ElectionDPProject.Controller;
using ElectionDPProject.View;
using System;
using System.Collections.Generic;
using ElectionDPProject.Model;

namespace ElectionDPProject
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Data/ElectionDataset.csv";
            DatasetController datasetController = new DatasetController();
            List<Candidate> candidates = datasetController.LoadCandidates(filePath);
            KnapsackView knapsackView = new KnapsackView();
            knapsackView.DisplayHeader();
            KnapsackController knapsackController = new KnapsackController();
            int budget = 15; 
            knapsackController.RunKnapsack(candidates, budget);

            Console.WriteLine();
            LCSView lcsView = new LCSView();
            lcsView.DisplayHeader();
            LCSController lcsController = new LCSController();
            if (candidates.Count >= 2)
                lcsController.RunLCS(candidates[0].CandidateName, candidates[1].CandidateName);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
