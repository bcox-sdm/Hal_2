using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Services;
using FluentAssertions;
using Moq;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Error
{
    public class EssentiumHSE240ExceptionTest
    {
        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = new EssentiumHSE240Exception(99999);

            //Assert
            obj.Should().NotBeNull();
            obj.Message.Should().Be("Unknown Error");
        }
    }
}
