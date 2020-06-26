using Essentium3D.Gnode;
using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Archimedes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.StateMachine
{
    public class Routines : IRoutines
    {
        private ArchimedesWrapper _wrapper;
        private bool _start = false;
        private bool _endFile = false;
        

        public Routines(ArchimedesWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        public event EventHandler<AgitoWrapperEventArgs> WarningEvent;

        protected virtual void OnWarningEvent(AgitoWrapperEventArgs e)
        {
            WarningEvent?.Invoke(this, e);
        }

        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public bool IsHoming
        {
            get
            {
                if (_wrapper.Product.MainAxes.Any(x => x.StatusParams.HomingStat != HomingStatType.HomeSuccesful) ||
                    _wrapper.Product.SynchronizedAxes.Any(x => x.StatusParams.HomingStat != HomingStatType.HomeSuccesful))
                    return false;
                return true;
            }
        }
        public bool IsParking
        {
            get
            {
                return false;
            }
        }
        public bool IsPrinting => _wrapper.Product.IsPrinting();

        public void Connect()
        {
            _wrapper.Product.Connect();
            //_wrapper.PrinterMethods.Connect(_wrapper.Product.Controllers);
        }

        public dynamic CurrentValues()
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            KillAll();
            _wrapper.Product.Disconnect();
            //_wrapper.PrinterMethods.Disconnect(_wrapper.Product.Controllers.Where(ctrl => ctrl.IsConnected).ToList());
        }

        public void Halt()
        {
            StopAll();
        }

        public void HomeAll()
        {
            
            //Disable SyncAxes
           
            //// Disable Axes 
            //KillAll();
            _wrapper.Product.SyncAxes_Disable();
            _wrapper.Product.SyncAxes_Home();
            //OnWarningEvent(new AgitoWrapperEventArgs(1000, $"{this.ToString()}, {nameof(HomeAll)}"));
            //throw new Exception("Homing Exception Test");
            _wrapper.Product.MainAxes.ForEach(axis => _wrapper.AxisMethods.Home(axis));
        }


        public void Hozzle(bool value)
        {
            throw new NotImplementedException();
        }

        public bool IsJogging(string axisId)
        {
            var x = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(axis => axis.CNCName == axisId).FirstOrDefault();
            if (x.StatusParams.MotionStat != MotionStatType.NotInMotion)
                return true;
            return false;
        }

        public void Jog(string id, JogType jogType, Directions direction)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id.ToString()).FirstOrDefault();

            double speed = new double();
            double distance = new double();

            if (axis.CNCName.Contains("X") || axis.CNCName.Contains("Y"))
            {
                speed = _wrapper.Product.XYSpeed;
                distance = _wrapper.Product.XYDistance;
            }
                
            if (axis.CNCName.Contains("Z"))
            {
                speed = _wrapper.Product.ZSpeed;
                distance = _wrapper.Product.ZDistance;
            }
            if (axis.CNCName.Contains("E"))
            {
                speed = _wrapper.Product.ESpeed;
                distance = _wrapper.Product.EDistance;
            }

            axis.Speed = speed;
            switch (jogType)
            {
                case JogType.DISTANCE:
                    _wrapper.AxisMethods.MoveRelative(axis, direction, distance, speed);
                    break;
                case JogType.VELOCITY:
                    _wrapper.AxisMethods.JogVelocity(axis, direction, speed);
                    break;
                default:
                    break;
            }

        }

        public void KillAll()
        {
            _wrapper.Product.SyncAxes_Enable();
            _wrapper.Product.MainAxes.ForEach(axis => axis.SetPower(ON_OFF.OFF));
            _wrapper.Product.SynchronizedAxes.ForEach(axis => axis.SetPower(ON_OFF.OFF));
            _wrapper.Product.Extruders.ForEach(axis => axis.SetPower(ON_OFF.OFF));
            //_wrapper.Product.DisableHeaters();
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
            _wrapper.Product.MainAxes.ForEach(axis => _wrapper.AxisMethods.Enable(axis));
            _wrapper.Product.SyncAxes_Enable();
            //_wrapper.PrinterMethods.SyncAxes(product, true);


        }
        public void ResetAllAxes()
        { 

            //_wrapper.PrinterMethods.SyncAxes(f);
            //_wrapper.Product.SyncAxes(true);
            _wrapper.Product.ResetAxes();
            
            /*
            _wrapper.Product.Controllers
                .Where(ctrl => (ctrl.GetRegisterCodeByName("axesReset_Z").Length > 0 && ctrl.Order>0) && ctrl.IsConnected).ToList()
                .ForEach(ctrl => ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("axesReset_Z")}=1"));
            */
        }
        public void SetXYDistance(string id, double distance)
        {
            var axis = _wrapper.Product.XYDistance = distance;
        }
        public void SetHozzleRefTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetHozzleTargetTemp(double temp)
        {
            throw new NotImplementedException();
        }
        public void SetXYVelocity(string id, double velocity)
        {
            var axis = _wrapper.Product.Controllers.SelectMany(ctrl => ctrl.AxesList).Where(x => x.CNCName == id).FirstOrDefault();
            _wrapper.AxisMethods.SetSpeed(axis, velocity);
        }

        public async void StartCNC()
        {
            try
            {
                //DataBlocks  Dataflow Configuration
                var blockOptions = new DataflowBlockOptions();
                blockOptions.BoundedCapacity = _wrapper.Product.InitialCncConfiguration.ComputerBufferSize;
                blockOptions.EnsureOrdered = true;
                var _buffer = new BufferBlock<IEnumerable<CNCSegment>>(blockOptions);

                _start = false;
                _endFile = false;
                _wrapper.Product.ClearCNC();
                _wrapper.Product.SetCNCStepMode(ON_OFF.OFF);


                string FileToProcess = string.Empty;
                FileToProcess = FileDirectory.ToString() + FileName.ToString();



                Task readFileTask = ReadFile(_buffer, FileToProcess);
                Task sendSegments = QueueSegments(_buffer);

                if(readFileTask.IsFaulted)
                    throw readFileTask.Exception;

                if (sendSegments.IsFaulted)
                    throw sendSegments.Exception;

                Task.WaitAll(sendSegments, readFileTask);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            

          
        }

        public void Stop(string axisId)
        {
            _wrapper.AxisMethods.Stop(_wrapper.Product.Controllers.Where(x => x.IsConnected).SelectMany(x => x.AxesList).FirstOrDefault(axis => axis.CNCName == axisId));
        }

        public void StopAll()
        {
            _wrapper.Product.Controllers.Where(x => x.IsConnected).SelectMany(x => x.AxesList).ToList().ForEach(axis => _wrapper.AxisMethods.Stop(axis));
        }

        public void TurningOff()
        {
            StopAll();
            KillAll();
        }

        private async Task QueueSegments(ISourceBlock<IEnumerable<CNCSegment>> source)
        {
            int freeMemory = _wrapper.Product.Controllers[0].CNCA.FreeSpace;
            //#if DEBUG
            //            freeMemory = 4;
            //#endif

            while (await source.OutputAvailableAsync())
            {
                freeMemory = _wrapper.Product.Controllers[0].CNCA.FreeSpace;
                var data = await source.ReceiveAsync();
                List<CNCSegment> auxProcess = data.ToList();
                try
                {
                    while (auxProcess.Any())
                    {

                        if (freeMemory > 256)
                        { 
                            freeMemory = 128;
                        }
                        else {
                            if (!_start)
                            {
                                _wrapper.Product.StartCNC();
                                _start = true;
                            }
                            freeMemory = 0;
                        }
                        
                        int speceNeeded = 0;
                        var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + x.Parameters.Count + 3) < (freeMemory-64)).ToList();
                        //var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + 1) < freeMemory).ToList();

                        if (segmentsNew.Count == 0) {
                            await Task.Delay(10000);
                        }

                       
                        auxProcess.RemoveRange(0, segmentsNew.Count);
                        if (segmentsNew.Any())
                        {
                            //Logger.WriteLine("send package");
                            _wrapper.Product.Controllers[0].CNCA.PushMultipleSegments(segmentsNew);

                           
                            //#if DEBUG
                            //                            freeMemory = 4;
                            //#endif
                        }

                        await Task.Delay(100);
                        _wrapper.Product.Controllers[0].DefragmentAllStat();
                        freeMemory = _wrapper.Product.Controllers[0].CNCA.FreeSpace;
                    }
                }
                catch (Exception ex)
                { }
            }
            if (_endFile && !_start) {
                _wrapper.Product.StartCNC();
                _start = true;
            }
        }

        private async Task ReadFile(ITargetBlock<IEnumerable<CNCSegment>> target, string file)
        {
            List<CNCSegment> window = new List<CNCSegment>();

            window.AddRange(_wrapper.Product.InitialConfigurationSegments());
            int lineNo = 0;
            GnodeFactory gnodeFactory = new GnodeFactory(); //Similar to a GnodeFactory 
            gnodeFactory.InitializeMachineState();
           //TO Read Only SegmentsFiles
            // List<CNCSegment> list = UserProgram.ConvertToSegments(file);
           // await target.SendAsync(list);

            using (StreamReader reader = File.OpenText(file))
            {

                while (!reader.EndOfStream)
                {
                    string line = await reader.ReadLineAsync();
                    lineNo++;
                    // Logger.WriteLine("Read line {0}", lineNo);
                    try
                    {
                        if ((line.Length == 0 || line[0] == ';'))
                            continue;
                        Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
                        if (gnode.Code != -1)
                        {
                            List<CNCSegment> list = _wrapper.Product.ParseGnodeToSegment(gnode);

                            if (list == null)
                            {
                            }
                            else
                            {
                                window.AddRange(list);
                                //int bufferAvalible = _wrapper.Product.InitialCncConfiguration.ComputerBufferSize > _wrapper.Product.Controllers[0].CNC.FreeSpace ? _wrapper.Product.InitialCncConfiguration.ComputerBufferSize : _wrapper.Product.InitialCncConfiguration.ComputerBufferSize; 
                                if (window.Count > _wrapper.Product.InitialCncConfiguration.ComputerBufferSize)
                                {
                                    //Logger.WriteLine("SendPackage");
                                    await target.SendAsync(window);
                                    window.Clear();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    { 
                        throw new Exception($"Error in Segment Conversion on line:{line} \n Base Error{ex}");
                    }
                }
            }
            _endFile = true;
            if (window.Any())
            {
                await target.SendAsync(window);
            }
            target.Complete();

        }

        public void SetXYDistance(double distance)
        {
            _wrapper.Product.XYDistance = distance;
        }

        public void SetEDistance(double distance)
        {
            _wrapper.Product.EDistance = distance;
        }

        public void SetZDistance(double distance)
        {
            _wrapper.Product.ZDistance = distance;
        }

        public void SetXYVelocity(double velocity)
        {
            _wrapper.Product.XYSpeed = velocity;
        }

        public void SetZVelocity(double velocity)
        {
            _wrapper.Product.ZSpeed = velocity;
        }

        public void SetEVelocity(double velocity)
        {
            _wrapper.Product.ESpeed = velocity;
        }
    }
}
