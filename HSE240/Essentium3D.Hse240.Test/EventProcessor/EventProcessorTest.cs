using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using Essentium3D.Hse240.Services;
using Moq;
using FluentAssertions;
using Common.Events;
using Common.GatedEvents;
using System.ComponentModel;

namespace Essentium3D.Hse240.Test.EventProcessor
{
    public class EventProcessorTest: BaseArgs, IDescribe
    {
        [Fact]
        public void InitEventProcessorShouldBuild()
        {
            //Arrange 

            //Act 
            var InitEventProcessor = new InitEventProcessor("Test", new List<Type>());

            //Assert
            InitEventProcessor.Should().NotBeNull();
        }

        [Fact]
        public void TaskEventOnlyOneEventInstanceAtATime()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent1");
            GatedEventWithArgs<BoolArgs> TestEvent = new GatedEventWithArgs<BoolArgs>("TestEvent");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);

            //Act
            var task = new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent));

            //Assert
            Assert.True(task.CanProcess());                    // Should be available to process right now
            Assert.False(task.CanProcess());                   // Should no longer be available to process since one is already processing
            task.EndProcessing();
            Assert.True(task.CanProcess());                    // Should now be available again
        }

        [Fact]
        public void TaskEventProcessFunctionShouldDispatchEvent()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent2");
            var initEventProcessor = new InitEventProcessor("Test", new List<Type>());

            AutoResetEvent WaitForEvent = new AutoResetEvent(false);
            GatedEventBase.Subscribe(TestEventDispatchEvent, TestEventDispatchEventHandler);

            //Act
            var task = new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent), null, false);
            task.Process();

            //Assert
            Assert.True(WaitForEvent.WaitOne(100));                 // Wait with timeout for event to return
        }

        [Fact]
        public void TaskEventProcessFunctionGate()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent3");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);

            var initEventProcessor = new InitEventProcessor("Test", new List<Type>());

            GatedEventBase.Subscribe(TestEventDispatchEvent, TestEventDispatchEventHandler);
            TestEventDispatchEvent.RegisterEventGate(this, TestEventDispatchGateHandler);

            //Act
            var task = new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent), null, false);
            Task.Run(() => task.Process());                         // Must run in separate task because this is a blocking method and won't return until event processing is done

            //Assert
            Assert.False(WaitForEvent.WaitOne(200));                // Should timeout since gate is closed at start

            TestEventDispatchEvent.ReleaseEvent(this);              

            Assert.True(WaitForEvent.WaitOne(200));                 // This should process normally since gate is now open
        }

        [Fact]
        public void EventProcessorShouldBuild()
        {
            //Arrange 

            //Act 
            var InitEventProcessor = new InitEventProcessor("Test", new List<Type>());

            //Assert
            CommonEvents.Processor.Should().NotBeNull();
        }

        public static GatedEventWithArgs<BoolArgs> TestBoolEvent;   // Used in unit test(s) below
        public static GatedEventWithArgs<IntArgs>  TestIntEvent;    // Used in unit test(s) below
        [Fact]
        public void EventsShouldInitialize()
        {
            //Arrange 

            //Act 
            CommonEvents.InitializeEvents(typeof(EventProcessorTest));

            //Assert
            TestBoolEvent.Should().NotBeNull();
            TestIntEvent.Should().NotBeNull();
        }

        [Fact]
        public void EventsShouldNotProcessUntilStarted()
        {
            //Arrange 
            CommonEvents.WaitForThisTaskToFinish = new GatedEventWithArgs<WaitForEventArgs>("Test1");
            CommonEvents.CallBack = new GatedEventWithArgs<CallBackArgs>("Test2");
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent4");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);
            var ThisEventEventProcessor = new Common.GatedEvents.EventProcessor() { MaxNumberOfThreads = 15 };
            GatedEventBase.Subscribe(TestEventDispatchEvent, TestEventDispatchEventHandler);

            //Act 
            ThisEventEventProcessor.AddTask(new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent)));

            //Assert
            Assert.False(WaitForEvent.WaitOne(100));                // Should Timeout since event processing isn't started yet

            ThisEventEventProcessor.StartEventProcessing(null);

            //Assert
            Assert.True(WaitForEvent.WaitOne(100));                 // Should process event now
        }

        [Fact]
        public void TestLinkedTasks()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent1 = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent5");
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent2 = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent6");
            AutoResetEvent WaitForEvent1 = new AutoResetEvent(false);
            AutoResetEvent WaitForEvent2 = new AutoResetEvent(false);

            var ThisEventEventProcessor = new Common.GatedEvents.EventProcessor() { MaxNumberOfThreads = 15 };

            GatedEventBase.Subscribe(TestEventDispatchEvent1, TestEventDispatchEventHandler);
            GatedEventBase.Subscribe(TestEventDispatchEvent2, TestEventDispatchEventHandler);

            //Act
            ThisEventEventProcessor.AddTask(new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent1, new WaitForEventArgs(WaitForEvent1), 
                                           new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent2, new WaitForEventArgs(WaitForEvent2))));
            // Always execute second event
            ThisEventEventProcessor.StartEventProcessing(null);

            //Assert
            Assert.True(WaitForEvent1.WaitOne(100));                // Should not timeout since first event executes immediately

            Assert.True(WaitForEvent2.WaitOne(100));                // Should not timeout since second event executes immediately
        }

        [Fact]
        public void TestCancelEventAndThenDoAlwaysExecuteTask()
        {
            //Arrange 
            GatedEvent EventToCancel = new GatedEvent("EventToCancel1");
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent7");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);

            var ThisEventEventProcessor = new Common.GatedEvents.EventProcessor() { MaxNumberOfThreads = 15 };

            GatedEventBase.Subscribe(TestEventDispatchEvent, TestEventDispatchEventHandler);
            EventToCancel.RegisterEventGate(this, NullHandler);     // Gate first event (see below) so we can have time to cancel it

            //Act
            ThisEventEventProcessor.AddTask(new TaskEvent<BaseArgs>(this, EventToCancel, null,
                                           new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent), null, true)));
                                                                    // Always execute second event
            ThisEventEventProcessor.StartEventProcessing(null);

            //Assert
            Assert.False(WaitForEvent.WaitOne(500));                // Should timeout since gate is closed at start

            EventToCancel.CancelEvent(this, null);

            Assert.True(WaitForEvent.WaitOne(500));                 // This should process normally since first task was cancelled and we checked "AlwaysProcess"
        }

        [Fact]
        public void TestCancelEventAndThenDoNotExecuteTask()
        {
            //Arrange 
            GatedEvent EventToCancel = new GatedEvent("EventToCancel2");
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent8");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);

            var ThisEventEventProcessor = new Common.GatedEvents.EventProcessor() { MaxNumberOfThreads = 15 };

            GatedEventBase.Subscribe(TestEventDispatchEvent, TestEventDispatchEventHandler);
            EventToCancel.RegisterEventGate(this, NullHandler);     // Gate first event (see below) so we can have time to cancel it

            //Act
            ThisEventEventProcessor.AddTask(new TaskEvent<BaseArgs>(this, EventToCancel, null,
                                           new TaskEvent<WaitForEventArgs>(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent), null, false)));
                                                                    // Always execute second event
            ThisEventEventProcessor.StartEventProcessing(null);

            //Assert
            Assert.False(WaitForEvent.WaitOne(100));                // Should timeout since gate is closed at start

            EventToCancel.CancelEvent(this, null);

            Assert.False(WaitForEvent.WaitOne(100));                 // This should process normally since first task was cancelled and we checked "AlwaysProcess"
        }

        [Flags]
        enum testEnumValuesFlags
        {
            [Description("Bit Number 0")]
            Bit0 = 1,
            [Description("Bit Number 1")]
            Bit1 = 2,
            [Description("Bit Number 2")]
            Bit2 = 4
        };

        enum testEnumValues
        {
            [Description("Zero")]
            Value0 = 1,
            Value1 = 2,
            [Description("Two")]
            Value2 = 3
        };

        [Fact]
        public void TestEnumWithInt2String2()
        {
            testEnumValues testEnum = testEnumValues.Value0;
            var args = new Int2String2Args(testEnum);
            Assert.Equal("Zero", args.S2);

            testEnum = testEnumValues.Value1;
            args = new Int2String2Args(testEnum);
            Assert.Equal("", args.S2);

            testEnum = testEnumValues.Value2;
            args = new Int2String2Args(testEnum);
            Assert.Equal("Two", args.S2);
        }

        [Fact]
        public void TestFlagEnumWithInt2String2()
        {
            testEnumValuesFlags testEnum = testEnumValuesFlags.Bit0;
            var args = new Int2String2Args(testEnum);
            Assert.Equal("Bit Number 0", args.S2);

            testEnum |= testEnumValuesFlags.Bit2;
            args = new Int2String2Args(testEnum);
            Assert.Equal("Bit Number 0, Bit Number 2", args.S2);

            args = new Int2String2Args((testEnumValuesFlags)0x8);   // Undefined value in enum
            Assert.Equal("", args.S2);
        }

        private void NullHandler(IDescribe Sender, GatedEventBase Event, BaseArgs Args)
        {
            Thread.Sleep(10);
            // do nothing.  If used as a gate handler in test, release or cancel gate in unit test. Can also be a do-nothing event handler.
        }

        private void TestEventDispatchEventHandler(IDescribe Sender, GatedEventBase Event, WaitForEventArgs Args)
        {
            Args.AutoResetEvent.Set();
        }

        private void TestEventDispatchGateHandler(IDescribe Sender, GatedEventBase Event, WaitForEventArgs Args)
        {
            // do nothing.  Release gate in unit test
        }

        #region IDescribe

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface} EventProcessorTest"; }

        #endregion

    }
}