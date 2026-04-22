using System;

namespace C3
{
    public class Waste : IVisitPort
    {
        protected double volume;
        protected double weight;

        public Waste()
        {
            Volume = 0;
        }
    
        public double Volume
        {
            get {return volume;}
            set
            {
                volume = value;
                weight = volume *0.8;
            }
        }
        public double Weight
        {
            get{return weight;}
            set
            {
                weight = value;
                volume = weight /0.8;
            }
        }

        public double VisitPort()
        {
            double cost = volume * 8;
            volume = 0;
            return cost;
        }
    }
}