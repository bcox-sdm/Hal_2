using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.Numerics;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class DualHeadHSE : SingleHeadHSE
    {
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        private string commontNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        public DualHeadHSE()
        {
            Build();
        }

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
            E1 = ExtruderFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_1}", Messenger0); //E xml configuration file
            H1 = HeaterFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_1}", Messenger0, Messenger2); ; //H xml configuration file

        }

        public override void CreateAxesList()
        {
            base.CreateAxesList();
            Controller0Axes.AddRange(new List<Axis> { X1, Y1 });
            MainAxes.AddRange(new List<MainAxis> { X1 , Y1  });
            Heaters.Add(H1);
            Extruders.Add(E1);
        }

        public override void CreateCncAxes()
        {
            base.CreateCncAxes();

            E1.CncTarget = new Register(Controller1_Registers.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller1_Registers.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller1_Registers.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller1_Registers.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller1_Registers.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller1_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.SetRegisters();

            H1.AboveTemperature = new Register(Controller1_Registers.ABOVE_TEMPERATURE_H1);
            H1.MaxLimit = new Register(Controller1_Registers.TEMPERATURE_MAX_LIMIT_H1);
            H1.MinLimit = new Register(Controller1_Registers.TEMPERATURE_MIN_LIMIT_H1);
            H1.Temperature = new Register(Controller1_Registers.TEMPERATURE_H1);
            H1.TemperatureReference = new Register(Controller1_Registers.TEMPERATURE_REFERENCE_H1);
            H1.SetRegisters();

            //Add to Involved Axes using CNCA
            Controller0.CNCA.InvolvedAxes.AddRange(new List<Axis> { X1, Y1 });
        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public override void CreateToolHead()
        {
            base.CreateToolHead();
            ToolHeads.Add(ToolheadFactory.Instance.Create(new List<MainAxis> { X1, Y1, Z1 }, E1, H1, HSE_ToolHeadID.T1));
        }

    }

}
