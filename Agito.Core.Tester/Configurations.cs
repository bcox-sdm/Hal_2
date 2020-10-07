using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agito.Core.Tester
{
    public static class Configurations
    {

        public static void ConfigureMessenger0(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.AGM800,
                IpAddress = "172.1.1.101"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            messenger.CommAPI.OnCommsError += CommAPI_OnCommsError1;
            //messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
            messenger.MessageErrorEvent += Messenger1_MessageErrorEvent;
        }

        public static void ConfigureMessenger2(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.AGM800,
                IpAddress = "172.1.1.103"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            messenger.CommAPI.OnCommsError += CommAPI_OnCommsError2;
            //messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
            messenger.MessageErrorEvent += Messenger2_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
        }

        public static void Messenger1_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_1: {error}");

        }


        public static void Messenger2_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_2: {error}");

        }



        private static void CommAPI_OnCommsError1(string obj)
        {
            Logger.WriteLine("CommAPI Error");
            Logger.WriteLine(obj);
        }


        private static void CommAPI_OnCommsError2(string obj)
        {
            Logger.WriteLine("CommAPI Error");
            Logger.WriteLine(obj);
        }


        public static void ConfigureAxesXY(out Axis x, out Axis y, Messenger messenger)
        {
            x = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "X",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000,
                HomePosition = 0,
                MinPositionLimit = 0,
                MaxPositionLimit = 400,
                JumpVelocity = 15
            }
           , messenger);
            y = new Axis(new AxisConfiguration
            {
                Port = "B",
                CNCName = "Y",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000,
                HomePosition = 0,
                MinPositionLimit = 0,
                MaxPositionLimit = 500,
                JumpVelocity = 15
            }
            , messenger);
        }

        public static void ConfigureAxesXYZ(out Axis x, out Axis y, out Axis z, Messenger messenger)
        {
            ConfigureAxesXY(out x, out y, messenger);
            z = new Axis(new AxisConfiguration
            {
                Port = "C",
                CNCName = "Z",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000,
                HomePosition = 600,
                MinPositionLimit = 0,
                MaxPositionLimit = 600,
                JumpVelocity = 0
            }
            , messenger);
        }

        public static void ConfigureSyncAxes(out Axis z2, out Axis z3, Messenger messenger2)
        {
            z2 = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "Z2",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000,
                HomePosition = 600,
                MinPositionLimit = -2000,
                MaxPositionLimit = 2000,
                JumpVelocity = 0
            }
            , messenger2);

            z3 = new Axis(new AxisConfiguration
            {
                Port = "B",
                CNCName = "Z3",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000,
                HomePosition = 600,
                MinPositionLimit = -2000,
                MaxPositionLimit = 2000,
                JumpVelocity = 0
            }
            , messenger2);
        }


        public static void ConfigureExtruder0(out Axis e, Messenger messenger)
        {
            e = new Axis(new AxisConfiguration
            {
                Port = "D",
                CNCName = "E",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 85678,
                UserUnitsDenominator = 10000000,
                HomePosition = 0,
                MinPositionLimit = Math.Ceiling(Int32.MinValue* 85.678/ 10000),
                MaxPositionLimit = Math.Floor(Int32.MaxValue* 85.678/ 10000),
                JumpVelocity = 40
            }
           , messenger);
        }


        public static void ConfigureHozzle0(out Axis h, Messenger messenger2)
        {
            h = new Axis(new AxisConfiguration
            {
                Port = "C",
                CNCName = "H1",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000,
                HomePosition = 0,
                MinPositionLimit = 0,
                MaxPositionLimit = 600,
                JumpVelocity = 0
            }
            , messenger2);
        }
    }
}
