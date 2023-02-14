using Essentium3D.Hse240.TestHMI.Models;
using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Moq;
using Xunit;

namespace Essentium3D.Hse240.Test.TestHMI
{
    public class ModelsTests
    {

        [Fact]
        public void ShouldCreateHse240gRPCModel()
        {
            //Arrange 

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = new Hse240gRPC();

            //Assert
            obj1.Should().NotBeNull();

        }

    }
}
