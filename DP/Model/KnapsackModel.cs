using System;
using System.Collections.Generic;

namespace ElectionDPProject.Model
{
	public class KnapsackModel
	{
		public int[,] dp;

		public int SolveKnapsack(List<Candidate> candidates, int capacity)
		{
			int n = candidates.Count;
			dp = new int[n + 1, capacity + 1];

			for (int i = 0; i <= n; i++)
			{
				for (int w = 0; w <= capacity; w++)
				{
					if (i == 0 || w == 0)
						dp[i, w] = 0;
					else if (candidates[i - 1].Cost <= w)
						dp[i, w] = Math.Max(candidates[i - 1].Votes + dp[i - 1, w - candidates[i - 1].Cost],
											dp[i - 1, w]);
					else
						dp[i, w] = dp[i - 1, w];
				}
			}
			return dp[n, capacity];
		}

		public List<Candidate> GetSelectedCandidates(List<Candidate> candidates, int capacity)
		{
			List<Candidate> selected = new List<Candidate>();
			int n = candidates.Count;
			int w = capacity;

			for (int i = n; i > 0 && w > 0; i--)
			{
				if (dp[i, w] != dp[i - 1, w])
				{
					selected.Add(candidates[i - 1]);
					w -= candidates[i - 1].Cost;
				}
			}

			selected.Reverse();
			return selected;
		}
	}
}
