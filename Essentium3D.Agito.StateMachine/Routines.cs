using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Archimedes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.Agito.StateMachine
{
    public class Routines : IRoutines
    {
        private ArchimedesWrapper _wrapper;

        private int _windowsSize = 64;
        private int _queueSize = 64;
        public Routines(ArchimedesWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public bool IsHoming
        {
            get
            {
                if (_wrapper.Product.Controllers.SelectMany(x => x.AxesList).Any(x => x.Homing == false))
                    return false;
                return true;
            }
        }
        public bool IsJogging { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsParking { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsPrinting { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public void Connect()
        {
            _wrapper.ControllerMethods.Connect(_wrapper.Product.Controllers);
        }
        public dynamic CurrentValues()
        {
            throw new NotImplementedException();
        }
        public void Disconnect()
        {
            KillAll();
            _wrapper.ControllerMethods.Disconnect(_wrapper.Product.Controllers);
        }
        public void Halt()
        {
            StopAll();
        }
        public void Home()
        {
            KillAll();
            foreach (var ctrl in _wrapper.Product.Controllers)
            {
                if (ctrl.Order != 1)
                {
                    ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("HomeAxes")}=1");
                }
                else
                {
                    ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.Home(axis));
                }
            }
        }
        public void Hozzle(bool value)
        {
            throw new NotImplementedException();
        }
        public void Jog(char id, JogType jogType, Directions direction)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id.ToString()).FirstOrDefault();

            switch (jogType)
            {
                case JogType.DISTANCE:
                    _wrapper.AxisMethods.MoveRelative(axis, direction);
                    break;
                case JogType.VELOCITY:
                    _wrapper.AxisMethods.MoveVelocity(axis, direction);
                    break;
                default:
                    break;
            }

        }
        public void KillAll()
        {
            ResetAllAxes();
        }
        public void Park()
        {
            throw new NotImplementedException();
        }
        public bool PermitABL()
        {
            throw new NotImplementedException();
        }
        public bool PermitPark()
        {
            throw new NotImplementedException();
        }
        public bool PermitRunning()
        {
            return true;
            // throw new NotImplementedException();
        }
        public void PrepareMachine()
        {
            foreach (var ctrl in _wrapper.Product.Controllers)
                ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.PowerOn(axis));

            _wrapper.ControllerMethods.SyncAxes(_wrapper.Product.Controllers.Where(controller => controller.Order != 1).ToList(), true);

        }
        public void ResetAllAxes()
        {
            foreach (var ctrl in _wrapper.Product.Controllers)
            {
                if (ctrl.Order != 1)
                    ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("AxesReset")}=1");
                else
                    ctrl.AxesList.ForEach(axis => _wrapper.AxisMethods.Reset(axis));
            }
        }
        public void SetDistance(string id, double distance)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();
            _wrapper.AxisMethods.SetDistance(axis, distance);
        }
        public void SetHozzleRefTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetHozzleTargetTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetVelocity(string id, double velocity)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();
            _wrapper.AxisMethods.SetVelocity(axis, velocity);
        }

        private async Task ReadFile(ITargetBlock<IEnumerable<CNCSegment>> target, string file)
        {
            List<CNCSegment> window = new List<CNCSegment>();

            window.AddRange(_wrapper.Product.InitialConfigurationSegments());
            int lineNo = 0; 
            GnodeConverter GC = new GnodeConverter(); //Similar to a GnodeFactory 
            MotionStatus lastMotion = null; // Similar to CNCStatus but more customized for AMC

            using (StreamReader reader = File.OpenText(file))
            {

                while (!reader.EndOfStream)
                {
                    string line = await reader.ReadLineAsync();
                    lineNo++;
                   // Console.WriteLine("Read line {0}", lineNo);
                    try
                    {
                        Gnode gnode = GC.ConvertToGnode(line, lastMotion);
                        if (gnode.Code != -1)
                        {
                            List<CNCSegment> list = _wrapper.Product.ParseGnodeToSegment(gnode);
                            if (list != null)
                            {
                                window.AddRange(list);
                                if (window.Count > _wrapper.Product.InitialConfiguration.ComputerBufferSize)
                                {
                                    //Console.WriteLine("SendPackage");
                                    await target.SendAsync(window);
                                    window.Clear();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    { }
                }
            }
            if (window.Any())
            {
                await target.SendAsync(_wrapper.Product.InitialConfigurationSegments());
            }
            target.Complete();

        }


        private async Task QueueSegments(ISourceBlock<IEnumerable<CNCSegment>> source)
        {
            int freeMemory = _wrapper.Product.Controllers[0].CNC.FreeSpace;

            while (await source.OutputAvailableAsync())
            {
                var data = await source.ReceiveAsync();
                List<CNCSegment> auxProcess = data.ToList();
                try
                {
                    while (auxProcess.Any())
                    {
                        int speceNeeded = 0;
                        var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + x.Parameters.Count + 3) < freeMemory).ToList();
                        auxProcess.RemoveRange(0, segmentsNew.Count);
                        if (segmentsNew.Any())
                        {
                            //Console.WriteLine("send package");
                             _wrapper.Product.Controllers[0].CNC.Push(segmentsNew);
                            await Task.Delay(100);
                            freeMemory = _wrapper.Product.Controllers[0].CNC.FreeSpace;
                        }
                    }
                }
                catch (Exception ex)
                { }
            }
        }

        public void StartCNC()
        {
            //DataBlocks  Dataflow Configuration
            var blockOptions = new DataflowBlockOptions();
            blockOptions.BoundedCapacity = _wrapper.Product.InitialConfiguration.ComputerBufferSize;
            blockOptions.EnsureOrdered = true;
            var _buffer = new BufferBlock<IEnumerable<CNCSegment>>(blockOptions);


            string FileToProcess = string.Empty;
            //TODO: SelectFile Path
            FileToProcess = "F:\\Projects\\3DEssentium\\GcodeFiles\\Test01.nc";

            Task readFileTask = ReadFile(_buffer, FileToProcess);
            Task sendSegments = QueueSegments(_buffer);

            Task.WaitAll(sendSegments, readFileTask);


        }
        public void StopAll()
        {
            _wrapper.Product.Controllers.SelectMany(x => x.AxesList).ToList().ForEach(axis => _wrapper.AxisMethods.Stop(axis));
        }
        public void TurningOff()
        {
            throw new NotImplementedException();
        }

    }
}
