using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace FPCrypt.Tests
{
    [TestClass()]
    public class ArduinoComTests
    {
        [TestMethod()]
        public void TestReadRFID()
        {
            string uid = ArduinoCom.readFingerPrint();
            Assert.IsNotNull(uid, "El UID leído no puede ser nulo");
            Console.WriteLine($"UID leído: {uid}");
        }

        [TestMethod()]
        public void TestDeleteRFID()
        {
            string uid = "12AB34CD"; // Usa un UID de prueba real que tenga un archivo
            string path = Path.Combine("C:\\FPCryptData", uid + ".enc");
            File.WriteAllText(path, "datos simulados");

            Assert.IsTrue(File.Exists(path), "El archivo de prueba debería existir antes de eliminarlo");

            ArduinoCom.deleteRFID(uid);

            Assert.IsFalse(File.Exists(path), "El archivo debería eliminarse");
        }

        [TestMethod()]
        public void TestFullFlowAutoDelete()
        {
            string uid = ArduinoCom.readFingerPrint();
            string path = Path.Combine("C:\\FPCryptData", uid + ".enc");

            File.WriteAllText(path, "datos simulados");
            Assert.IsTrue(File.Exists(path));

            ArduinoCom.autoDeleteIfRFIDExists();

            Assert.IsFalse(File.Exists(path));
        }
    }
}
