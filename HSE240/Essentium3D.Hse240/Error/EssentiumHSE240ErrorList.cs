using Stateless.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Essentium3D.Hse240.Error
{
    public class EssentiumHSE240ErrorList
    {
        public static Dictionary<int, string> Errors = new Dictionary<int, string> {

            // Calibration Errors
            { 60000,"Calibration Failed on Swap Toolhead"},
            { 60001,"Calibration Failed on Wipe Toolhead"},
            { 60002,"Calibration Failed on Find Z Zero"},
            { 60003,"Calibration Failed on Offset Calibration"},
            { 60004,"Calibration Failed due Invalid Offsets"},
            { 60005,"Calibration Failed on BedMapping"},

            // Workflow errors
            { 70000,"Connection Error, not possible to connect to controller" },
            { 70001,"Invalid action for the current state" },
            { 70002,"Previous session end not properly" },
            { 70003,"Enter Maintenence Routine Timeout" },
            { 70004,"Range no valid" },
            { 70005,"InvalidTargetTemperature" },
            { 70006,"Door is open" },
            { 70007,"Machine is not preheated" },
            { 70008,"Mismatch between loaded material and desired setup" },
            { 70009,"Mismatch between installed nozzle and desired setup" },
            { 70010,"Mismatch between installed bed and desired setup" },
            { 70011,"Machine needs to be homed before calibration" },
            { 70012,"Calibration is not allowed on Pause state" },
            { 70013,"Nozzle is needed" },
            { 70014,"Materaial is needed" },
            { 70015,"Invalid Bed Type" },
            { 70016,"Invalid Nozzle Type" },
            { 70017,"Invalid Material Type" },
            { 70018,"ToolHead already loaded" },
            { 70019,"ToolHead Nozzle Relay Safety error" },
            { 70020,"Unable to unload toolhead" },
            { 70021,"ToolHead is not loaded" },
            { 70022,"Axes have error"  },

            // Print Setup Errors
            { 70101,"The file dont exist." },
            { 70102,"Machine needs to be homed before print" },
            { 70103,"Machine needs to be Calibrated before print" },
            { 70104,"Canisters are not loaded" },

            // Materials Errors
            { 71001,"The combination Nozzle,Material already exist."},
            
            // Initialization Errors
            { 80001,"Commutate fail max try number reached" },
            { 80002,"Error Enabling HV" },
            { 80003,"Error Homming" },
            { 80004,"Safety system is preventing enable the printer" },

            // File error
            { 90001,"File path is not valid" },
            { 90002,"File name is not valid" },

            // General Errors
            { 99998,"Task Canceled" },
            { 99999,"Unknown Error" },
        };
    }
}
