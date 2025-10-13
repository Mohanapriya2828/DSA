using System;

namespace RecursiveAlgorithms.Models
{
    public class TowerOfHanoiModel
    {
        public int DiskCount { get; set; }

        public TowerOfHanoiModel(int disks)
        {
            DiskCount = disks;
        }

        public void Solve(int n, char source, char auxiliary, char destination)
        {
            if (n == 1)
            {
                Console.WriteLine($"Move disk 1 from {source} to {destination}");
                return;
            }

            Solve(n - 1, source, destination, auxiliary);
            Console.WriteLine($"Move disk {n} from {source} to {destination}");
            Solve(n - 1, auxiliary, source, destination);
        }
    }
}
