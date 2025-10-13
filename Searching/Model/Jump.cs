using System;
using System.Collections.Generic;

namespace SearchingAlgorithms.Models
{
    public class JumpSearchModel
    {
        public Passenger JumpSearchById(List<Passenger> passengers, int id)
        {
            int n = passengers.Count;
            int step = (int)Math.Sqrt(n);
            int prev = 0;

            while (passengers[Math.Min(step, n) - 1].PassengerId < id)
            {
                prev = step;
                step += (int)Math.Sqrt(n);
                if (prev >= n) return null;
            }

            for (int i = prev; i < Math.Min(step, n); i++)
            {
                if (passengers[i].PassengerId == id)
                    return passengers[i];
            }

            return null;
        }
    }
}
