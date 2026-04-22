using System;

namespace C3
{
    public class FuelDiesel : Fuel
    {
        public FuelDiesel()
        {
            density = 880;
            weight = 285;
        }
        public override string Type
        {
            get{return "Diesel Fuel";}
        }
    }
}