using System;

namespace TitanicArrayApp.Model
{
    public class Passenger
    {
        public int PassengerId { get; set; }
        public string Name { get; set; }
        public int PClass { get; set; }
        public string Gender { get; set; }
        public double Age { get; set; }
        public double Fare { get; set; }
        public int Survived { get; set; } 
    }
}
