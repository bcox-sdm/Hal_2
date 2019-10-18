using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Essentium.Converter;
using Essentium.Control;
using System.Numerics;

namespace Essentium
{
    namespace UnitTests
    {
        [TestClass]
        public class UnitTests
        {
            [TestMethod]
            public void parserG1()
            {
                // arrange
                GcodeParser parser = new GcodeParser();
                //act
                parser.Parse($"   G 1 X -10 Y .10 F 2E3 Z; Este es un comentario");
                int actualCode = parser.CodeNum;
                char actualCommand = parser.CommandLetter;

                // assert
                Assert.AreEqual(1, actualCode);
                Assert.AreEqual('G', actualCommand);
                Assert.IsTrue(parser.SeenAny());
                Assert.IsTrue(parser.SeenAxis());
                Assert.IsFalse(parser.Seen('E'));
                Assert.IsTrue(parser.SeenVal('X'));
                Assert.IsTrue(parser.HasValue);
                Assert.AreEqual(-10, parser.Value);
                Assert.IsTrue(parser.SeenVal('Y'));
                Assert.IsTrue(parser.HasValue);
                Assert.AreEqual(.1f, parser.Value);
                Assert.IsTrue(parser.SeenVal('F'));
                Assert.IsTrue(parser.HasValue);
                Assert.AreEqual(2000f, parser.Value);
                Assert.IsTrue(parser.Seen('Z'));
                Assert.IsFalse(parser.HasValue);
            }

            [TestMethod]
            public void BedLevelTests()
            {
                // arrange
                HSE_Master master = new HSE_Master(AAControllerType.Ci_Master, 101);
                HSE_Slave slave = new HSE_Slave(AAControllerType.Ci_Master, 102);
                float shim = 0.35f;
                Vector2 p1 = new Vector2(50, 50);
                Vector2 p2 = new Vector2(200, 300);
                Vector2 p3 = new Vector2(300, 50);
                Vector2 home = new Vector2(0, 0); //Values come from solidworks
                float safeDistance = 20;
                BedLeveler bedLeveler = new BedLeveler(shim, p1, p2, p3, home, safeDistance, master, slave);

                master.Z.SetPosition(0);
                slave.Z2_Offset = 0;
                slave.Z3_Offset = 0;


                bedLeveler.P1_Z = 1;
                bedLeveler.P2_Z = -1;
                bedLeveler.P3_Z = 8.72f;
                bedLeveler.Shim = 0.35f;

                bedLeveler.CalculateBedLevel();
                bedLeveler.AdjustBedLevel();

                Console.WriteLine($"{master.Z.Pos}, {slave.Z2_Offset}, {slave.Z3_Offset}");



            }
        }

    }


}
