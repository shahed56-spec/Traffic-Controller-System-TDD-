using System;
using TrafficControllerSystem.Interfaces;

namespace TrafficControllerSystem
{
    public class TrafficController
    {
        //the required object variables
        private string intersectionID;
        private string currentVehicleSignalState;
        private string currentPedestrianSignalState;

        //L2R3 dependecies (references)
        private IVehicleSignalManager vehicleSignalManager = null!;
        private IPedestrianSignalManager pedestrianSignalManager = null!;  
        private ITimeManager timeManager = null!;
        private IWebService webService = null!;
        private IEmailService emailService = null!; 

        //L1R1: constructor 
        //Update L1R1 & L1R2 constructor (intersectionID stored in lowercase)
        public TrafficController(string id)
        {
            intersectionID = id.ToLower(); //stores intersectionID in lowercase as per L1R2
            currentVehicleSignalState = "amber"; //L1R4 default value
            currentPedestrianSignalState = "wait"; //L1R4 default value
        }

        /*
         Implementation of a constructor with three parameter allowing default values, accepts upper, lower, and mixed case input,
         and stores all values in lowercase. An error message ArgumentException is thrown if either states are invalid. 
         Implementation below is for L2R2
       */

        public TrafficController(string id, string vehicleStartState, string pedestrianStartState)
        {
            //input conversion to lowercase
            string vehicle = vehicleStartState.ToLower();
            string pedestrian = pedestrianStartState.ToLower();

            //valid states for this constructor according to L2R2 (excluding oosv and oosp) 
            string[] validVehicleStates = { "red", "redamber", "green", "amber" };
            string[] validPedestrianStates = { "walk", "wait" };

            bool validVehicle = Array.IndexOf(validVehicleStates, vehicle) >= 0;
            bool validPedestrian = Array.IndexOf(validPedestrianStates, pedestrian) >= 0;

            //throw ArgumentException if either state is invalid (message is from assignment brief) 
            if (!validVehicle || !validPedestrian)
            {
                throw new ArgumentException
                    (
                    "Argument Exception: TrafficController can only be initialised to the following states: " +
                    "'green', 'amber', 'red', ‘redamber’ for the vehicle signals and ‘wait’ or ‘walk’ for the pedestrian signal"
                    );
            }

            //assign values if all are valid
            intersectionID = id.ToLower();
            currentVehicleSignalState = vehicle;
            currentPedestrianSignalState = pedestrian;
        }

        /*
          Implementation of a constructor with 6 parameters and dependecy injection
         */
        public TrafficController(
            string id,
            IVehicleSignalManager iVehicleSignalManager,
            IPedestrianSignalManager iPedestrianSignalManager,
            ITimeManager iTimeManager,
            IWebService iWebService,
            IEmailService iEmailService
            )
        {
            intersectionID = id.ToLower();
            currentVehicleSignalState = "amber";
            currentPedestrianSignalState = "wait";

            //store dependencies
            vehicleSignalManager = iVehicleSignalManager;
            pedestrianSignalManager = iPedestrianSignalManager;
            timeManager = iTimeManager;
            webService = iWebService;
            emailService = iEmailService;
        }

        //L1R1 Getters 
        public string GetIntersectionID()
        {
            return intersectionID;
        }

        public string GetCurrentVehicleSignalState()
        {
            return currentVehicleSignalState; //updated to L1R4 value  
        }

        public string GetCurrentPedestrianSignalState()
        {
            return currentPedestrianSignalState; //updated to L1R4 value 
        }

        //L1R3, sets intersectionID and converts input to lowercase
        public void SetIntersectionID(string id)
        {
            intersectionID = id.ToLower();
        }

        //L1R5, directly set signals for both vehicle and pedestrian 
        public bool SetStateDirect(string vehicleSignalState, string pedestrianSignalState)
        {
            //array for valid vehicle states
            string[] validVehicleStates = { "red", "redamber", "green", "amber", "oosv" };
            //array for valid pedestrian states
            string[] validPedestrianStates = { "wait", "walk", "oosp" };

            //case insensitive, converts input to lowercase 
            string vehicle = vehicleSignalState.ToLower();
            string pedestrian = pedestrianSignalState.ToLower();

            //check teh validity of the provided states
            bool vehicleValid = Array.IndexOf(validVehicleStates, vehicle) >= 0;
            bool pedestrianValid = Array.IndexOf(validPedestrianStates, pedestrian) >= 0;

            //if both states are valid, state updates 
            if (vehicleValid && pedestrianValid)
            {
                currentVehicleSignalState = vehicle;
                currentPedestrianSignalState = pedestrian;
                return true;
            }
            else
            {
                //invalid input, current state does not change
                return false;
            }
        }

        //L2R1: Enforce valid vehicle state transitions according to the traffic cycle
        /*
         The cycle of the vehicle: 
         amber (default starting point)->red->redamber->green->amber(in order tests implementation)
         * Pedestrians are only allowed to walk when vehicle is red
        */
        public bool SetCurrentState(string vehicleState, string pedestrianState)
        {
            string vehicle = vehicleState.ToLower();
            string pedestrian = pedestrianState.ToLower();

            //vehicle state validation
            string[] validVehicleStates = { "red", "amber", "green", "redamber" };
            if (Array.IndexOf(validVehicleStates, vehicle) < 0)
            {
                return false;
            }

            string nextVehicleState = "";

            //defines the allowed vehicle transition
            if (currentVehicleSignalState == "amber")
            {
                nextVehicleState = "red";
            }
            else if (currentVehicleSignalState == "red")
            {
                nextVehicleState = "redamber";
            }
            else if (currentVehicleSignalState == "redamber")
            {
                nextVehicleState = "green";
            }
            else if (currentVehicleSignalState == "green")
            {
                nextVehicleState = "amber";
            }

            //invalid vehicle transition validation
            if (vehicle != nextVehicleState)
            {
                return false;
            }

            //pedestrian cannot walk until the vehicles are red
            if (pedestrian == "walk" && vehicle != "red")
            {
                return false;
            }

            //validation for pedestrian state 
            string[] validPedestrianStates = { "wait", "walk" };
            if (Array.IndexOf(validPedestrianStates, pedestrian) < 0)
            {
                return false;
            }

            //update states
            currentPedestrianSignalState = pedestrian;
            currentVehicleSignalState = vehicle;
            return true;
        }

        /*
         Implementation of calling GetStatus() on all 3 manager classes and return combined status in one. 
         teh three manager classes : vehicleStatus, pedestrianStatus, timerStatus
         The implementation below is for L2R4 + L3R4
         L3R4 -> if any faults are detected LogEngineerRequired is called with the faulty device type
        */
        public string GetStatusReport()
        {
            string vehicleStatus = vehicleSignalManager.GetStatus();
            string pedestrianStatus = pedestrianSignalManager.GetStatus();
            string timerStatus = timeManager.GetStatus();

            //L3R4 added implementation
            //Implementation of teh faultDevices by checking each status 
            string faultDevices = "";

            if(vehicleStatus.Contains("FAULT"))
            {
                faultDevices += "VehicleSignal,";
            }

            if(pedestrianStatus.Contains("FAULT"))
            {
                faultDevices += "PedestrianSignal,";
            }

            if (timerStatus.Contains("FAULT"))
            {
                faultDevices += "Timer,";
            }

            //if any faults are found, a log engineer is required (validation)
            if (faultDevices != "")
            {
                webService.LogEngineerRequired(faultDevices);
            }

            return vehicleStatus + pedestrianStatus + timerStatus;
        }


    }
}





