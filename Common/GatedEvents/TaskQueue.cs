using MathNet.Numerics.Optimization.TrustRegion;
using System.Collections.Generic;
using System.Threading;

namespace Common.GatedEvents
{
    internal class TaskQueue
    {
        public int Count = 0;                                       // Count of items in the queue
        private Node Head;                                          // Pointer to head of queue.  Note this will always point to a null node
                                                                    // Also used as a lock object for thread safety in modifying queue
        private Node Tail;                                          // Pointer to last node in queue.  Tail == Head for an empty queue.

        private Stack<AutoResetEvent> WaitingThreadList = new Stack<AutoResetEvent>();
        public int WaitingThreads { get { return WaitingThreadList.Count; } }

        public bool Terminating = false;

        public TaskQueue()
        {
            Head = Tail = new Node() { Task = null, Next = null };  // Always keep a null node at the head to make pointer operations easier
        }

        public void StartProcessing()
        {
            lock(Head)
            {
                Node n = Head.Next;
                while (n != null)
                {
                    n.Task.Stopwatch.Restart();
                    n = n.Next;
                }
            }
        }

        /// <summary>
        /// Return the next task to process
        /// 
        /// Will block if there is no task that can be processed at this time
        /// If TerminateProcessing() is called, it will return a null value
        /// </summary>
        /// <param name="WaitEvent">Autoreset event associated with processing thread</param>
        /// <returns>Task to process</returns>
        public TaskEventBase GetNext(AutoResetEvent WaitEvent)
        {
            while (!Terminating)
            {
                lock (Head)
                {
                    Node PrevNode = Head;
                    Node n = Head.Next;
                    while (n != null)
                    {
                        if (n.Task.CanProcess())
                        {
                            Delete(PrevNode, n);
                            return n.Task;
                        }
                        PrevNode = n;
                        n = n.Next;
                    }
                    WaitEvent.Reset();
                    WaitingThreadList.Push(WaitEvent);
                }
                WaitEvent.WaitOne();
            }

            return null;
        }

        /// <summary>
        /// Add a task at the end of the queue
        /// </summary>
        /// <param name="task"></param>
        /// <returns>true if no free threads</returns>
        public bool Add(TaskEventBase task)
        {
            if (!Terminating)
            {
                lock (Head)
                {
                    Tail.Next = new Node() { Task = task, Next = null };
                    Tail = Tail.Next;
                    Count++;
                    if (WaitingThreadList.Count > 0)
                    {
                        WaitingThreadList.Pop().Set();
                    }
                    else
                    {
                        Logger.WriteDebug($"Add, EventProcessor has no free threads, Queue: {Count}");
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Add a task to teh front of the queue
        /// </summary>
        /// <param name="task"></param>
        /// <returns>true if no free threads</returns>
        public bool AddToFront(TaskEventBase task)
        {
            if (!Terminating)
            {
                lock (Head)
                {
                    Head.Next = new Node() { Task = task, Next = Head.Next };
                    if (Head == Tail)
                        Tail = Head.Next;
                    Count++;
                    if (WaitingThreadList.Count > 0)
                    {
                        WaitingThreadList.Pop().Set();
                    }
                    else
                    {
                        Logger.WriteDebug("AddToFront, EventProcessor has no free threads");
                        return true;
                    }
                }
            }
            return false;
        }

        public void TerminateProcessing()
        {
            Terminating = true;
            lock (Head)
            {
                while (WaitingThreadList.Count > 0)
                    WaitingThreadList.Pop().Set();
            }
        }

        /// <summary>
        /// Delete a queue node
        /// 
        /// Note that this method is an internal method and is not thread safe unless called from within a Lock(Head) block
        /// 
        /// </summary>
        /// <param name="PreviousNode"></param>
        /// <param name="NodeToDelete"></param>
        private void Delete(Node PreviousNode, Node NodeToDelete)
        {
            PreviousNode.Next = NodeToDelete.Next;
            if (Tail == NodeToDelete)
            {
                Tail = PreviousNode;
            }
            Count--;
        }

        public void Dispose()
        {
            TerminateProcessing();                                  // Should have already been called, but just in case....

            lock (Head)
            {
                while (Head != null)                                // Delete all elements in queue
                {
                    var n = Head.Next;
                    Head.Next = null;
                    Count--;
                    Head = n;
                }
                Tail = null;
            }
        }
    }

    internal class Node
    {
        public TaskEventBase Task;
        public Node Next;
    }
}
