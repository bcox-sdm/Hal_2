using Common.GatedEvents;
using System;
using System.Collections.Generic;

namespace Common.Events
{
    public interface IController
    {
        string Name { get; set; }
    }

    public class ControllerInfoArgs : BaseArgs, IDescribe
    {
        public List<IController> Controllers;

        public ControllerInfoArgs(List<IController> Controllers)
        {
            this.Controllers = Controllers;
        }
        public override string Describe(string Preface = "")
        {
            return Preface + "ControllerInfoArgs";
        }
    }
}
