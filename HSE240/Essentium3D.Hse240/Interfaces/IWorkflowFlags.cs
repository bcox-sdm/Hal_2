using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IWorkflowFlags
    {
        // Controller Flags
        //bool IsHVEnabled         {get  ; set;}
        //bool IsCommutated        {get  ; set;}
        //bool IsHomed             {get  ; set;}
        bool IsPrintDisconnected {get  ; set;}

        // Workflow Flags
        //bool IsControlConfigured {get  ; set;}
        //bool IsCalibrated        {get  ; set;}
        //bool IsPaused            {get  ; set;}
        //bool IsPreHeated         {get  ; set;}
        //bool IsPrintAborted      {get  ; set;}
        //bool IsPrintDone         {get  ; set;}
        //bool IsPowerFail         {get; set; }
    }
}
