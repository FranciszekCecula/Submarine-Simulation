using System;

namespace C3
{
    public class FuelNuclear : Fuel
    {
        public FuelNuclear()
        {
            density = 1.8;
            Weight = 500;
        }
        public override string Type
        {
            get{return "Nuclear Fuel";}
        }    
    }
}