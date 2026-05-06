using System;

namespace TrafficControllerSystem.Interfaces
{
    public interface IVehicleSignalManager
    {
        string GetStatus();
        bool LogEngineerRequired(bool needsEngineer);
        bool SetAllRed(bool On);
        bool SetAllGreen(bool On);
        
    }
}
