using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;

namespace Essentium3D.Hse240.Test.TestHMI
{
    public class ViewModelTests
    {

        [StaFact]
        public void ShouldCreateMainViewModel()
        {
            //Arrange 

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = new MainViewModel();

            //Assert
            obj1.Should().NotBeNull();

        }

        [StaFact]
        public void ShouldCreateMenuItem()
        {
            //Arrange 

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = new MenuItem();

            //Assert
            obj1.Should().NotBeNull();

        }



        [StaFact]
        public async Task ShouldConnectToStateStreamAsync()
        {
            //Arrange 
            var mockClient = new Mock<StartupPrinterServiceClient>();


            var asyncStreamReader = new Mock<IAsyncStreamReader<StatusTransicion>>();
            

            var l = new List<StatusTransicion>
            {
                new StatusTransicion{ CurrentStatus=1},
                new StatusTransicion{ CurrentStatus=3}
            };

            var enumerator = l.GetEnumerator();

            asyncStreamReader.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).ReturnsAsync(() => enumerator.MoveNext());
            asyncStreamReader.Setup(x => x.Current).Returns(() => enumerator.Current);

            var fakeCall = TestCalls.AsyncServerStreamingCall<StatusTransicion>(asyncStreamReader.Object, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockClient.Setup(m => m.StateChange(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);
            MainViewModel mainViewModel = new MainViewModel(mockClient.Object);
            //Act 
            await mainViewModel.ProcessStatus();

            //Assert
            mainViewModel.Status.Should().Be("Connecting ...");
        }

    }
}
