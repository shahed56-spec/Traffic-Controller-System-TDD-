using System;

namespace TrafficControllerSystem.Interfaces
{
    public interface ITimeManager
    {
        string GetStatus();
        bool Delay(int time);
    }
}


