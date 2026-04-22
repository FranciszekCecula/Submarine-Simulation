using System;
using System.Collections.Generic;

namespace C3
{    
    public class LifeSupportSystem 
    {
    private List<OxygenBottle> oxygenBottles;
    private FoodContainer food;
    private Waste waste;
    private List<Human> crew;

    private double oxygenConsumptionRate = 0.77;
    private double foodConsumptionRate = 0.55;
    private double wasteProductionRate = 0.24;

    public LifeSupportSystem(List <OxygenBottle> oxygenBottles, FoodContainer food, Waste waste, List <Human> crew)
    {
        this.oxygenBottles = oxygenBottles;
        this.food = food;
        this.waste = waste;
        this.crew = crew;
    }
    public bool CheckSuppliesBeforeTravel(double travelTime)
    {
        int crewSize = crew.Count;

        double Oxygenneeded = crewSize*oxygenConsumptionRate*travelTime;
        double FoodNeeded = crewSize*foodConsumptionRate*travelTime;
        double totalOxygenAvailable = 0;
        
        foreach (OxygenBottle bottle in oxygenBottles)
            {
                totalOxygenAvailable += bottle.Volume;
            }
        return (totalOxygenAvailable>=Oxygenneeded)&&(food.Volume >= FoodNeeded);

    }
    public void Run(double travelTime){
        int crewSize = crew.Count;

        double consumedOxygen = travelTime*crewSize*oxygenConsumptionRate;
        double consumedFood = travelTime*crewSize*foodConsumptionRate;
        double producedWaste = travelTime*crewSize*wasteProductionRate;

        double oxygenLeft = consumedOxygen;
        foreach (OxygenBottle bottle in oxygenBottles)
            {
                if(oxygenLeft<=0)break;
                if (bottle.Volume >= oxygenLeft)
                {
                    bottle.Volume -= oxygenLeft;
                    oxygenLeft = 0;
                }
                else
                {
                    oxygenLeft -= bottle.Volume;
                    bottle.Volume = 0;
                }
            }
        food.Volume -= consumedFood;
        waste.Volume += producedWaste;

    }
    }
}
