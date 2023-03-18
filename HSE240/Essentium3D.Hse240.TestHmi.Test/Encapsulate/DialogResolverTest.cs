using Essentium3D.Hse240.TestHMI.Encapsulate;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Xunit;

namespace Essentium3D.Hse240.TestHmi.Test.Encapsulate
{
    public class DialogResolverTest
    {
        private readonly ResourceDictionary _resourceDictionary;
       
        public DialogResolverTest() {

            _resourceDictionary = new ResourceDictionary();


        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            DialogResolver obj;

            //Act 
            obj = new DialogResolver(_resourceDictionary, 15);

            //Assert
            obj.Should().NotBeNull();

        }


        [StaFact]
        public void Resolve_ShouldGetObject()
        {
            //Arrange 
            DialogResolver obj;
            UserControl expectedResult = new UserControl() { Name = "Test" };
            _resourceDictionary.Add("Test", expectedResult);
            obj = new DialogResolver(_resourceDictionary, 15);

            //Act 
            var result = obj.Resolve("Test");

            //Assert
            result.Should().Be(expectedResult);

        }

        [StaFact]
        public void Resolve_ShouldGetEmptyUsercontrolIfDontExistTheElementOnTheCollection()
        {
            //Arrange 
            DialogResolver obj;
            UserControl expectedResult = new UserControl() { Name = "Test" };
            _resourceDictionary.Add("Test", expectedResult);
            obj = new DialogResolver(_resourceDictionary, 15);

            //Act 
            var result = obj.Resolve("Test1");

            //Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(string.Empty);
        }
    }
}
