using System.Collections.Generic;
using System.IO;
using System.Timers;

namespace Essentium3D.Agito.Core.Features
{
    public partial class SlowDataLogger
    {
        private readonly object lockMe = new object();

        public string LogFilePath { get; set; } = "";

        // Specify what you want to happen when the Elapsed event is raised.
        private void OnUploadTimedEvent(object source, ElapsedEventArgs e)
        {
            lock(lockMe)
            {
                int iterations = 0;
                int maxIterations = 5;
                bool emptyBuffer = false;
                while(!emptyBuffer && (iterations <= maxIterations))
                {
                    using (StreamWriter w = File.AppendText($"{LogFilePath}{LogFileName}"))
                    {
                        string rawMessage = Upload();
                        if(rawMessage == "0,0")
                        {
                            emptyBuffer = true;
                            return;
                        }
                        List<string> message_split = new List<string>(rawMessage.Split(','));
                        int nMessages = int.Parse(message_split[0]);
                        message_split.RemoveAt(0);

                        List<List<string>> messageList = new List<List<string>>();
                        for (int i = 0; i < nMessages; i++)
                        {
                            messageList.Add(message_split.GetRange(i * (_numberOfVariables + 1) + 1, _numberOfVariables));
                        }

                        foreach (List<string> msg in messageList)
                        {
                            _timeStamp += _gap;
                            w.WriteLine($"{_timeStamp}," + string.Join($",", msg));
                        }
                    }
                    iterations++;
                }
            }
            
        }
    }
}
