using System;

namespace C3
{
    abstract public class Human : ITransportable
    {
        protected double volume;
        protected double weight;
        
        public double Volume
        {
            get {return volume;}
            set {
                volume = value;
                weight = value * 5;
            }    
        }
        public double Weight
        {
            get {return weight;}
            set {weight = value;
            volume = value / 5;
            }
        }
    }
    
}