using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using Essentium3D.Hse240.Services;
using Moq;
using Model_gRPC_Event_Bridge;
using FluentAssertions;
using Common.Events;
using CommonApp;
using Common.GatedEvents;

namespace Essentium3D.Hse240.Test.EventProcessor
{
    public class EventProcessorTest: IDescribe
    {
        [Fact]
        public void InitEventProcessorShouldBuild()
        {
            //Arrange 

            //Act 
            var InitEventProcessor = new InitEventProcessor(new List<Type>());

            //Assert
            InitEventProcessor.Should().NotBeNull();
        }

        [Fact]
        public void EventProcessorShouldBuild()
        {
            //Arrange 

            //Act 
            var InitEventProcessor = new InitEventProcessor(new List<Type>());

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
            var InitEventProcessor = new InitEventProcessor(new List<Type>() {typeof(EventProcessorTest)});

            //Assert
            TestBoolEvent.Should().NotBeNull();
            TestIntEvent.Should().NotBeNull();
        }

        [Fact]
        public void EventsShouldNotProcess()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);
            var InitEventProcessor = new InitEventProcessor(new List<Type>());
            TestEventDispatchEvent.Event += TestEventDispatchEventHandler;

            //Act 
            CommonEvents.Processor.AddTask(new TaskEvent(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent)));

            //Assert
            Assert.False(WaitForEvent.WaitOne(100));                 // Wait with timeout for event to return
        }

        [Fact]
        public void EventsShouldProcess()
        {
            //Arrange 
            GatedEventWithArgs<WaitForEventArgs> TestEventDispatchEvent = new GatedEventWithArgs<WaitForEventArgs>("WaitForEvent");
            AutoResetEvent WaitForEvent = new AutoResetEvent(false);
            var InitEventProcessor = new InitEventProcessor(new List<Type>());
            TestEventDispatchEvent.Event += TestEventDispatchEventHandler;

            //Act
            CommonEvents.Processor.StartEventProcessing(null);
            CommonEvents.Processor.AddTask(new TaskEvent(this, TestEventDispatchEvent, new WaitForEventArgs(WaitForEvent)));

            //Assert
            Assert.True(WaitForEvent.WaitOne(100));                 // Wait with timeout for event to return
        }

        private void TestEventDispatchEventHandler(IDescribe Sender, GatedEventBase Event, WaitForEventArgs Args)
        {
            Args.AutoResetEvent.Set();
        }

        #region IDescribe
        public log4net.ILog log { get { return CommonEvents.log; } }

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface} AgitoToolhead"; }

        #endregion

    }
}