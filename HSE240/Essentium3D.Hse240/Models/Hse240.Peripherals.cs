using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Support.Extensions;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Support.Models;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Data;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hardware.Models;
using Essentium3D.Hardware.Interfaces;
using Newtonsoft.Json.Linq;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using System.Windows.Forms;
using EnumsNET;
using Essentium3D.Agito.Core.Keywords;
using Essentium3D.Gnode;
using MathNet.Numerics.Integration;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        #endregion Members

        #region Properties

        public SerialFanDevice InterfaceBoard => SerialPwmDeviceV1.Instance;
        #endregion Properties


        #region Methods

        #region Public

        public void SetBedTemperature(double temperature)
        {
            var heater = HardwareDevices.Single<InnerBedHeater>();

            if (temperature < 10)
            {
                heater.Enable = false;
            }
            else
            {
                heater.Enable = true;
            }

            heater.Setpoint = temperature;
        }

        /// <summary>
        /// Sets temperature for Build Volume Chamber
        /// </summary>
        /// <param name="temperature"></param>
        public void SetChamberTemperature(double temperature)
        {
            var heater1 = HardwareDevices.Single<OuterBedHeater>();
            var heater2 = HardwareDevices.Single<InfraredHeater1>();
            var heater3 = HardwareDevices.Single<InfraredHeater2>();
            var blowerSpeed = BuildVolumeBlowerSettings.AutoOnSpeed;
            var buildVolumeTempManual = (int)temperature * BuildVolumeHeaterSettings.BuildVolumeTempScaler;

            if (temperature < 10)
            {
                heater1.Enable = false;
                heater2.Enable = false;
                heater3.Enable = false;

                heater1.Setpoint = buildVolumeTempManual;
                heater2.Setpoint = buildVolumeTempManual;
                heater3.Setpoint = buildVolumeTempManual;
            }
            else
            {
                heater1.Enable = true;
                heater2.Enable = true;
                heater3.Enable = true;

                int offset_H1 = BuildVolumeHeaterSettings.BuildVolumeH1Offset;
                int offset_H2 = BuildVolumeHeaterSettings.BuildVolumeH2Offset;
                int offset_H3 = BuildVolumeHeaterSettings.BuildVolumeH3Offset;

                heater1.Setpoint = buildVolumeTempManual + offset_H1;
                heater2.Setpoint = buildVolumeTempManual + offset_H2;
                heater3.Setpoint = buildVolumeTempManual + offset_H3;
            }
            SetAllBuildVolumeBlowerFans(blowerSpeed);
        }

        #endregion Public

        #region Protected


        #endregion Protected

        #region Private

        #endregion Private

        #endregion Methods
    }

}