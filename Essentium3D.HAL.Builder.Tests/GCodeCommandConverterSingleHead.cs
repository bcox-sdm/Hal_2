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
    public class GCodeCommandConverterSingleHead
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
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode node = new Gnode('M', 1,
                                    new MotionStatus() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(MCommand));
        }

        [TestMethod]
        public void FactorySTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode node = new Gnode('S', 1,
                                    new MotionStatus() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(SCommand));
        }

        [TestMethod]
        public void FactoryTTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode node = new Gnode('T', 1,
                                    new MotionStatus() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(TCommand));
        }


        [TestMethod]
        public void GCommandParse()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode node = new Gnode('G', 1,
                                    new MotionStatus(){},
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result = GNodeCommandConverterFactory.Instance.Create(node,product);
            Assert.IsNotNull(result.Parse());

        }


        [TestMethod]
        public void MCommandParse()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode node = new Gnode('M', 104,
                                    new MotionStatus() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsNotNull(result.Parse());

        }
    }
}
