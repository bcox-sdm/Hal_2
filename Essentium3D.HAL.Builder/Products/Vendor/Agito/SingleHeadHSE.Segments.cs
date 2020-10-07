using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.GnodeToCNCSegments;
using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE
    {


        private bool _start = false;

        private async Task QueueSegments(ISourceBlock<IEnumerable<CNCSegment>> source)
        {
            int freeMemory = Controller0.CNCA.FreeSpace;
            //#if DEBUG
            //            freeMemory = 4;
            //#endif

            while (await source.OutputAvailableAsync())
            {
                freeMemory = Controller0.CNCA.FreeSpace;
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
                        else
                        {
                            if (!_start)
                            {
                                StartCNC();
                                _start = true;
                            }
                            freeMemory = 0;
                        }

                        int speceNeeded = 0;
                        var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + x.Parameters.Count + 3) < (freeMemory - 64)).ToList();
                        //var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + 1) < freeMemory).ToList();

                        if (segmentsNew.Count == 0)
                        {
                            await Task.Delay(10000);
                        }


                        auxProcess.RemoveRange(0, segmentsNew.Count);
                        if (segmentsNew.Any())
                        {
                            //Logger.WriteLine("send package");
                            Controller0.CNCA.PushMultipleSegments(segmentsNew);


                            //#if DEBUG
                            //                            freeMemory = 4;
                            //#endif
                        }

                        await Task.Delay(100);
                        freeMemory = Controller0.CNCA.FreeSpace;
                    }
                }
                catch (Exception ex)
                { }
            }
            if (!_start)
            {
                StartCNC();
                _start = true;
            }
        }


        public virtual void StartCNC()
        {

            // File Conversion
            AgitoConverter converter = new AgitoConverter(ToolHeads.ToList<IToolHeadConvertable>());
            string FileToProcess = string.Empty;
            FileToProcess =Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations(InitialCncConfiguration);
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {_segmentList.Count}");
            int[] initialPositions = Controller0.CNCA.PushInitialPosition();
            string fullFileName = FileToProcess + ".txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine(CNCSegmentTypes.Get_T7_SetInitialPositions(Controller0.CNCA.GetPortIds(),
                                                                       initialPositions).ToUserProgram());
                w.WriteLine(UserProgram.ConvertToUserProgram(_segmentList),0);
            }
            Process.Start("notepad.exe", fullFileName);
            FillBuffer();
            int i = 0;
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.SetPosition(initialPositions[i++], true));
            Controller0.CNCA.Start();
           
        }
        /*
        /// <summary>
        /// Monitors the buffer space and keep it full as long as there are segments in the list
        /// </summary>
        /// <param name="segmentList"></param>
        private void KeepBufferFull(List<CNCSegment> segmentList)
        {

            if (segmentList.Any())
            {
                Thread.Sleep(1000);
                var subSegments = new List<CNCSegment>();
                int freeMemory = Controller0.CNCA.FreeSpace - 100;
                int usedMemory = 0;
                int nextMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                
                while (usedMemory < (freeMemory - nextMemory) && ((usedMemory + nextMemory) < 60) && segmentList.Any())
                {
                    subSegments.Add(segmentList.First());
                    usedMemory += 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                    segmentList.RemoveAt(0); // Remove first element
                    if (segmentList.Any())
                        nextMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                }
                Controller0.CNCA.PushMultipleSegments(subSegments, true);
            }
        }
        */

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer()
        {
            List<CNCSegment> subSegments = new List<CNCSegment>();
            int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;

            int nextMemory = _segmentList.First().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
            while (freeMemory > nextMemory && _segmentList.Any())
            {
                int usedMemory = 0;
                while (usedMemory < (freeMemory - nextMemory) &&
                        ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                        _segmentList.Any())
                {
                    subSegments.Add(_segmentList.First());
                    usedMemory += _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                    _segmentList.RemoveAt(0); // Remove first element
                    if (_segmentList.Any())
                        nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                }
                if(subSegments.Count > 0)
                {
                    Controller0.CNCA.PushMultipleSegments(subSegments);
                    subSegments.Clear();
                }

                if (_segmentList.Any())
                    nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                Logger.WriteLine($"Remaining CNC Commands: {_segmentList.Count}");
            }
            return _segmentList.Any();
        }


    }
}
