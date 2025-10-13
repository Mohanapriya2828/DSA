using System.Collections.Generic;

namespace SearchingAlgorithms.Models
{
    public class BinarySearchModel
    {
        public Passenger BinarySearchByFare(List<Passenger> passengers, double fare)
        {
            int left = 0;
            int right = passengers.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (passengers[mid].Fare == fare) return passengers[mid];
                if (passengers[mid].Fare < fare) left = mid + 1;
                else right = mid - 1;
            }
            return null;
        }
    }
}
