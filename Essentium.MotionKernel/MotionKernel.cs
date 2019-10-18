using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using Essentium.Control;
using System.Windows.Input;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AAComm;
using Essentium.Converter;

namespace Essentium.MotionKernel
{
    class MotionKernel
    {
        [STAThread]
        #region MAIN
        static void Main(string[] args)
        {
            HSE_Master Master = new HSE_Master(AAControllerType.Ci_Master, 101);
            HSE_Slave Slave = new HSE_Slave(AAControllerType.Ci_Master, 102);
            MainProcess p = new MainProcess();
            FileProcessor essentiumConverter = new FileProcessor();
            string fileSelected = "";
            //AAComm.Shared.AllStatData MasterAllStatData = new AAComm.Shared.AllStatData();
            //AAComm.Shared.AllStatData SlaveAllStatData =  new AAComm.Shared.AllStatData();

            bool Enable = true;
            while(Enable)
            {
                // TODO AxesSetup() CONNECT AND CONFIGURE AXIS INPUT:AXESON, AXESOFF; OUTPUT: AXES_TURNED_OFF, SETTING_UP_AXIS, AXIS_NOT_VALID
                // TODO Errors()  SENSORS AND CODE ERRORS
                // TODO StatusAxes() CHECK AXES ERRORS AND GENERAL STATUS
                switch (p.CurrentState)
                {
                    case MainStates.OFF:
                        //ST_OFF(p);
                        break;
                    case MainStates.STARTING:
                        ST_STARTING(p, Master, Slave);
                        break;
                    case MainStates.STARTED:
                        ST_STARTED(p, Master, Slave);
                        break;
                    case MainStates.HOMING:
                        ST_HOMING(p, Master, Slave);
                        break;
                    case MainStates.READY:
                        ST_READY(p, Master, Slave, ref fileSelected);
                        break;
                    case MainStates.BED_LEVEL:
                        ST_BEDLEVEL (p, Master, Slave);
                        break;
                    case MainStates.RUNNING:
                        ST_RUNNING(Master, Slave, p, ref fileSelected, essentiumConverter);
                        break;
                    case MainStates.STOPPING:
                        Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString()); // Return To Ready
                        break;
                    case MainStates.ABORTING:
                        try
                        {
                            Master.KillAll();
                            Slave.KillAll();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error in ABORT state: \n:" + ex.ToString()); // Go to Recovery
                        }
                        Console.WriteLine((p.MoveNext(MainCommands.Recover)).ToString()); // Go to Recovery
                        break;
                    case MainStates.RECOVERY:
                        Console.WriteLine((p.MoveNext(MainCommands.End)).ToString()); // Go to Turning_off
                        break;
                    case MainStates.TURNING_OFF:

                        Master.Disconnect();
                        Slave.Disconnect();
                        Master.CloserServer();
                        Enable = false;
                        Console.WriteLine("Press Key to End");
                        Console.ReadKey(true);
                        break;
                }

            }
        }
        #endregion MAIN

        #region SYSTEM_CHECKS
        static void Errors()
        {
            ///INPUTS: ResetErrors, AxesErrors, AbortHomes, SoftEStop, HardEStop, SafetyDoor
            ///OUTPUTS ABORT, CodeError(Description, code, location), LatchedErrors, LimitVel 

        }
        
        static void StatusAxes(HSE_Master master, HSE_Slave slave)
        {
            ///INPUTS: CONNECTED, AXIS_VALID
            ///OUTPUTS: AXES_PLCOPENSTATE, AXES_ERRORS, FAULT_INDICATORS, DATA_ACQUISITION
            /// Possible implementatio with AllStatAxis, MotionStat, 
            /// 

            if(master.IsConnected)
            {
                //    CheckAllStatAxis and extract useful data
                //    CheckMotionStat and ConvertToPLCOpen or other 
                //    CheckStatBitReg
                //    CheckErrorLog
            }
       
                

        }

        static void TemperatureControl(HSE_Master master)
        {
            Console.WriteLine($"Hozzle 1 Temperature = {master.ReadTemperature(HeaterId.Hozzle1)}");
            Console.WriteLine("Set Temperature? (Y)");
            ConsoleKey key = Console.ReadKey(true).Key;
            if (key != ConsoleKey.Y)
                return;
            
            Console.WriteLine("Set temperature for Hozzle1 in Celsius (Max: 500C):");
            if (!float.TryParse(Console.ReadLine(), out float fTemp))
                Console.WriteLine("Not a valid float");
            else
            {
                if (fTemp > 500 || fTemp < 0)
                {
                    Console.WriteLine("Tempeature out of limits");
                    return;
                }
                Console.WriteLine($"Hozzle 1 set to temperature: {fTemp} C");
                master.SetTemp(fTemp*1000, HeaterId.Hozzle1);
            }
        }
        #endregion SYSTEM_CHECKS

        #region STATES

        #region ST_OFF
        static void ST_OFF(MainProcess p)
        {
            try
            {
                // if(Start_HSE)
                {
                    // Go to next state
                }
                Console.WriteLine("Connect to HSE? (Y)");
                ConsoleKeyInfo  key =Console.ReadKey(true);
                if (key.KeyChar == 'Y' || key.KeyChar == 'y')
                    Console.WriteLine((p.MoveNext(MainCommands.Start)).ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
        }
        #endregion ST_OFF

        #region ST_STARTING
        private static void ST_STARTING(MainProcess p, HSE_Master master, HSE_Slave slave)
        {
            // TODO MISSING ABORT IN STARTING
            try
            {
                Console.WriteLine("Starting Communication with Master and Slave");

                //Start Server
                
                    //Start or Restart AACommServer
                string response = master.StartServer("");
                if (string.IsNullOrEmpty(response))
                {
                    Console.WriteLine("Server started successfully with message:" + response);
                }
                else
                {
                    throw new InvalidOperationException("Server is not located on specified location");
                }

                //Start Connection
                //AAComm.Shared.ConnectResult connectResult = new AAComm.Shared.ConnectResult();

                //Connect to Master ontroller
                master.Connect();
                Console.WriteLine("Successful Connection to Controller at address 172.1.1.{0}", master.Ip_Address);

                //Connect to Slave Controller
                slave.Connect();
                Console.WriteLine("Successful Connection to Controller at address 172.1.1.{0}", slave.Ip_Address);

                //Initialize Controllers
                master.KillAll();
                slave.KillAll();

                master.AllMotorOn();
                slave.AllMotorOn();

                master.KillAll();
                slave.KillAll();

                //Configure axes units
                // master.X.UserUnits = 1; // 1 um/count
                // master.Y.UserUnits = 1; // 1 um/count
                //master.Z.UserUnits = 5000 / master.Z.EncoderResolution; //(5000um/turn) / (counts/turn) = 5000um/4000counts = 1.25 um/count
                //master.E.UserUnits = 85678 / 10000; //85678um/10000counts = 8.5678 um/count

                //lave.Z2.UserUnits = 5000 / slave.Z2.EncoderResolution; //(5000um/turn) / (counts/turn) = 5000um/4000counts = 1.25 um/count
                //slave.Z3.UserUnits = 5000 / slave.Z3.EncoderResolution; //(5000um/turn) / (counts/turn) = 5000um/4000counts = 1.25 um/count

               // Console.Write("Checking Faults after turning on:");
               master.AllCheckFaults();
               slave.AllCheckFaults();
                Console.WriteLine("All Ok\n");

                slave.ResetAxes();
                master.ResetAxes();

                

                Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString()); // Go to Started
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.End)).ToString()); //Go To Turning_Off
                Console.WriteLine("Press Any Key to Exit");
                Console.ReadKey(true);
            }
        }
        #endregion ST_STARTING

        #region ST_STARTED
        private static void ST_STARTED(MainProcess p, HSE_Master master, HSE_Slave slave)
        {
            
            // TODO MISSING ABORT IN ST_STARTED
            try
            {
                ConsoleKey key = new ConsoleKey() ;
                //Console.WriteLine("STARTED STATE, current state: Standby");
                
                switch(p.StartedSM.CurrentState)
                {
                    case StartedStates.INIT:
                        master.AllMotorOn();
                        slave.AllMotorOn();
                        slave.SyncAxes = true;
                        Console.WriteLine("STARTED-> " + (p.StartedSM.MoveNext(StartedCommands.Ready)).ToString());
                        PrintStartedMenu();
                        break;
                    case StartedStates.STANDBY:
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (p.StartedSM.standbyKeys.ContainsKey(key))
                            {
                                Console.WriteLine("STARTED-> " + (p.StartedSM.MoveNext(p.StartedSM.standbyKeys[key])).ToString());
                                if(p.StartedSM.CurrentState == StartedStates.JOG_VEL)
                                    StartJogVel(p, master, key);
                            }
                            if(key == ConsoleKey.T)
                                TemperatureControl(master);
                            if (key == ConsoleKey.I)
                            {
                                DisplayControllerInformation(master);
                                DisplayControllerInformation(slave);
                            }
                            if (key == ConsoleKey.S)
                                SelectSpeed(master);
                            if (!(p.StartedSM.CurrentState == StartedStates.JOG_VEL))
                                PrintStartedMenu();
                        }
                        break;
                    case StartedStates.JOG_VEL:
                        System.Threading.Thread.Sleep(33);
                        if (!Console.KeyAvailable)
                            Console.WriteLine("STARTED-> " + (p.StartedSM.MoveNext(StartedCommands.Halt)).ToString());
                        else
                            key = Console.ReadKey(true).Key;
                        break;
                    case StartedStates.HALT:
                        master.StopAll();
                        Console.WriteLine("STARTED-> " + (p.StartedSM.MoveNext(StartedCommands.Ready)).ToString());
                        PrintStartedMenu();
                        break;
                    case StartedStates.HOMING:
                        Console.WriteLine((p.MoveNext(MainCommands.Home)).ToString()); // Go to Homing
                        break;
                    case StartedStates.TURNING_OFF:
                        Console.WriteLine((p.MoveNext(MainCommands.End)).ToString()); // Go to Turning_off
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.End)).ToString()); //Go To Turning_Off

            }
        }
        
        #endregion ST_STARTED

        #region ST_HOMING
        private static void ST_HOMING(MainProcess p, HSE_Master master, HSE_Slave slave)
        {
            // TODO MISSING ABORT in HOMMING
            try
            {
                Console.WriteLine("Current state: HOMING");
                master.KillAll();

                master.X.StartHome(true);
                master.Y.StartHome(true);
                slave.HomeAxes();  // For slave is better to use commands accepted by the user program
                master.Z.StartHome(true);

                int[] masterHomeDone = master.AllCheckHome();
                int[] slaveHomeDone = slave.AllCheckHome();
                int[] masterHomingStat;
                int[] slaveHomingStat;

                while (!masterHomeDone.All(x => x == default(int)) || !slaveHomeDone.All(x => x == default(int)))
                {
                    
                    

                    Console.WriteLine("Homing...");
                    if (!(masterHomeDone.All(x => x == default(int))))
                        foreach (Axis axis in master.Axes)
                            if (axis.CheckHome() != 0)
                                Console.WriteLine($"Waiting for Master {axis.id}, Status {axis.HomingStat}");
                    if (!(slaveHomeDone.All(x => x == default(int))))
                        foreach (Axis axis in slave.Axes)
                            if (axis.CheckHome() != 0)
                                Console.WriteLine($"Waiting for Slave {axis.id}, Status {axis.HomingStat}");

                    System.Threading.Thread.Sleep(500);
                    masterHomeDone = master.AllCheckHome();
                    slaveHomeDone = slave.AllCheckHome();

                    masterHomingStat = master.AllCheckHomingStat();
                    slaveHomingStat = slave.AllCheckHomingStat();
                    if (masterHomingStat.Any(x => x < 0) || slaveHomingStat.Any(x => x < 0))
                    {
                        //TODO Change report for enum error type
                        master.StopAll();
                        slave.StopAll();
                        Console.WriteLine("Error in one Axis during Homing. Routine Homing Status Report:");
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine($"Master Axis: {master.Axes[i].id}, Homing Status: {masterHomingStat[i]}");
                        }
                        for (int i = 0; i < 2; i++)
                        {
                            Console.WriteLine($"Slave Axis: {slave.Axes[i].id}, Homing Status: {slaveHomingStat[i]}");
                        }
                        break;
                    }

                }
                slave.ResetAxes();
                // TODO missing table possiton
                Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.End)).ToString()); //Go To Turning_Off
            }
            
        }
        #endregion ST_HOMING

        #region ST_READY

        private static void ST_READY(MainProcess p, HSE_Master master, HSE_Slave slave, ref string fileSelected)
        {
            try
            {
                ConsoleKey key = new ConsoleKey();
                //Console.WriteLine("STARTED STATE, current state: Standby");
                switch (p.ReadySM.CurrentState)
                {
                    case ReadyStates.INIT:
                        master.AllMotorOn();
                        slave.AllMotorOn();
                        slave.SyncAxes = true;
                        Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Ready)).ToString());
                        PrintReadyMenu();
                        break;
                    case ReadyStates.STANDBY:
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (p.ReadySM.JogVelKeys.ContainsKey(key)) //same keys for Jog_Dist except for Capslock
                            {
                                if (Console.CapsLock)
                                    Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(p.ReadySM.JogVelKeys[key])).ToString());
                                else
                                    Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(p.ReadySM.JogDistKeys[key])).ToString());
                            }
                            if (p.ReadySM.CurrentState == ReadyStates.JOG_VEL) //On_Change state
                                StartJogVel(p, master, key);
                            if (p.ReadySM.CurrentState == ReadyStates.JOG_DIST) //On_Change state
                            {
                                StartJogDist(p, master, key);
                                Console.WriteLine("Press Space to Halt, ESC to Abort");
                            }
                                
                            if (key == ConsoleKey.C)
                                ConvertCNCfile();
                            if (key == ConsoleKey.F)
                                fileSelected = OpenCNCfile();
                            if (key == ConsoleKey.T)
                                TemperatureControl(master);
                            if (key == ConsoleKey.S)
                                SelectSpeed(master);
                            if (key == ConsoleKey.D)
                                SelectDistance(master);
                            if (key == ConsoleKey.D0)
                                SelectSetPosition(master);
                            if (key == ConsoleKey.I)
                            {
                                DisplayControllerInformation(master);
                                DisplayControllerInformation(slave);
                            }
                            if (!(p.ReadySM.CurrentState == ReadyStates.JOG_VEL || p.ReadySM.CurrentState == ReadyStates.JOG_DIST))
                                PrintReadyMenu();
                        }
                        break;
                    case ReadyStates.JOG_VEL:
                        System.Threading.Thread.Sleep(33);
                        if (!Console.KeyAvailable)
                            Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Halt)).ToString());
                        else
                            key = Console.ReadKey(true).Key;
                        break;
                    case ReadyStates.JOG_DIST:
                        System.Threading.Thread.Sleep(33);
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            switch (key)
                            {
                                case ConsoleKey.Spacebar:
                                    Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Halt)).ToString());
                                    break;
                                case ConsoleKey.Escape:
                                    Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Abort)).ToString());
                                    break;
                                default:
                                    int[] masterMotorStop = master.AllCheckStop();
                                    if (masterMotorStop.All(x => x == default(int)))
                                    {
                                        Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Ready)).ToString());
                                        PrintReadyMenu();
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            int[] masterMotorStop = master.AllCheckStop();
                            if (masterMotorStop.All(x => x == default(int)))
                            {
                                Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Ready)).ToString());
                                PrintReadyMenu();
                            }
                        }
                        break;
                    case ReadyStates.HALT:
                        master.StopAll();
                        Console.WriteLine("READY-> " + (p.ReadySM.MoveNext(ReadyCommands.Ready)).ToString());
                        PrintReadyMenu();
                        break;
                    case ReadyStates.HOMING:
                        Console.WriteLine((p.MoveNext(MainCommands.Home)).ToString()); // Go to Homing
                        break;
                    case ReadyStates.ABORT:
                        Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); // Go to Turning_off
                        break;
                    case ReadyStates.RUNNING:
                        Console.WriteLine((p.MoveNext(MainCommands.Run)).ToString()); // Go to Turning_off
                        break;
                    case ReadyStates.BED_LEVEL:
                        Console.WriteLine((p.MoveNext(MainCommands.BedLevel)).ToString()); // Go to Turning_off
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); //Go To Turning_Off
                
            }
        }
        #endregion ST_READY

        #region ST_BEDLEVEL
        private static void ST_BEDLEVEL(MainProcess p, HSE_Master master, HSE_Slave slave)
        {
            try
            {
                ConsoleKey key = new ConsoleKey();
                switch (p.BedLevelSM.CurrentState)
                {
                    case BedLevelStates.INIT:
                        
                        //units are in um
                        float shim = 350;
                        Vector2 p1 = new Vector2(50000, 50000);
                        Vector2 p2 = new Vector2(200000,400000);
                        Vector2 p3 = new Vector2(300000, 50000);
                        Vector2 home = new Vector2(0,0); //Values come from solidworks
                        float safeDistance = 50000;
                        master.BedLeveler = new BedLeveler(shim, p1, p2, p3, home, safeDistance, master, slave);
                        master.BedLeveler.MoveToOrigin();
                        Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Ready)).ToString());
                        Console.WriteLine("Press Space to Halt, ESC to Abort");
                        break;

                    case BedLevelStates.POINT:
                        
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey().Key;
                            switch (key)
                            {
                                case ConsoleKey.Spacebar:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Halt)).ToString());
                                    break;
                                case ConsoleKey.Escape:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Abort)).ToString());
                                    break;
                            }
                        }
                        int[] masterMotorStop = master.AllCheckStop();
                        if (masterMotorStop.All(x => x == default(int)))
                        {
                            Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Ready)).ToString());
                            PrintBedLevelMenu(p);
                        }
                                
                                
                        
                        break;
                    case BedLevelStates.IDLE:
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (p.BedLevelSM.Keys.ContainsKey(key)) 
                                Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(p.BedLevelSM.Keys[key])).ToString());
                            if (p.BedLevelSM.CurrentState == BedLevelStates.JOG_DIST) //On_Change state
                            {
                                StartJogDist(p, master, key);
                                Console.WriteLine("Press Space to Halt, ESC to Abort");
                            }
                            if (p.BedLevelSM.CurrentState == BedLevelStates.POINT) //On_Change state
                            {
                                switch(key)
                                {
                                    case ConsoleKey.D1:
                                        master.BedLeveler.MoveToPoint(0);
                                        break;
                                    case ConsoleKey.D2:
                                        master.BedLeveler.MoveToPoint(1);
                                        break;
                                    case ConsoleKey.D3:
                                        master.BedLeveler.MoveToPoint(2);
                                        break;
                                }
                                
                                Console.WriteLine("Press Space to Halt, ESC to Abort");
                            }
                            if (p.BedLevelSM.CurrentState == BedLevelStates.BED_LEVELING) //On_Change state
                            {
                                Console.WriteLine($"Initial: {master.Z.Pos},{slave.Z2_Offset},{slave.Z3_Offset}");
                                master.BedLeveler.MoveToOrigin();
                                Console.WriteLine("Press Space to Halt, ESC to Abort");
                            }
                            if (key == ConsoleKey.T)
                                TemperatureControl(master);
                            if (key == ConsoleKey.D)
                                SelectBedLevelDistance(master);
                            if (key == ConsoleKey.F1 || key == ConsoleKey.F2 || key == ConsoleKey.F3)
                                switch(key)
                                {
                                    case ConsoleKey.F1:
                                        master.BedLeveler.P1_Z = master.Z.Pos;
                                        break;
                                    case ConsoleKey.F2:
                                        master.BedLeveler.P2_Z = master.Z.Pos;
                                        break;
                                    case ConsoleKey.F3:
                                        master.BedLeveler.P3_Z = master.Z.Pos;
                                        break;
                                }
                            if (!(p.BedLevelSM.CurrentState == BedLevelStates.BED_LEVELING || p.BedLevelSM.CurrentState == BedLevelStates.POINT || p.BedLevelSM.CurrentState == BedLevelStates.JOG_DIST))
                                //PrintBedLevelMenu(p);
                            Console.WriteLine($"Bed Position: {master.Z.Pos} um\n");
                        }
                        
                        break;
                    case BedLevelStates.BED_LEVELING:

                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            switch (key)
                            {
                                case ConsoleKey.Spacebar:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Halt)).ToString());
                                    break;
                                case ConsoleKey.Escape:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Abort)).ToString());
                                    break;
                            }
                        }
                        
                        masterMotorStop = master.AllCheckStop();
                        if (masterMotorStop.All(x => x == default(int)))
                        {
                            double[]  offsets;
                            offsets = master.BedLeveler.CalculateBedLevel();
                            Console.WriteLine($"{offsets[0]},{offsets[1]},{offsets[2]}");
                            master.BedLeveler.AdjustBedLevel();
                            int[] slaveMotorStop = slave.AllCheckStop();
                            while (slave.Z2.MotionMode != MotionModeType.ECAM_Dir || slave.Z3.MotionMode != MotionModeType.ECAM_Dir)
                            {
                                Console.WriteLine("Waiting offset adjustment");
                                System.Threading.Thread.Sleep(500);
                            }

                            Console.WriteLine($"Final: NewPos: {master.Z.Pos}, OffsetZ2:{slave.Z2_Offset}, OffsetZ3:{slave.Z3_Offset}");
                            Console.WriteLine("BED LEVEL COMPLETED");
                            Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Ready)).ToString());
                        }
                        
                        break;
                    case BedLevelStates.JOG_DIST:
                        System.Threading.Thread.Sleep(33);
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            switch (key)
                            {
                                case ConsoleKey.Spacebar:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Halt)).ToString());
                                    break;
                                case ConsoleKey.Escape:
                                    Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Abort)).ToString());
                                    break;
                            }
                        }
                        
                        masterMotorStop = master.AllCheckStop();
                        if (masterMotorStop.All(x => x == default(int)))
                        {
                            Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Ready)).ToString());
                            PrintBedLevelMenu(p);
                        }
                        
                        break;
                    case BedLevelStates.HALT:
                        master.StopAll();
                        Console.WriteLine("BEDLEVEL-> " + (p.BedLevelSM.MoveNext(BedLevelCommands.Ready)).ToString());
                        PrintReadyMenu();
                        break;
                    case BedLevelStates.ABORT:
                        Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); // Go to Abort
                        break;
                    case BedLevelStates.FINISH:
                        Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString()); // Go to Ready
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); //Go To Turning_Off

            }
        }
#endregion

#region ST_RUNNING

        private static void ST_RUNNING(HSE_Master master, HSE_Slave slave, MainProcess p, ref string fileSelected, FileProcessor converter)
        {
            try
            {
                
                ConsoleKey key = new ConsoleKey();
                //Console.WriteLine("STARTED STATE, current state: Standby");

                switch (p.RunningSM.CurrentState)
                {
                    case RunningStates.INIT:
                        converter = new FileProcessor(fileSelected);
                        Console.WriteLine($"Number of Segments: {converter.Segments.Count}");
                        master.CNC_ClearFIFO();
                        master.CNC_PushInitialPositions();
                        List<CNCASegment> subSegments = new List<CNCASegment>();
                        int freeMemory = master.CNC_GetFreeSpace();
                        int usedMemory = 0;
                        int nextMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) && (subSegments.Count() <= 59) && converter.Segments.Any())
                        {
                            subSegments.Add(converter.Segments.First());
                            usedMemory = 1 + 1 + converter.Segments.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                            converter.Segments.RemoveAt(0); // Remove first element
                            if (converter.Segments.Any())
                                nextMemory = 1 + 1 + converter.Segments.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                        }
                        //master.Timer_AllStat.Stop();
                        master.CNC_pushMultipleSegment(subSegments);
                        //master.Timer_AllStat.Start();
                        if (converter.Segments.Any())
                            converter.CurrentSegment = converter.Segments.First();
                       
                        subSegments.Clear();
                        master.CNC_StepMode = false;
                        master.CNC_Start();
                        Console.WriteLine("RUNNING-> " + (p.RunningSM.MoveNext(RunningCommands.Ready)).ToString());
                        break;
                    case RunningStates.RUNNING:
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (p.RunningSM.runningKeys.ContainsKey(key)) 
                                Console.WriteLine("RUNNING-> " + (p.RunningSM.MoveNext(p.RunningSM.runningKeys[key]).ToString()));
                        }
                        if (p.RunningSM.CurrentState == RunningStates.PAUSE) //On_Change event
                            master.CNC_Pause();
                        if (converter.Segments.Any())
                        {
                            subSegments = new List<CNCASegment>();
                            freeMemory = master.CNC_GetFreeSpace() - 100; // 100 is to avoid spliting a segment in CNC cyclic FIFO
                            usedMemory = 0;
                            nextMemory = 1 + 1 + converter.Segments.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                            if (usedMemory > (freeMemory - nextMemory))
                                break;
                            while (usedMemory < (freeMemory - nextMemory) && (subSegments.Count() <= 59) && converter.Segments.Any())
                            {
                                subSegments.Add(converter.Segments.First());
                                usedMemory = 1 + 1 + converter.Segments.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                                converter.Segments.RemoveAt(0); // Remove first element
                                if(converter.Segments.Any())
                                    nextMemory = 1 + 1 + converter.Segments.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                            }
                            //master.Timer_AllStat.Stop();
                            master.CNC_pushMultipleSegment(subSegments);
                            //master.Timer_AllStat.Start();
                        }
                        else
                        {
                            //Wait for CNC to stop
                            if (!master.CNC_CheckinMotion())
                                Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString()); // Go to Ready finish print
                        }
                        
                        break;
                    case RunningStates.PAUSE:
                        // TODO Define Functionality during Pause
                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (p.RunningSM.runningKeys.ContainsKey(key))
                                Console.WriteLine("RUNNING-> " + (p.RunningSM.MoveNext(p.RunningSM.runningKeys[key])).ToString());
                        }
                        break;
                    case RunningStates.ABORT:
                        Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); // Go to Abort
                        break;
                    case RunningStates.STOP:
                        Console.WriteLine((p.MoveNext(MainCommands.Stop)).ToString()); // Go to Abort
                        break;
                    case RunningStates.END:
                        Console.WriteLine((p.MoveNext(MainCommands.Ready)).ToString()); // Go to Ready
                        break;
                }
            }
            // TODO Exception for each type of error, hardware, software, sensors, etc
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine((p.MoveNext(MainCommands.Abort)).ToString()); //Go To Abort
            }

           
        }
#endregion ST_RUNNING

#endregion STATES

#region FILE_METHODS
        private static string OpenCNCfile()
        {
            // Displays an OpenFileDialog so the user can select a Cursor.  
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                Filter = "UserProgram|*.UserProg.txt",
                Title = "Select a File"
            };
            
            // Show the Dialog.  
            // If the user clicked OK in the dialog and  
            // a .CUR file was selected, open it.  
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;
                Console.WriteLine("Selected File: " + filePath);
                return filePath;
            }
            return "";
        }

        private static void ConvertCNCfile()
        {
            System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
            var fileName = Path.Combine(Environment.GetFolderPath(
             Environment.SpecialFolder.LocalApplicationData), "Agito\\Converter\\GCodeConverter.exe");
            startInfo.FileName = fileName;

            System.Diagnostics.Process GcodeLoadProcess = new System.Diagnostics.Process
            {
                StartInfo = startInfo,
                EnableRaisingEvents = true
            };
            GcodeLoadProcess.Start();
            GcodeLoadProcess.WaitForExit();
        }
#endregion FILE_METHODS

#region JOG_METHODS

        private static void SelectSpeed(HSE_Master master)
        {
            Console.WriteLine("Type the speed in mm/s");
            int intSpeed = Convert.ToInt32(Console.ReadLine()) * 1000;
            Console.WriteLine("Select the Axis= X,Y,Z,E");
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.X:
                    master.X.Speed = intSpeed;
                    break;
                case ConsoleKey.Y:
                    master.Y.Speed = intSpeed;
                    break;
                case ConsoleKey.Z:
                    master.Z.Speed = intSpeed;
                    break;
                case ConsoleKey.E:
                    master.E.Speed = intSpeed;
                    break;
            }
        }

        private static void SelectDistance(HSE_Master master)
        {
            Console.WriteLine("Type the distance in mm");
            int intDistance = Convert.ToInt32(Console.ReadLine()) * 1000;
            Console.WriteLine("Select the Axis= X,Y,Z,E");
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.X:
                    master.JogXYDistance = intDistance;
                    break;
                case ConsoleKey.Y:
                    master.JogXYDistance = intDistance;
                    break;
                case ConsoleKey.Z:
                    master.JogZDistance = intDistance;
                    break;
                case ConsoleKey.E:
                    master.JogEDistance = intDistance;
                    break;
            }
        }

        private static void SelectBedLevelDistance(HSE_Master master)
        {
            Console.WriteLine("Z JOG MENU (Press Key) | 10um (1) | 100um (2) | 1mm (3) | 10mm (4)");
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.D1:
                    master.JogZDistance = 10;
                    break;
                case ConsoleKey.D2:
                    master.JogZDistance = 100;
                    break;
                case ConsoleKey.D3:
                    master.JogZDistance = 1000;
                    break;
                case ConsoleKey.D4:
                    master.JogZDistance = 10000;
                    break;
            }
            Console.WriteLine($"You Selected {master.JogZDistance}um");
        }

        private static void SelectSetPosition(HSE_Master master)
        {
            Console.WriteLine("Type the new position in mm");
            Double dblPosition = Convert.ToDouble(Console.ReadLine())*1000;
            Console.WriteLine("Select the Axis= X,Y,Z,E");
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.X:
                    master.X.SetPosition((int)(dblPosition * master.X.UserUnits));
                    break;
                case ConsoleKey.Y:
                    master.Y.SetPosition((int)(dblPosition * master.Y.UserUnits));
                    break;
                case ConsoleKey.Z:
                    master.Z.SetPosition((int)(dblPosition * master.Z.UserUnits));
                    break;
                case ConsoleKey.E:
                    master.E.SetPosition((int)(dblPosition * master.E.UserUnits));
                    break;
            }
        }

        private static void StartJogDist(MainProcess p, HSE_Master master, ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.A:
                    Console.WriteLine("E+");
                    master.E.MoveRelative(master.JogEDistance);
                    break;
                case ConsoleKey.Z:
                    Console.WriteLine("E-");
                    master.E.MoveRelative(-master.JogEDistance);
                    break;
                case ConsoleKey.UpArrow:
                    Console.WriteLine("Y+");
                    master.Y.MoveRelative(master.JogXYDistance);
                    break;
                case ConsoleKey.DownArrow:
                    Console.WriteLine("Y-");
                    master.Y.MoveRelative(-master.JogXYDistance);
                    break;
                case ConsoleKey.RightArrow:
                    Console.WriteLine("X+");
                    master.X.MoveRelative(master.JogXYDistance);
                    break;
                case ConsoleKey.LeftArrow:
                    Console.WriteLine("X-");
                    master.X.MoveRelative(-master.JogXYDistance);
                    break;
                case ConsoleKey.PageUp:
                    Console.WriteLine("Bed Up");
                    master.Z.MoveRelative(-master.JogZDistance);
                    break;
                case ConsoleKey.PageDown:
                    Console.WriteLine("Bed Down");
                    master.Z.MoveRelative(master.JogZDistance);
                    break;
            }
        }

        private static void StartJogVel(MainProcess p, HSE_Master master, ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.A:
                    Console.WriteLine("E+");
                    master.E.JogVelocity(Math.Abs(master.E.Speed));
                    break;
                case ConsoleKey.Z:
                    Console.WriteLine("E-");
                    master.E.JogVelocity(-Math.Abs(master.E.Speed));
                    break;
                case ConsoleKey.UpArrow:
                    Console.WriteLine("Y+");
                    master.Y.JogVelocity(Math.Abs(master.Y.Speed));
                    break;
                case ConsoleKey.DownArrow:
                    Console.WriteLine("Y-");
                    master.Y.JogVelocity(-Math.Abs(master.Y.Speed));
                    break;
                case ConsoleKey.RightArrow:
                    Console.WriteLine("X+");
                    master.X.JogVelocity(Math.Abs(master.X.Speed));
                    break;
                case ConsoleKey.LeftArrow:
                    Console.WriteLine("X-");
                    master.X.JogVelocity(-Math.Abs(master.X.Speed));
                    break;
                case ConsoleKey.PageUp:
                    Console.WriteLine("Bed Up");
                    master.Z.JogVelocity(-Math.Abs(master.Z.Speed));
                    break;
                case ConsoleKey.PageDown:
                    Console.WriteLine("Bed Down");
                    master.Z.JogVelocity(Math.Abs(master.Z.Speed));
                    break;
            }
        }
#endregion JOG_METHODS 

#region EXTRA_METHODS
        private static void PrintStartedMenu()
        {
            Console.WriteLine("GENERAL MENU |  Info (i) | Temp (t) | Abort (ESC)");
            Console.WriteLine("JOGGING MENU | Home (h) | X (Left,Right) | Y (Up,Down) | Z (Pgup,PgDn) | E (a,z) | Speed (s)");
        }

        private static void PrintReadyMenu()
        {

            Console.WriteLine("GENERAL MENU | Convert File (c) | Open File (f) | Run File (r) | Info (i) | Temp (t) | Abort (ESC)");
            Console.WriteLine("JOGGING MENU | Home (h) | X (Left,Right) | Y (Up,Down) | Z (Pgup,PgDn) | E (a,z) | Speed (s) | Distance (d) ");
            Console.WriteLine("JOGGING MODE | Distance (CapsLock Off) | Velocity (CapsLock ON)");
        }

        private static void PrintBedLevelMenu(MainProcess p)
        {

            Console.WriteLine(p.BedLevelSM.GeneralMenu);
            Console.WriteLine(p.BedLevelSM.JogMenu);
        }

        private static void DisplayControllerInformation(Controller controller)
        {
            // TODO Replace with write to file or pop-up about window
            AAComm.Services.ControllerIdentityContainer cId = controller.IdentityContainer;
            Console.WriteLine($"\n{controller.CurrentConnectionData.Name} Identity Data: \n");
            Console.WriteLine($"AnalogInputSampleRate:{cId.AnalogInputSampleRate}");
            Console.WriteLine($"BootFirmwareVersion:{cId.BootFirmwareVersion}");
            Console.WriteLine($"CNC_Feature_1_Supported:{cId.CNC_Feature_1_Supported}");
            Console.WriteLine($"ConnectedCableType:{cId.ConnectedCableType}");
            Console.WriteLine($"CurrentLoopSampleRate:{cId.CurrentLoopSampleRate}");
            Console.WriteLine($"CustomerCode:{cId.CustomerCode}");
            Console.WriteLine($"FirmwareVersion:{cId.FirmwareVersion}");
            Console.WriteLine($"FirmwareVersionStr:{cId.FirmwareVersionStr}");
            Console.WriteLine($"FPGAVersion:{cId.FPGAVersion}");
            Console.WriteLine($"FPGAVersionStr:{cId.FPGAVersionStr}");
            Console.WriteLine($"HardwareVersion:{cId.HardwareVersion}");
            Console.WriteLine($"IsCiMaster:{cId.IsCiMaster}");
            Console.WriteLine($"IsInBootMode:{cId.IsInBootMode}");
            Console.WriteLine($"LearnProcess_Supported:{cId.LearnProcess_Supported}");
            Console.WriteLine($"ManufacturingDate:{cId.ManufacturingDate}");
            Console.WriteLine($"MaxContCurrent:{cId.MaxContCurrent}");
            Console.WriteLine($"MaxDataRecordingPoints:{cId.MaxDataRecordingPoints}");
            Console.WriteLine($"MaximalBusVoltage:{cId.MaximalBusVoltage}");
            Console.WriteLine($"MaxNumOfRecVectors:{cId.MaxNumOfRecVectors}");
            Console.WriteLine($"MaxPeakCurrent:{cId.MaxPeakCurrent}");
            Console.WriteLine($"MinimalBusVoltage:{cId.MinimalBusVoltage}");
            Console.WriteLine($"NewFeatures_1:{cId.NewFeatures_1}");
            Console.WriteLine($"NumberOfAxes:{cId.NumberOfAxes}");
            Console.WriteLine($"NumberOfMessages:{cId.NumberOfMessages}");
            Console.WriteLine($"NumOfServoAxes:{cId.NumOfServoAxes}");
            Console.WriteLine($"ProductType:{cId.ProductType}");
            Console.WriteLine($"PWMMax:{cId.PWMMax}");
            Console.WriteLine($"SerialNumber:{cId.SerialNumber}");
            Console.WriteLine($"TesterCode:{cId.TesterCode}");
            Console.WriteLine($"UP_DepthOfNumStack:{cId.UP_DepthOfNumStack}");
            Console.WriteLine($"UP_NumOfThreads:{cId.UP_NumOfThreads}");

            AAComm.Services.ConnectionData cData = controller.CurrentConnectionData;
            Console.WriteLine($"\n{controller.CurrentConnectionData.Name} Connection Data\n");
            Console.WriteLine($"CommChannelType{cData.CommChannelType}");
            Console.WriteLine($"ControllerType{cData.ControllerType}");
            Console.WriteLine($"IP Adress:{cData.ET_IP_Str} Port:{cData.ET_Port}");
        }
#endregion ABOUT_METHODS


    }
}


