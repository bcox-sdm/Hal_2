using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm;
using Essentium;
using System.Diagnostics;

namespace ConverterTest
{
    class Tester
    {
        static string[] motionStatInterpreter = AAComm.Services.ControllerErrorInterpreter.MotionStatTexts;
        //Constructor
        public Tester()
        {
            
        }
       
        //Methods
        static void Main(string[] args)
        {

            int activeAxes = (int)AxisMask.A | (int)AxisMask.B | (int)AxisMask.C; //| (int)AxisMask.D;
            Controller Master = new Controller(AAControllerType.Ci_Master, 101, activeAxes);
            activeAxes = (int)AxisMask.A | (int)AxisMask.B;
            Controller Slave = new Controller(AAControllerType.Ci_Master, 102, activeAxes);
            System.Diagnostics.Stopwatch sw = new Stopwatch();

            try
            {
                Console.WriteLine("Starting Communication with Master and Slave");
                //Subscribe to MAS01 events
                
                //SubscribeEvents(Master);
                //SubscribeEvents(Slave);

                //Start Server
                StartServer(Master);
                //StartServer(Slave);

                //Start Connection
                Connect(Master);
                Connect(Slave);

                Master.KillAll();
                Slave.KillAll();

                //Master.Reset();
                //Slave.Reset();

                //Master.Disconnect();
                //Slave.Disconnect();

                //System.Threading.Thread.Sleep(2000);

                //Connect(Master);
                //Connect(Slave);

                Console.Write("Checking Faults after turning on:");
                Master.AllCheckFaults();
                Slave.AllCheckFaults();
                Console.WriteLine("All Ok");

                //SendMessage
                //Console.WriteLine("Testing Serial Message to Slave:");
                //Master.SerialSend(300, 123);
                //DisplayMessage(Slave.SendMessage("AGenData[300]"));
                //Master.SerialSend(300, 1);
                //DisplayMessage(Slave.SendMessage("AGenData[300]"));
                // Turn Motors Off
                Master.KillAll();
                //Slave.KillAll();


                
                //Read Positions
                Console.WriteLine("Before Home Master Position: {0},{1},{2},{3}", Master.X.Pos, Master.Y.Pos, Master.Z.Pos, Master.E.Pos);
                Console.WriteLine("Before Home Slave Position: {0},{1}", Slave..Pos, Slave.B.Pos);

                //Test Home 
                Console.WriteLine("TESTING HOMING of all axes");
                Master.AllStartHome(NoWait: true);
                //Slave.HomeAll();
                
                //Read Positions
                Console.WriteLine("After Home Master Position: {0},{1},{2},{3}", Master.A.Pos, Master.B.Pos, Master.C.Pos, Master.D.Pos);
                Console.WriteLine("After Home Slave Position: {0},{1}", Slave.A.Pos, Slave.B.Pos);

                //Motors On
                sw.Start();
                Console.WriteLine("Turning motors on");
                Master.AllMotorOn();
                sw.Stop();
                Console.WriteLine("Elapsed={0}", sw.Elapsed);
                
                sw.Restart();
                Console.Write("Checking Faults after turning on:");
                Master.AllCheckFaults();
                Slave.AllCheckFaults();
                Console.WriteLine("All Ok");
                sw.Stop();
                Console.WriteLine("Elapsed={0}", sw.Elapsed);
                //DisplayMessage(Master.SendMessage("DMotorOn = 1"));

                //Configure ratio for GearModeee
                //Slave.A.Ratio = -1;
                //Slave.B.Ratio = -1;
                //Slave.A.StartGearMode();
                //Slave.B.StartGearMode();

                //Console.WriteLine(response.MsgReceived);

                //Reset Axes
                //ResetAxes(Slave);
                //SetOffset(1000, 2000, Slave);
      
                Console.WriteLine("TESTING JOG VELOCITY:");
                TestJogVelocity(Master);

                Console.WriteLine("TESTING RELATIVE MOTION:");
                TestRelative(Master);
                
                // Change speed
                //Master.A.Speed = 50000;
                //Slave.B.Speed = 50000;

                Console.WriteLine("TESTING ABSOLUTE MOTION");
                TestAbsolute(Master);

                //Console.WriteLine("TESTING CAM MODE Z2->Z1:");
                //TestCAMmode MISSING
                //Turn Slave-A Motor Off
               // Slave.KillAll();
                Master.KillAll();

                // Disconnect Master
                Master.Disconnect();
                Console.WriteLine("{0} Disconnected",Master.Ip_Address);

                //Disconnect from Slave
                Slave.Disconnect();
                Console.WriteLine("{0} Disconnected",Slave.Ip_Address);

                Slave.CloserServer(false);
                Console.WriteLine("Server Closed");
                // Keep the console window open in debug mode.
                
            }
            catch (InvalidOperationException ex)
            {

                Master.Disconnect();
                Slave.Disconnect();
                Slave.CloserServer();

                Console.WriteLine("Invalid Operation " + ex.ToString());
                Console.WriteLine("Press any key to exit.");
                Console.ReadKey();
            }
            catch (Essentium.AAaxisException ex)
            {
                Console.WriteLine("Error Code: " + ex.ErrorCode.ToString());
                Console.WriteLine("Description: " + ex.ToString());
            }
            catch (Exception ex)
            {
                Master.Disconnect();
                Slave.Disconnect();
                Slave.CloserServer();
                Console.WriteLine(ex.ToString());
                Console.WriteLine("Press any key to exit.");
                Console.ReadKey();
            }
            
        }

        //METHODS
        /*private static void CheckFaults(Controller controller)
        {
            ErrorType[] axesFaults = new ErrorType[controller.Axes.Count];
            axesFaults = controller.getAllaxesFaults();
            int i = 1;
            foreach (ErrorType axisFault in axesFaults)
            {
                if(axisFault.code != 0)
                {
                    throw new InvalidOperationException($"Axis {(AxisMask)i} is in error state: {axisFault.description}");
                }
                i = i << 1;
            }
            
        }
        */

        public void SubscribeEvents(Controller controller)
        {
            controller.AAController.OnResetProgress += Controller_OnResetProgress;
            controller.AAController.OnCommsError += Controller_OnCommsError;
            controller.AAController.OnPushMessageReceived += Controller_OnPushMessageReceived;
        }


        private static void TestJogVelocity(Controller controller)
        {
            int velocity = 100000;
            Console.WriteLine("Press 'a' to Jog left press 's' to stop, press 'd' to Jog right \n or press 0 to exit");
            ConsoleKeyInfo Key = Console.ReadKey(true);
            while (Key.KeyChar != '0')
            {
                switch (Key.KeyChar)
                {
                    case 'a':
                        controller.A.StopMotion();
                        controller.A.WaitMotorStop();
                        controller.A.JogVelocity(velocity);
                        Console.WriteLine($"Moving X at {velocity} user-units/sec");
                        break;
                    case 'd':
                        controller.A.StopMotion();
                        controller.A.WaitMotorStop();
                        controller.A.JogVelocity(-velocity);
                        Console.WriteLine($"Moving X at {-velocity} user-units/sec");
                        break;
                    case 's':
                        controller.A.StopMotion();
                        controller.A.WaitMotorStop();
                        break;
                }
                Console.WriteLine("Press 'a' to Jog left press 's' to stop, press 'd' to Jog right \n or press 0 to exit");
                Key = Console.ReadKey(true);
            }
        }

        private static void TestAbsolute(Controller master)
        {
            int position1 = 5000;
            int position2 = 0;

            Console.WriteLine("Select Motor to move to Position = 1000 \n x=1, y=2, z1=3, e=4 \n Press 7 to move all to 0 \n or press 0 to exit");
            ConsoleKeyInfo Key = Console.ReadKey(true);
            while (Key.KeyChar != '0')
            {
                switch (Key.KeyChar)
                {
                    case '1':
                        master.A.MoveAbsolute(position1);
                        Console.WriteLine("Moving X to {0} user-units", position1);
                        master.A.WaitMotorStop();
                        break;
                    case '2':
                        master.B.MoveAbsolute(position1);
                        Console.WriteLine("Moving Y to {0} user-units", position1);
                        master.B.WaitMotorStop();
                        break;
                    case '3':
                        master.C.MoveAbsolute(position1);
                        Console.WriteLine("Moving Z1 to {0} user-units", position1);
                        master.C.WaitMotorStop();
                        break;
                    case '4':
                        master.D.MoveAbsolute(position1);
                        Console.WriteLine("Moving E to {0} user-units", position1);
                        master.D.WaitMotorStop();
                        break;
                    case '7':
                        master.A.MoveAbsolute(position2);
                        master.B.MoveAbsolute(position2);
                        master.C.MoveAbsolute(position2);
                        master.D.MoveAbsolute(position2);
                        Console.WriteLine("Moving all Axes to {0} user-units", position2);
                        master.D.WaitMotorStop();
                        break;
                }
                Console.WriteLine("Select Motor to move to Position = 1000 \n x=1, y=2, z1=3, e=4 \n Press 7 to move all to 0 \n or press 0 to exit");
                Key = Console.ReadKey(true);
            }
        }

        private static void TestRelative(Controller master)
        {
            Console.WriteLine("Type and integer number for relative distance jog");
            int distance = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Press q,a,w,s,e,d,r,f, 'n' for changing distance or press '0' to exit");
            ConsoleKeyInfo Key = Console.ReadKey(true);
            while (Key.KeyChar != '0')
            {

                switch (Key.KeyChar)
                {
                    case 'q':
                        master.A.MoveRelative(distance);
                        Console.WriteLine("Moving X +{0} user-units", distance);
                        master.A.WaitMotorStop();
                        break;

                    case 'a':
                        master.A.MoveRelative(-distance);
                        Console.WriteLine("Moving X -{0} user-units", -distance);
                        master.A.WaitMotorStop();
                        break;
                    case 'w':
                        master.B.MoveRelative(distance);
                        Console.WriteLine("Moving Y +{0} user-units", distance);
                        master.B.WaitMotorStop();
                        break;

                    case 's':
                        master.B.MoveRelative(-distance);
                        Console.WriteLine("Moving Y -{0} user-units", -distance);
                        master.B.WaitMotorStop();
                        break;

                    case 'e':
                        master.C.MoveRelative(distance);
                        Console.WriteLine("Moving Z +{0} user-units", distance);
                        master.C.WaitMotorStop();
                        break;

                    case 'd':
                        master.C.MoveRelative(-distance);
                        Console.WriteLine("Moving Z -{0} user-units", -distance);
                        master.C.WaitMotorStop();
                        break;
                    case 'r':
                        master.D.MoveRelative(distance);
                        Console.WriteLine("Moving E +{0} user-units", distance);
                        master.D.WaitMotorStop();
                        break;

                    case 'f':
                        master.D.MoveRelative(-distance);
                        Console.WriteLine("Moving E -{0} user-units", -distance);
                        master.D.WaitMotorStop();
                        break;

                    case 'n':
                        distance = Convert.ToInt32(Console.ReadLine());
                        break;


                }
                Console.WriteLine("Press w or s to move distance, # to change distance or press 0 to exit");
                Key = Console.ReadKey(true);

            }
        }

        private static void DisplayMessage(AAComm.Services.AACommEventArgs response)
        {
            Console.WriteLine($"Message Sent: {response.MsgSent}\n Message Received: {response.MsgReceived}" );
        }

        

        private static void Connect(Controller controller) 
        {
            AAComm.Shared.ConnectResult connectResult = new AAComm.Shared.ConnectResult();
            try
            {
                //Connect to Controller
                connectResult = controller.Connect();
                Console.WriteLine("Successful Connection to Controller at address 172.1.1.{0}", controller.Ip_Address);
            }
            catch (Essentium.AAConnectionException ex)
            {
                Console.WriteLine("Error at address 172.1.1.{0}", controller.Ip_Address);
                throw new Exception(ex.ToString());

            }
        }

        private static void StartServer(Controller controller)
        {
            //Start or Restart AACommServer
            string response = controller.StartServer("");
            if (string.IsNullOrEmpty(response))
            {
                Console.WriteLine("Server started successfully with message:" + response);
            }
            else
            {
                throw new InvalidOperationException("Server is not located on specified location");
            }

        }

        private static void Controller_OnPushMessageReceived(string obj)
        {
            throw new NotImplementedException();
        }

        private static void Controller_OnCommsError(string obj)
        {
            throw new NotImplementedException();
        }

        private static void Controller_OnResetProgress(bool obj)
        {
            throw new NotImplementedException();
        }

        
        
        

       

        //public List<string> GetTypeAndParams(int segmentType, char axis, char group)
        //{
        //    //type is: 00000001  0000  0001  0010  0011  1111      1111    1111
        //    //            TYPE 1      A        B       C        D       None    None    None

        //    int type = segmentType << 24;

        //    //InvolvedAxesList.Count is "6"
        //    for (int i = 0; i < InvolvedAxesList.Count; ++i)
        //    {
        //        // SelectedAxis is 'A', 'B', ..., OR 0xF ("1111") if Axis isn't participating (unavailable, "none", etc.)
        //        char axisChar = InvolvedAxesList[i].SelectedAxis;

        //        //NoneAxis is a const 0xF; 
        //        //(axisChar - 'A') will make 'A' == 0, 'B' == 1, etc.
        //        int axisInt = axisChar == InvolvedAxis.NoneAxis ? axisChar : (axisChar - 'A');

        //        //set the axis bits at the correct position
        //        int shiftedAxis = axisInt << ((InvolvedAxesList.Count - i - 1) * 4);
        //        type |= shiftedAxis;
        //    }

        //    //initialize the pushParams list, CncView.PushType is "PushType"
        //    var segmentParams = new List<string> { $"{axis}CNC{group}{CncView.PushType},{type}" };

        //    //add the axes-related params, if need. CncView.PushParam is "PushParam"
        //    foreach (var involvedAxis in InvolvedAxesList.Where(d => d.SelectedAxis != InvolvedAxis.NoneAxis))
        //        segmentParams.Add($"{axis}CNC{group}{CncView.PushParam},{involvedAxis.Target}");

        //    return segmentParams;
        //}
    }

    

}
