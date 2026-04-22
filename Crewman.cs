using System;
namespace C3
{
class Crewman : Human
    {
        private static Random rnd = new Random();
        public Crewman()
        {
            weight = 60 + (rnd.NextDouble() * 40);
        }
    }
}