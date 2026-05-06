using NUnit.Framework;
using NSubstitute;
using NUnit.Framework.Legacy;
using System;
using TrafficControllerSystem;
using TrafficControllerSystem.Interfaces;
using NSubstitute.Core;

namespace TrafficControllerSystem.Tests
{
    [TestFixture]
    public class TrafficControllerTests
    {
        //-------------------
        //L1R1 Tests
        //-------------------
        [Test]
        //constructor to store intersectionID and GetItersectionID returns it
        public void Constructor_AssignIntersectionID()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("mainroad");

            //Act
            string intersection = trafficController.GetIntersectionID();

            //Assert
            Assert.That(intersection, Is.EqualTo("mainroad")); //passes the exact text 
        }

        [Test]
        //GetCurrentVehicleSignalState exists and returns its object variable
        public void GetCurrentVehicleSignalState_returnVar()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            string state = trafficController.GetCurrentVehicleSignalState();

            //Assert
            Assert.That(state, Is.EqualTo("amber")); //updated to teh default value to pass L1R4
        }

        [Test]
        //GetCurrentPedestrianSignalState exists and returns its object variable
        public void GetCurrentPedestrianSignalState_returnVar()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            string state = trafficController.GetCurrentPedestrianSignalState();

            //Assert
            Assert.That(state, Is.EqualTo("wait")); //updated to teh default value to pass L1R4
        }

        //-------------------
        //L1R2 Test
        //-------------------

        [Test]
        public void Constructor_IntersectionID_ConvertToLowercase()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MAINROAD");

            //Act
            string intersection = trafficController.GetIntersectionID();

            //Assert
            Assert.That(intersection, Is.EqualTo("mainroad"));
        }

        //-------------------
        //L1R3 Test
        //-------------------

        [Test]
        public void SetIntersectionID_ConvertToLowercase()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("mainroad");

            //Act
            trafficController.SetIntersectionID("MAINROAD"); //uppercase
            string intersection = trafficController.GetIntersectionID();

            //Assert
            Assert.That(intersection, Is.EqualTo("mainroad"));  //check and confirm uppercase conversion to lowercase
        }

        //-------------------
        //L1R4 Test
        //-------------------

        [Test]
        public void Constructor_DefaultSignalStates()
        {
            //Arrange & Act
            TrafficController trafficController = new TrafficController("MainRoad");

            //Assert
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        //-------------------
        //L1R5 Tests 
        //-------------------

        [Test]
        //A test conducted to prove teh method updates both states correctly
        public void SetStateDirect_ValidStates()
        {
            //Arrange 
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetStateDirect("Green", "Walk");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("green"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("walk"));
        }

        [Test]
        //A test that proves when the vehicle state is invalid, nothing changes
        public void SetStateDirect_InvalidVehicleState()
        {
            //Arrange 
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetStateDirect("blue", "walk");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        //A test that proves when the pedestrian state is invalid, no changes occur
        public void SetStateDirect_InvalidPedestrianState()
        {
            //Arrange 
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetStateDirect("green", "run");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        // --------------------------
        // LEVEL 2 TESTS
        // --------------------------

        /*
        The cycle of the vehicle: 
        amber (default starting point) -> red -> redamber -> green -> amber (in order tests implementation)

        vehicles must follow teh rule above, skipping states is not allowed 
        Pedestrians are only allowed to walk when vehicle is red 
        when teh state of eth vehicle is changed from red to redamber, pedestrians must go back and wait
        Invalid transitions must return false and cause no changes in teh state whatsoever
         * The following tests are test implementations for L2R1
        */

        // --------------------------
        // VALID TRANSITIONS (L2R1)
        // --------------------------

        [Test]
        // vehicles move from amber to red, pedestrians start crossing the road
        public void SetCurrentState_AmberToRed_Walk()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetCurrentState("red", "walk");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("red"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("walk"));
        }

        [Test]
        // vehicles move from amber to red, pedestrians must wait
        public void SetCurrentState_AmberToRed_Wait()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetCurrentState("red", "wait");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("red"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // vehicles prepare to move from red to redamber, pedestrians must stop crossing and return to wait 
        public void SetCurrentState_RedToRedAmber_Wait()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");

            //Act
            bool result = trafficController.SetCurrentState("redamber", "wait");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("redamber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // vehicles move again from redamber to green, pedestrians must return and wait
        public void SetCurrentState_RedAmberToGreen_Wait()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");
            trafficController.SetCurrentState("redamber", "wait");

            //Act
            bool result = trafficController.SetCurrentState("green", "wait");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("green"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // vehicles prepare to stop from green to amber, pedestrians must wait
        public void SetCurrentState_GreenToAmber_Wait()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");
            trafficController.SetCurrentState("redamber", "wait");
            trafficController.SetCurrentState("green", "wait");

            //Act
            bool result = trafficController.SetCurrentState("amber", "wait");

            //Assert
            Assert.That(result, Is.True);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        // --------------------------
        // INVALID VEHICLE TRANSITIONS (L2R1)
        // --------------------------

        [Test]
        // vehicles attempt to skip the cycle (amber -> green) 
        public void SetCurrentState_AmberToGreen_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetCurrentState("green", "wait");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // vehicles skipping redamber state
        public void SetCurrentState_RedToGreen_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "wait");

            //Act
            bool result = trafficController.SetCurrentState("green", "wait");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("red"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        //vehicles skipping amber
        public void SetCurrentState_GreenToRed_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");
            trafficController.SetCurrentState("redamber", "wait");
            trafficController.SetCurrentState("green", "wait");

            //Act
            bool result = trafficController.SetCurrentState("red", "wait");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("green"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // same state transition, vehicles attempt to stay at the same state
        public void SetCurrentState_SameState_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetCurrentState("amber", "wait");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        // --------------------------
        // INVALID PEDESTRIAN STATES (L2R1)
        // --------------------------

        [Test]
        // when vehicles move from red to redamber, pedestrians must stop walking and return waiting
        public void SetCurrentState_RedToRedAmber_Walk_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");

            //Act
            bool result = trafficController.SetCurrentState("redamber", "walk");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("red"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("walk"));
        }

        [Test]
        // pedestrians cannot walk when the vehicle's state is green(moving)
        public void SetCurrentState_RedAmberToGreen_Walk_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");
            trafficController.SetCurrentState("redamber", "wait");

            //Act
            bool result = trafficController.SetCurrentState("green", "walk");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("redamber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        // pedestrians cannot walk when the vehicle's state is amber (moving)
        public void SetCurrentState_GreenToAmber_Walk_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");
            trafficController.SetCurrentState("red", "walk");
            trafficController.SetCurrentState("redamber", "wait");
            trafficController.SetCurrentState("green", "wait");

            //Act
            bool result = trafficController.SetCurrentState("amber", "walk");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("green"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        [Test]
        //testing a completely invalid pedestrian state that must be rejected
        public void SetCurrentState_InvalidPedestrianState_Invalid()
        {
            //Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            //Act
            bool result = trafficController.SetCurrentState("red", "banana");

            //Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        // --------------------------
        // L2R2 TESTS 
        // --------------------------

        [Test]
        //A 3 parameter constructor sets all values correctly 
        public void Constructor_ThreeParameters_SetsAllValues()
        {
            //Arrange + Act
            TrafficController trafficController = new TrafficController("MainRoad", "GREEN", "WaLk");

            //Assert
            Assert.That(trafficController.GetIntersectionID(), Is.EqualTo("mainroad"));
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("green"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("walk"));
        }

        [Test]
        //Invalid vehicle state throws ArgumentException 
        public void Constructor_ThreeParameters_InvalidVehicleState_ExceptionThrow()
        {
            //Arrange + Act
            //oosv is an invalid starting state therefore an exception must be thrown
            var thrownException = Assert.Throws<ArgumentException>(() => new TrafficController("MainRoad", "oosv", "wait"))!; //https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-forgiving

            //Assert
            Assert.That(thrownException.Message, Is.EqualTo(
                "Argument Exception: TrafficController can only be initialised to the following states: " +
                "'green', 'amber', 'red', ‘redamber’ for the vehicle signals and ‘wait’ or ‘walk’ for the pedestrian signal"));
        }

        [Test]
        //Invalid pedestrian state
        public void Constructor_ThreeParameters_InvalidPedestrianState_ExceptionThrow()
        {
            //Arrange + Act
            //oosp is an invalid starting state therefore an exception must be thrown
            ArgumentException thrownException = Assert.Throws<ArgumentException>(() =>
            new TrafficController("MainRoad", "red", "oosp"))!; //https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-forgiving

            Assert.That(thrownException.Message, Is.EqualTo(
                "Argument Exception: TrafficController can only be initialised to the following states: " +
                "'green', 'amber', 'red', ‘redamber’ for the vehicle signals and ‘wait’ or ‘walk’ for the pedestrian signal"));
        }

        //-------------------
        //L2R3 Test
        //-------------------

        [Test]
        // 6 parameter constructor stores all dependencies while setting default values
        public void Constructor_SixParameters_StoreDependencies()
        {
            //Arrange (NSubstitue creates fake versions for all teh 5 dependencies
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            //Act
            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle, fakePedestrian, fakeTime, fakeWeb, fakeEmail);

            //Assert
            Assert.That(trafficController.GetIntersectionID(), Is.EqualTo("mainroad"));
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
            Assert.That(trafficController.GetCurrentPedestrianSignalState(), Is.EqualTo("wait"));
        }

        //-------------------
        // L2R4 Tests
        //-------------------

        [Test]
        //GetStatusReport() calls on all 3 manager classes and returns combined strings in one
        public void GetStatusReport_ReturnsCombinedStatusString()
        {
            //Arrange
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            //define teh strings to reuse 
            string vehiclestatus = "VehiclesSignal,OK,OK,FAULT,OK,OK,OK,OK,FAULT,OK,";
            string pedestrianStatus = "PedestrianSignal,OK,OK,OK,OK,OK,OK,OK,OK,OK,";
            string timerStatus = "Timer,OK,FAULT,OK,OK,OK,OK,FAULT,OK,OK,";

            //set up fake values 
            fakeVehicle.GetStatus().Returns(vehiclestatus);
            fakePedestrian.GetStatus().Returns(pedestrianStatus);
            fakeTime.GetStatus().Returns(timerStatus);

            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle, fakePedestrian, fakeTime, fakeWeb, fakeEmail);

            //Act
            string report = trafficController.GetStatusReport();

            //Assert
            Assert.That(report, Is.EqualTo(vehiclestatus + pedestrianStatus + timerStatus));
        }

        [Test]
        // GetStatusReport returns strings in correct order: vehicle, pedestrian, timer
        public void GetStatusReport_ReturnStringInCorrectOrder()
        {
            //Arrange
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            fakeVehicle.GetStatus().Returns("VehicleSignal,OK,OK,OK,");
            fakePedestrian.GetStatus().Returns("PedestrianSignal,OK,OK,OK,");
            fakeTime.GetStatus().Returns("Timer,OK,OK,OK,");

            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle, fakePedestrian,
                                                  fakeTime, fakeWeb, fakeEmail);

            //Act
            string report = trafficController.GetStatusReport();

            //Assert — each status appears in the correct position
            Assert.That(report.StartsWith("VehicleSignal"), Is.True);
            Assert.That(report.Contains("PedestrianSignal"), Is.True);
            Assert.That(report.EndsWith("Timer,OK,OK,OK,"), Is.True);
        }

        // --------------------------
        // PARAMETERISED TESTS
        // --------------------------

        /*
         * Below is teh experimented parameterised versions of teh tests above that needs parameterising
         * Using [TestCase] attribute, teh same tests logic will run
         * the main point in parameterised tests is reducing duplicate code with multiple sets of input, which is exactly what 
           tests above follow, therefore, by keeping the above tests, the following tests will show the difference in code quality,
           and cases coverage where its cleaner parameterised. 
         */

        // L1R5, the parameterised version of SetStateDirect_ValidStates
        // teh following test runs teh same logic in one test instead of one test per valid state
        [TestCase("red", "wait")]
        [TestCase("green", "walk")]
        [TestCase("amber", "wait")]
        [TestCase("redamber", "walk")]
        [TestCase("oosv", "oosp")]
        public void SetStateDirect_ValidStates_Parameterised(string vehicle, string pedestrian)
        {
            // Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            // Act
            bool result = trafficController.SetStateDirect(vehicle, pedestrian);

            // Assert
            Assert.That(result, Is.True);
        }

        // L1R5, the parameterised version testing invalid state combinations
        // teh following tests covers multiple invalid inputs in one test method
        [TestCase("blue", "wait")]
        [TestCase("red", "run")]
        [TestCase("purple", "banana")]
        [TestCase("oosv", "run")]
        public void SetStateDirect_InvalidStates_Parameterised(string vehicle, string pedestrian)
        {
            // Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            // Act
            bool result = trafficController.SetStateDirect(vehicle, pedestrian);

            // Assert
            Assert.That(result, Is.False);
        }

        // L2R1, the parameterised version testing invalid vehicle transitions
        // teh following test covers each invalid skip in one test
        [TestCase("green", "wait")]  // amber to green, skips red and redamber
        [TestCase("redamber", "wait")] // amber to redamber, skips red
        [TestCase("amber", "wait")]  // amber to amber, same state invalid
        public void SetCurrentState_InvalidTransitionsFromAmber_Parameterised(string vehicle, string pedestrian)
        {
            // Arrange
            TrafficController trafficController = new TrafficController("MainRoad");

            // Act
            bool result = trafficController.SetCurrentState(vehicle, pedestrian);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(trafficController.GetCurrentVehicleSignalState(), Is.EqualTo("amber"));
        }

        // L2R2, the parameterised version testing invalid states and throws ArgumentException
        // covers both invalid vehicle and pedestrian states in one test 
        [TestCase("oosv", "wait")]  // invalid vehicle state
        [TestCase("red", "oosp")]   // invalid pedestrian state
        [TestCase("banana", "xyz")] // both invalid
        public void Constructor_ThreeParameters_InvalidStates_Parameterised(string vehicle, string pedestrian)
        {
            // Arrange + Act + Assert
            Assert.Throws<ArgumentException>(() =>
                      new TrafficController("MainRoad", vehicle, pedestrian));
        }

        // --------------------------
        // LEVEL 3 TESTS (L3R4 & L3R5 ONLY)
        // --------------------------

        //L3R4 Tests
        [Test]
        //Teh followng test detects a fault in a vehicle and logs teh engineer required
        public void GetStatusReport_vehicleFault_LogEngineerRequired()
        {
            //Arrange
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            fakeVehicle.GetStatus().Returns("VehicleSignal,OK,FAULT,OK,");
            fakePedestrian.GetStatus().Returns("PedestrianSignal,OK,OK,OK,");
            fakeTime.GetStatus().Returns("Timer,OK,OK,OK,");

            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle,
                                                  fakePedestrian, fakeTime, fakeWeb, fakeEmail);

            //Act
            trafficController.GetStatusReport();

            //Assert
            fakeWeb.Received().LogEngineerRequired("VehicleSignal,"); //ensure LogEngineerRequired called teh right parameter
        }

        //teh following test detects multiple faults in teh vehicle and logs all device types
        [Test]
        public void GetStatusReport_MultipleFaults_LogsAllTypes()
        {
            //Arrange
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            fakeVehicle.GetStatus().Returns("VehicleSignal,OK,FAULT,OK,");
            fakePedestrian.GetStatus().Returns("PedestrianSignal,FAULT,OK,OK,");
            fakeTime.GetStatus().Returns("Timer,OK,OK,OK,");

            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle,
                                                  fakePedestrian, fakeTime, fakeWeb, fakeEmail);

            //Act
            trafficController.GetStatusReport();

            //Assert
            fakeWeb.Received().LogEngineerRequired("VehicleSignal,PedestrianSignal,"); //ensure LogEngineerRequired was called with both faulty device types
        }

        //teh following test is with No faults therefore does not call LogEngineerRequired
        [Test] 
        public void GetStatusReport_NoFaults_NoLogEngineerRequired()
        {
            //Arrange
            IVehicleSignalManager fakeVehicle = Substitute.For<IVehicleSignalManager>();
            IPedestrianSignalManager fakePedestrian = Substitute.For<IPedestrianSignalManager>();
            ITimeManager fakeTime = Substitute.For<ITimeManager>();
            IWebService fakeWeb = Substitute.For<IWebService>();
            IEmailService fakeEmail = Substitute.For<IEmailService>();

            fakeVehicle.GetStatus().Returns("VehicleSignal,OK,OK,OK,"); // no fault
            fakePedestrian.GetStatus().Returns("PedestrianSignal,OK,OK,OK,"); //No fault
            fakeTime.GetStatus().Returns("Timer,OK,OK,OK,"); // No fault 

            TrafficController trafficController = new TrafficController("MainRoad", fakeVehicle,
                                                  fakePedestrian, fakeTime, fakeWeb, fakeEmail);

            //Act
            trafficController.GetStatusReport();

            //Assert
            fakeWeb.DidNotReceive().LogEngineerRequired(Arg.Any<string>());
        }
    }
}


