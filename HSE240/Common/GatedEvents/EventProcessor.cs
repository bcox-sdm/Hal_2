using System;
using System.Collections.Generic;
using System.Threading;
using System.Collections.Concurrent;
using System.Diagnostics;
using ThreadState = System.Threading.ThreadState;

using Common;
using Common.Events;

namespace Common.GatedEvents
{
    public class EventProcessor : IDisposable, IDescribe
    {
        private enum ErrorCodes
        {
            PlaceHolder = 13000,
            EventException = 13001,
        }

        private bool AllowToProcess = false;
        private Timer EventStatsUpdate;
        public IEventStatsViewer StatsViewer;
        private int MaximumInQueue = 0;
        private int MaximumWaitTime = 0;
        private double AverageWaitTime = 1;

        private int _MaxNumberOfThreads = 15;          // Default value.  Can set to a larger number or smaller number and the number of threads will adjust when at a breaking point
        public int MaxNumberOfThreads
        { 
            get { return _MaxNumberOfThreads; }
            set { _MaxNumberOfThreads = value; }
        }

        public ThreadState[] ThreadStates
        {
            get
            {
                ThreadState[] RetStates = new ThreadState[ThreadList.Count];
                for (int i = 0; i < ThreadList.Count; i++)
                {
                    RetStates[i] = ThreadList[i].ThreadState;
                }
                return RetStates;
            }
        }

        private BlockingCollection<TaskEvent> TaskList = new BlockingCollection<TaskEvent>(new ConcurrentQueue<TaskEvent>());
        private List<Thread> ThreadList = new List<Thread>();

        AutoResetEvent WaitingForDone = new AutoResetEvent(false);

        public log4net.ILog log { get { return CommonEvents.log; } }

        private static object LockObject = new object();
        private static bool EventsInitialized = false;

        public EventProcessor()
        {
            lock(LockObject)
            {
                if (!EventsInitialized)
                {
                    EventsInitialized = true;
                    CommonEvents.WaitForThisTaskToFinish.Event += WaitForThisTaskToFinishHandler;
                    CommonEvents.CallBack.Event += CallBackHandler;
                }
            }
        }

        public void StartEventProcessing(IEventStatsViewer StatsViewer)
        {
            lock (this)
            {
                TaskEvent[] TmpTaskList = TaskList.ToArray();
                foreach (TaskEvent Task in TmpTaskList)
                {
                    Task.Stopwatch.Restart();                           // Restart timer now that events are allowed to process
                }
                AllowToProcess = true;                                  // Allow to process now
            
                CreateThread();                                         // Create at least one thread for processing events

                if (StatsViewer != null)
                {
                    this.StatsViewer = StatsViewer;
                    EventStatsUpdate = new Timer(EventStatsUpdateHandler, null, 0, 500);
                                                                        // Update GUI with event stats somewhat regularly
                }
            }
        }

        private const int BoxCarAverageSamples = 20;
        private void EventStatsUpdateHandler(object obj)
        {
            if (StatsViewer != null)
            {
                int CurrentInQueue = TaskList.Count;
                StatsViewer.CurrentInQueue = CurrentInQueue;
                StatsViewer.AverageInQueue = (StatsViewer.AverageInQueue * (BoxCarAverageSamples - 1) + CurrentInQueue) / BoxCarAverageSamples;
                if (MaximumInQueue > StatsViewer.MaximumInQueue)
                    StatsViewer.MaximumInQueue = MaximumInQueue;
                StatsViewer.AverageWaitTime = AverageWaitTime;
                if (MaximumWaitTime > StatsViewer.MaximumWaitTime)
                    StatsViewer.MaximumWaitTime = MaximumWaitTime;
                StatsViewer.Threads = ThreadList.Count;
            }
        }

        private void CreateThread()
        {
            int WorkerIdx = ThreadList.Count;
            if (WorkerIdx < MaxNumberOfThreads)                     // Don't try to create a thread if already at max
            {
                if (AllowToProcess)
                {
                    lock (this)
                    {
                        WorkerIdx = ThreadList.Count;
                        if (WorkerIdx < MaxNumberOfThreads)         // Check again inside lock
                        {
                            Thread thread = new Thread(() => DoWork(WorkerIdx));
                            thread.Name = "Event Processor " + (WorkerIdx + 1);
                            ThreadList.Add(thread);
                            thread.Start();
                        }
                    }
                }
            }
        }

        static AutoResetEvent WaitForChangeInTasks = new AutoResetEvent(false);
        /// <summary>
        /// DoWork - Working thread for each thread in the event processor
        /// 
        /// Will terminate when the TaskList.CompleteAdding is called 
        /// </summary>
        /// <param name="ThreadNumber">0 to n-1 for n event processing threads created</param>
        private void DoWork(int ThreadNumber)
        {
            TaskEvent CurrentTask;
            bool TaskCancelled;

            while (!TaskList.IsCompleted && ThreadNumber < MaxNumberOfThreads)
            {
                // Terminate thread before getting another event to process if user reduces number of allowed threads for processor
                CurrentTask = GetNextTask(ThreadNumber);            // Call will block.  If TaskList.CompleteAdding() is called, will generate InvalidOperationException
                TaskCancelled = false;

                while (CurrentTask != null)                         // Will be null when thread is terminated
                {
                    try
                    {
                        //bdc System.Diagnostics.Debug.WriteLine($"DoWork 154 ({ThreadNumber}), Event: {CurrentTask.Event.Name}, CancellingEvent: {CurrentTask.Event.CancellingEvent}, TaskCancelled: {TaskCancelled}");
                        // bdc test if (CurrentEvent.LogThis)
                        //    CurrentEvent.Sender.log.Debug("Continuing Task: " + CurrentEvent.Describe());
                        if (CurrentTask.Stopwatch != null)          // Continuation tasks do not wait in queue after first task completes, so don't count them
                        {
                            int TimeElapsed = (int)CurrentTask.Stopwatch.ElapsedMilliseconds;
                            if (TimeElapsed > MaximumWaitTime)
                                MaximumWaitTime = TimeElapsed;
                            AverageWaitTime = (AverageWaitTime * (BoxCarAverageSamples - 1) + TimeElapsed) /
                                              BoxCarAverageSamples;
                            if (StatsViewer != null)
                                StatsViewer.LastWaitTime = TimeElapsed;
                        }
                        if (!TaskCancelled)
                        {
                            TaskCancelled = CurrentTask.Process();
                        }
                        else if (CurrentTask.AlwaysProcess)
                        {
                            CurrentTask.Process();
                        }
                    }
                    catch (Exception e)
                    {
                        string s;
                        log.Debug("Exception: " + e);
                        if (e is EventArgsException)
                        {
                            EventArgsException ThisException = e as EventArgsException;
                            s = ThisException.Args.ToString();
                        }
                        else
                            s = e.ToString();

                        log.Error("Terminating Event Processor Thread " + ThreadNumber + ", Exception: " + s);
                        CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.Error, new ErrorEventArgs(MachineStates.Warning, "Processor", (uint)ErrorCodes.EventException,
                                                                     Common.Resource.ResourceManager.GetString(ErrorCodes.EventException.ToString()) + s)));
                        TaskCancelled = true;
                    }

                    //bdc System.Diagnostics.Debug.WriteLine($"DoWork 194 ({ThreadNumber}), Event: {CurrentTask.Event.Name}, CancellingEvent: {CurrentTask.Event.CancellingEvent}, TaskCancelled: {TaskCancelled}");
                    CurrentTask.EndProcessing();
                    WaitForChangeInTasks.Set();

                    CurrentTask = CurrentTask.TaskToRunWhenDone;
                    if (CurrentTask != null)
                    {
                        while (!CurrentTask.CanProcess())
                        {
                            WaitForChangeInTasks.WaitOne(1000);
                            if (TaskList.IsCompleted)
                            {
                                CurrentTask = null;
                                break;
                            }
                        }
                    }
                }
            }

            log.Debug("Ending Event Processor: " + ThreadNumber);
            WaitingForDone.Set();
        }

        private TaskEvent GetNextTask(int ThreadNumber)
        {
            try
            {
                do
                {
                    TaskEvent CurrentTask = TaskList.Take();             // Call will block.  If TaskList.CompleteAdding() is called, will generate InvalidOperationException
                    if (CurrentTask.CanProcess())
                    {
                        System.Diagnostics.Debug.WriteLine($"GetNextTask ({ThreadNumber}), event: {CurrentTask.Event}, number of tasks: {TaskList.Count}");
                        return CurrentTask;                         // **** Successful return ****
                    }
                    TaskList.Add(CurrentTask);                      // Add task back on the queue to get another chance. Remember task order is not guaranteed unless linked in the task itself
                    WaitForChangeInTasks.WaitOne();
                } while (!TaskList.IsCompleted);
            }
            catch (InvalidOperationException e)
            {
                if (AllowToProcess)
                    log.Debug("Terminating Event Processor Thread " + ThreadNumber + ", InvalidOperation", e);
                else
                    log.Debug("Terminating Event Processor Thread " + ThreadNumber);
            }
            return null;
        }

        /// <summary>
        /// AddTask - Queue a new task to be processed
        /// 
        /// Routine will add new threads if there are fewer threads than the max permitted and the queue is not empty
        /// </summary>
        /// <param name="Task"></param>
        public void AddTask(TaskEvent Task)
        {
            try
            {
                Task.Stopwatch = new Stopwatch();
                Task.Stopwatch.Start();
                int NumberInQueue = TaskList.Count;
                if (MaximumInQueue < NumberInQueue)
                    MaximumInQueue = NumberInQueue;
                if (NumberInQueue > 2)                              // If enough waiting, add another task
                {
                    CreateThread();
                }

                if (Task.LogThis)
                    Task.Sender.log?.Debug("Adding Task: " + Task.Describe());

                TaskList.Add(Task);
                WaitForChangeInTasks.Set();
            }
            catch (InvalidOperationException)                       // Exception will occur if another thread has started closing things down
            {
                log.Debug("Invalid Operation");
            }
        }

        /// <summary>
        /// Synchronously perform a Task or linked tasks.  Will block until task is done.
        /// </summary>
        /// <param name="Task"></param>
        public void DoTask(TaskEvent Task)
        {
            AutoResetEvent DoTaskWait = new AutoResetEvent(false);

            var WaitTask = new TaskEvent(this, CommonEvents.WaitForThisTaskToFinish, new WaitForEventArgs(DoTaskWait));
            AddTask(Task.Add(WaitTask));

            while (!TaskList.IsCompleted)
            { 
                if (DoTaskWait.WaitOne(1000))
                    break;
            }
        }

        private void WaitForThisTaskToFinishHandler(IDescribe Sender, GatedEventBase ThisEvent, WaitForEventArgs Args)
        {
            Args.AutoResetEvent.Set();
        }

        private void CallBackHandler(IDescribe Sender, GatedEventBase ThisEvent, CallBackArgs Args)
        {
            Args.CallBackMethod(Args.Parameters);
        }

        private const int WaitingTime = 10000;
        /// <summary>
        /// If this routine is called by HardInit() it may be necessary to terminate threads otherwise, the Event queue should be empty courtesy of WaitUntilDone() and 
        ///         we just have to wait for each thread to complete and then close it down until all threads are gone
        /// </summary>
        public void WaitUntilDone()
        {
            System.Diagnostics.Stopwatch Time = new System.Diagnostics.Stopwatch();

            Time.Start();

            while (Time.ElapsedMilliseconds < WaitingTime)
            {
                for (int i = 0; i < ThreadList.Count; i++)
                {
                    if (!ThreadList[i].IsAlive)
                        WaitingForDone.WaitOne(200);                // Wait for events to process, limit max time waiting for this round
                }
            }

            Time.Stop();

            bool StillAlive = false;
            for (int i = 0; i < ThreadList.Count; i++)
            {
                if (ThreadList[i].IsAlive)
                    StillAlive = true;
            } 

            if (StillAlive)
                log.DebugFormat("EventProcessor still has work to do after waiting time of {0} seconds", WaitingTime);
            else
                log.Debug("Event queue empty");

            // Now that the event queue is empty, let's wait for each processing thread to conclude

            TerminateProcessing();
        }

        /// <summary>
        /// Terminate processing.  Done for queue that should be stopped immediately without waiting for events to complete as WaitUntilDone does
        /// </summary>
        public void TerminateProcessing()
        {
            System.Diagnostics.Stopwatch Time = new System.Diagnostics.Stopwatch();

            AllowToProcess = false;                             // We are discontinuing operations

            TaskList.CompleteAdding();                          // Signal all threads blocked waiting for input to conclude their business

            Time.Start();

            while ((ThreadList.Count > 0) && (Time.ElapsedMilliseconds < WaitingTime))
            {
                try
                {
                    for (int i = 0; i < ThreadList.Count; i++)
                    {
                        Thread t = ThreadList[i];
                        if (t.Join(100))                        // If thread is complete, get rid of it in list
                        {
                            ThreadList.RemoveAt(i);             // Remove each thread when done
                        }
                    }
                }
                
                catch (Exception e)
                {
                    log.Debug("Disposing of TaskList, Exception = e" + e);
                }
            }

            Time.Stop();
        }

        public String Describe(string Preface = "") { return "Processor"; }

        public void Dispose()
        {
            Dispose(true);
        }

        /// <summary>
        /// If this routine is called by HardInit() it may be necessary to terminate threads otherwise, the Event queue should be empty and threads removed courtesy of WaitUntilDone()
        /// </summary>
        /// <param name="Disposing"></param>
        protected virtual void Dispose(bool Disposing)
        {
            if (Disposing)
            {
                if (EventStatsUpdate != null)
                    EventStatsUpdate.Dispose();
                for (int i = 0; i < ThreadList.Count; i++)          // Terminate first so nothing else happens.  Then wait for each thread below.
                {
                    if (ThreadList[i].IsAlive)
                        ThreadList[i].Abort();
                }
                TaskList.Dispose();
            }
        }
    }
}
