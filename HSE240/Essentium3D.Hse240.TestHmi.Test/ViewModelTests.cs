using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Moq;
using System;
using Xunit;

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

    }
}
