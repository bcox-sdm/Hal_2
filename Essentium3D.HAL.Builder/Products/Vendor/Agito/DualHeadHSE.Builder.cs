using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.DUAL_HEAD}";


        public MainAxis X1, Y1; // gantry and head 
        public Extruder E1;
        public Heater H1;


        public override void CreateInitialCncConfiguration()
        {
            InitialCncConfiguration = InitialValuesFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNCINITCONFIG}", Messenger0);
        }

        public override void CreateAxes()
        {
            base.CreateAxes();

            X1 = MainAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X1}", Messenger0); //X xml configuration file
            Y1 = MainAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y1}", Messenger0); //Y xml configuration file
            E1 = ExtruderFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.EXTRUDER_1}", Messenger0); //E xml configuration file
            H1 = HeaterFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.HEATER_1}", Messenger2, Messenger0);  //H xml configuration file

        }

        public override void CreateAxesList()
        {
            base.CreateAxesList();
            Controller0Axes.AddRange(new List<Axis> { X1, Y1 });
            MainAxes.AddRange(new List<MainAxis> { X1, Y1 });
            Heaters.Add(H1);
            Extruders.Add(E1);
        }


        public override void CreateCncAxes()
        {
            base.CreateCncAxes();

            E1.CncTarget = new Register(Controller0_Registers.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller0_Registers.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller0_Registers.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller0_Registers.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller0_Registers.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller0_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.SetRegisters();

            H1.AboveTemperature = new Register(Controller0_Registers.ABOVE_TEMPERATURE_H1);
            H1.MaxLimit = new Register(Controller0_Registers.TEMPERATURE_MAX_LIMIT_H1);
            H1.MinLimit = new Register(Controller0_Registers.TEMPERATURE_MIN_LIMIT_H1);
            H1.Temperature = new Register(Controller0_Registers.TEMPERATURE_H1);
            H1.TemperatureReference = new Register(Controller0_Registers.TEMPERATURE_REFERENCE_H1);
            H1.SetRegisters();

            //Add to Involved Axes using CNCA
            Controller0.CNCA.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
        }

        public override void CreatePeripherals()
        {
            base.CreatePeripherals();
            partFan_T1 = new SlowPWM(Messenger0,
                new Register(Controller0_Registers.PART_FAN_T1_ENABLE),
                new Register(Controller0_Registers.PART_FAN_T1_DUTY));
        }

        public override void CreateControllers()
        {
            base.CreateControllers();
            Controller0.AxesList.AddRange(new List<Axis> { X1, Y1, E1 });
            Controller2.AxesList.AddRange(new List<Axis> { H1 });
        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public override void CreateToolHead()
        {
            //TODO: Change to XML configuration the bit and axis
            DigitalInput touchSensor = new DigitalInput(X1, 8);
            DigitalInput hozzleSafetyStatus = new DigitalInput(H1, 5);
            DigitalOutput hozzleSafetyRelay = new DigitalOutput(H1, 1);
            SlowPWM partFan = new SlowPWM(Messenger0,
                                new Register(Controller0_Registers.PART_FAN_T1_ENABLE),
                                new Register(Controller0_Registers.PART_FAN_T1_DUTY));


            base.CreateToolHead();
            ToolHeads.Add(ToolheadFactory.Instance.Create(new List<MainAxis> { X1, Y1, Z1 }, E1, H1, HSE_ToolHeadID.T1, partFan, touchSensor, hozzleSafetyStatus, hozzleSafetyRelay));
            ToolHeads[1].Reg_StartTouchRoutine = new Register(Controller0_Registers.START_TOUCH_ROUTINE_T1);
            ToolHeads[1].Reg_TouchDone = new Register(Controller0_Registers.TOUCH_DONE_T1);
            ToolHeads[1].Reg_TouchSample = new Register(Controller0_Registers.SAMPLE_T1);

        }

    }
}
