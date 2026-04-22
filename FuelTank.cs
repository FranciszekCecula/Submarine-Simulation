using System;

namespace C3
{
    public class FuelTank : IVisitPort
    {
        private Fuel fuel;
        public double MaxCapacity {get; private set;}

        public FuelTank(double MaxCapacity, Fuel fuel)
        {
            this.fuel = fuel;
            this.MaxCapacity = MaxCapacity;
        }

        public double Volume
        {
            get {return fuel.Volume;}
            set {fuel.Volume = value;}
        }
        public double Weight
        {
            get {return fuel.Weight;}
            set {fuel.Weight = value;}
        }
        public double GetMaxCapacity()
        {
            return MaxCapacity;
        }
        public string GetFuelType()
        {
            return fuel.Type;
        }
        public double VisitPort()
        {
            double missingfuel = MaxCapacity - Volume;
            double cost = 0;
            if(GetFuelType()=="Diesel Fuel")
            {
                cost = missingfuel * 58.8;
            }
            else if(GetFuelType()=="Nuclear Fuel")
            {
                cost = missingfuel * 888;
            }
            Volume = MaxCapacity;
            return cost;
        }
    }
}