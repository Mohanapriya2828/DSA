using System.Collections.Generic;
using System.Linq;

namespace SearchingAlgorithms.Models
{
    public class LinearSearchModel
    {
        public Passenger LinearSearch(List<Passenger> passengers, string name)
        {
            foreach (var p in passengers)
            {
                if (p.Name.ToLower().Contains(name.ToLower()))
                    return p;
            }
            return null;
        }
    }
}
