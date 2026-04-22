using System;

namespace C3
{
    public class FoodContainer : IVisitPort
    {
        protected double volume;
        protected double weight;
        public double MaxCapacity{get;private set;}

        public FoodContainer(double maxCapacity)
        {
            this.MaxCapacity = maxCapacity;
            Weight = MaxCapacity;
        }

        public double Volume
        {
            get {return volume;}
            set
            {
                volume = value;
                weight = value * 0.8;
            }
        }
        public double Weight
        {
            get {return weight;}
            set
            {
                weight = value;
                volume = value/0.8;
            }
        }
        public double VisitPort()
        {
            double missingFood = MaxCapacity - Volume;
            double cost = missingFood * 28;
            Volume = MaxCapacity;
            return cost;
        }

    }
}