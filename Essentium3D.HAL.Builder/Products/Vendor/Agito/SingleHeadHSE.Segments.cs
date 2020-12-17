using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler.Connection;
using Essentium3D.Agito.GnodeToCNCSegments;
using Essentium3D.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE
    {
        public virtual void StartCNC()
        {
            // File Conversion
            Logger.WriteLine("Converting Gcode...");
            AgitoConverter converter = new AgitoConverter(ToolHeads.ToList<IToolHeadConvertable>(),CNCParameters);
            string FileToProcess = string.Empty;
            FileToProcess =Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations();
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {_segmentList.Count}");
            SegmentTotal = _segmentList.Count;


            Logger.WriteLine("Writing Debug File...");
            string fullFileName = FileToProcess + "_DEBUG.txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine(UserProgram.ConvertToUserProgram(_segmentList),0);
            }
            Logger.WriteLine($"Downloading {_segmentList.Count} Segments...");
            FillBuffer();
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Segments = {_segmentList.Count}");
            Controller0.CNCA.Start();
           
        }

        public void StopCNC()
        {
            Controller0.CNCA.StopCNC();
        }

        public void PauseCNC()
        {
            Controller0.CNCA.Pause();
        }

        public void ResumeCNC()
        {
            Controller0.CNCA.Resume();
        }

        public void DoStepCNC()
        {
            Controller0.CNCA.DoStep();
        }

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer()
        {
            if (_segmentList.Any())
            {
                StopRefreshData();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _segmentList.First().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    while (freeMemory > nextMemory && _segmentList.Any())
                    {
                        if (IsAborted)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                                ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                                _segmentList.Any())
                        {
                            subSegments.Add(_segmentList.First());
                            usedMemory += _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            _segmentList.RemoveAt(0); // Remove first element
                            if (_segmentList.Any())
                                nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }
                        if (subSegments.Count > 0)
                        {
                            Controller0.CNCA.PushMultipleSegments(subSegments, AgitoParameters.DisableBulkSegments);
                            subSegments.Clear();
                        }
                        if (_segmentList.Any())
                            nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if(counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteLine($"Buffer Free Memory: {freeMemory}, Remaining Segments:{_segmentList.Count()}");
                        }

                    }

                   
                }
                catch(Exception ex)
                {
                    Logger.WriteLine($"Error downloading segments: \n{ex.Message}");
                }
                finally
                {
                    StartRefreshData();
                }
                
            }
            return _segmentList.Any();
        }


    }
}
