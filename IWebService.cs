using System;

namespace TrafficControllerSystem.Interfaces
{
    public interface IWebService
    {
        bool LogEngineerRequired(string type);
        bool FaultDetected(bool on);
    }
}
