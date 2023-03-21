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
using System.Runtime.CompilerServices;

namespace Essentium3D.Hse240.Test.EventProcessor
{
    public class EventProcessorTest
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
        public void EventProcessorShouldBuild()
        {
            //Arrange 

            //Act 
            var InitEventProcessor = new InitEventProcessor(new List<Type>());

            //Assert
            CommonEvents.Processor.Should().NotBeNull();
        }

    }
}