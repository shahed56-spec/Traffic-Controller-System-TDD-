using System;

namespace TrafficControllerSystem.Interfaces
{
    public interface IPedestrianSignalManager
    {
        string GetStatus();
        bool SetWait(bool On);
        bool SetWalk(bool On);
        bool SetAudible(bool On);
    }
}
