using System;
using System.Runtime.CompilerServices;

namespace C3
{
    public class Engine
    {
        private FuelTank fueltank;
        private Waste waste;
        private double fuelConsumptionRate = 1.8; //per hour

        public Engine (FuelTank fueltank, Waste waste)
        {
            this.fueltank = fueltank;
            this.waste = waste;
        }

        public double GetVelocity(double submarineWeight)
        {
            if(submarineWeight <= 0)
            {
                return 0;
            }
            else
            {
                return 200000/submarineWeight;
            }
        }
        public bool CheckFuelBeforeTravel(double TravelTime)
        {
            double fuelNeeded = fuelConsumptionRate * TravelTime;
            if(fueltank.Volume >= fuelNeeded)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Travel(double TravelTime)
        {
            double fuelUsed = fuelConsumptionRate * TravelTime;
            fueltank.Volume -= fuelUsed;
            waste.Volume += fuelUsed * 0.4;
        }
    }
}