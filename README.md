Project Overview:

This project is a comprehensive maritime journey simulation for various types of submarines. The software focuses on resource management, crew survival, and engine physics, all implemented using Object-Oriented Programming (OOP) principles in C#. This repository is a fulfillment of a specific technical task. The project's skeleton, including the main Program class, the Submarine simulation flow, and the extensive TestSubmarine suite, was provided as a base. My responsibility was to design and implement all the core logic classes (such as Engine, LifeSupportSystem, Fuel hierarchy, Human hierarchy, and various containers) to ensure the entire system functions according to the provided UML diagram and passes all automated tests.

Key Features & Logic
The simulation follows strict technical requirements to ensure a realistic and bug-free experience:

Life Support System:
Verifies oxygen and food supplies before travel, accounting for both the travel duration and the number of people on board. Dynamically consumes resources during the trip based on crew size and time.

Scientific Research:
Scientists on board are programmed to perform research tasks and use their equipment every 24 hours of travel time.

Advanced Fuel Physics:
The Fuel class utilizes a density field to automatically calculate the relationship between Weight and Volume. Includes an abstract Type property with a getter, which is uniquely overridden in FuelDiesel and FuelNuclear classes.

Port Logistics (IVisitPort):
Simulates docking where the ship refuels and restocks supplies. Refueling logic calculates costs based on the specific fuel type (Diesel vs. Nuclear) and the amount of missing resources.

Technical Implementation (OOP)

Interfaces: Implementation of ITransportable for mass-bearing objects and IVisitPort for refillable systems.

Polymorphism: Use of virtual/abstract methods to handle different fuel types and crew behaviors.

Automated Testing: The project includes a TestSubmarine suite that uses Reflection to verify class structures, inheritance, and logic before the simulation start


Technologies:

Language: C#

Platform: .NET Core / .NET 5+

Architecture: Object-Oriented (OOP)