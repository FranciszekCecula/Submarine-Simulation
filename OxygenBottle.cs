using System;
using System.Reflection;

namespace C3
{
    public class OxygenBottle : IVisitPort
{
    protected double volume;
    protected double weight;
    public double MaxCapacity{get;private set;}

    public OxygenBottle(double maxCapacity)
    {
        this.MaxCapacity = maxCapacity;
        Volume = MaxCapacity;
    }

    public double Volume
    {
        get {return volume;}
        set
        {
            volume  = value;
            weight = value * 0.08;
        }
    }
    public double Weight
    {
        get{return weight;}
        set
        {
            weight = value;
            volume  = value /0.08;
        }
    }
    public double VisitPort()
        {
            double missingOxygen = MaxCapacity - Volume;
            double cost = missingOxygen * 18;
            Volume = MaxCapacity;
            return cost;
        }
}
}