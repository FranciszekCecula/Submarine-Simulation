using System;
namespace C3
{
    class Scientist : Human
    {
        private Equipment equipment;
        private static Random rnd = new Random();
        public Scientist(Equipment equipment)
        {
            this.equipment = equipment;
            weight = 60 + (rnd.NextDouble() * 30);
        }
        public void Work(double time){
            if (equipment != null)
            {
                for (double t = 0; t <= time; t += 24.0)
                {
                    Console.WriteLine($"Important data gathered: {equipment.GatherData()}");
                }
            }
        }
    }
}