using System;

namespace C3
{
    public abstract class Fuel : ITransportable
    {
        protected double volume;
        protected double weight;
        protected double density;

        public abstract  string Type {get;}
        public double Volume
        {
            get {return volume;}
            set
            {
                volume = value;
                weight = value*density;
            }
        }
        public double Weight
        {
            get{return weight;}
            set
            {
                weight=value;
                if(density != 0)
                {
                    volume = value/density;
                }
            }
        }
    }
}