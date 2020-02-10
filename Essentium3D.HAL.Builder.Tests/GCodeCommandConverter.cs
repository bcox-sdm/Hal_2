using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Essentium.Converter;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand; 

namespace Essentium3D.HAL.Builder.Tests
{
    [TestClass]
    public class GCodeCommandConverter
    {
        [TestMethod]
        public void FactoryGTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>() ;
            Gnode node = new Gnode('G', 1,
                                    new MotionStatus() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result  =  GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(GCommand));

        }

        [TestMethod]
        public void FactoryMTest()
        {
        }

        [TestMethod]
        public void FactorySTest()
        {
        }

        [TestMethod]
        public void FactoryTTest()
        {
        }
    }
}
