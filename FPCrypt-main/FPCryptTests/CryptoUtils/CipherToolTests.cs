﻿using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using cryptoUtils; // <--- Línea agregada

namespace FPCrypt.cryptoUtils.Tests
{
    [TestClass()]
    public class CipherToolTests
    {
        private CipherTool cipherTool;
        private string password, fileName, emptyFileName, plainText, newFileName, path;
        private Exception expectedException;

        [TestInitialize]
        public void Setup()
        {
            cipherTool = CipherTool.GetInstance();
            password = "WonderFul password m8";
            path = "../../../CryptoUtils/";
            fileName = path + "DummyFile.txt";
            newFileName = path + "DummyFile.fpc";
            emptyFileName = path + "EmptyFile.txt";
            plainText = null;
            expectedException = null;
        }

        [TestMethod()]
        public void EncryptFileTestCorrectFile()
        {
            plainText = File.ReadAllText(fileName);
            cipherTool.EncryptFile(fileName, password);
            string cipherText = File.ReadAllText(newFileName);
            Assert.IsNotNull(plainText);
            Assert.IsNotNull(cipherText);
            Assert.AreNotEqual(plainText, cipherText);
            cipherTool.DecryptFile(newFileName, password);
        }

        [TestMethod()]
        public void EncryptFileTestIncorrectFile()
        {
            fileName = "NonExistingFile.notexists";
            try
            {
                cipherTool.EncryptFile(fileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("File: '" + fileName + "' not found", expectedException.Message);
        }

        [TestMethod()]
        public void EncryptFileTestCipherFile()
        {
            cipherTool.EncryptFile(fileName, password);
            try
            {
                cipherTool.EncryptFile(newFileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            cipherTool.DecryptFile(newFileName, password);
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("File is already cipher", expectedException.Message);
        }

        [TestMethod()]
        public void EncryptFileTestNullFile()
        {
            fileName = null;
            try
            {
                cipherTool.EncryptFile(fileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("Value cannot be null. (Parameter 'File name')", expectedException.Message);
        }

        [TestMethod()]
        public void EncryptFileTestEmptyFile()
        {
            try
            {
                cipherTool.EncryptFile(emptyFileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("File cannot be empty", expectedException.Message);
        }

        [TestMethod()]
        public void EncryptFileTestNullPassword()
        {
            try
            {
                cipherTool.EncryptFile(fileName, null);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("Value cannot be null. (Parameter 'Fingerprint')", expectedException.Message);
        }

        [TestMethod()]
        public void DecryptFileTestCorrectFile()
        {
            plainText = File.ReadAllText(fileName);
            cipherTool.EncryptFile(fileName, password);
            string cipherText = File.ReadAllText(newFileName);
            cipherTool.DecryptFile(newFileName, password);
            string plainText2 = File.ReadAllText(fileName);
            Assert.AreEqual(plainText, plainText2);
        }

        [TestMethod()]
        public void DecryptFileTestIncorrectFile()
        {
            try
            {
                cipherTool.DecryptFile(fileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("File cannot be decrypted, beacuse it hasn't been encrypted", expectedException.Message);
        }

        [TestMethod()]
        public void DecryptFileTestIncorrectPassword()
        {
            cipherTool.EncryptFile(fileName, password);
            try
            {
                cipherTool.DecryptFile(newFileName, "Non valid password");
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            cipherTool.DecryptFile(newFileName, password);
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("Fingerprints do not match", expectedException.Message);
        }

        [TestMethod()]
        public void DecryptFileTestDecryptedFile()
        {
            cipherTool.EncryptFile(fileName, password);
            cipherTool.DecryptFile(newFileName, password);
            try
            {
                cipherTool.DecryptFile(fileName, password);
            }
            catch (Exception ex)
            {
                expectedException = ex;
            }
            Assert.IsNotNull(expectedException);
            Assert.AreEqual("File cannot be decrypted, beacuse it hasn't been encrypted", expectedException.Message);
        }

        [TestMethod()]
        public void DecryptFileTestDecryptedTwoTimesFile()
        {
            string originalText = File.ReadAllText(fileName);
            cipherTool.EncryptFile(fileName, password);
            string oneTimeCipheredText = File.ReadAllText(newFileName);
            cipherTool.DecryptFile(newFileName, password);
            string originalText2 = File.ReadAllText(fileName);
            cipherTool.EncryptFile(fileName, password);
            string secondTimeCipheredText = File.ReadAllText(newFileName);
            cipherTool.DecryptFile(newFileName, password);
            string originalText3 = File.ReadAllText(fileName);
            Assert.AreEqual(originalText, originalText2, originalText3);
            Assert.AreNotEqual(oneTimeCipheredText, secondTimeCipheredText);
        }

        [TestMethod()]
        public void NoExtensionFileTest()
        {
            string noExtensionFileName = path + "file";
            string noExtensionFileNameEncrypted = path + "file.fpc";
            plainText = File.ReadAllText(noExtensionFileName);
            cipherTool.EncryptFile(noExtensionFileName, password);
            string cipherText = File.ReadAllText(noExtensionFileNameEncrypted);
            cipherTool.DecryptFile(noExtensionFileNameEncrypted, password);
            string plainText2 = File.ReadAllText(noExtensionFileName);
            Assert.AreEqual(plainText, plainText2);
            Assert.AreNotEqual(plainText2, cipherText);
        }

        [TestMethod()]
        public void SerializeTest()
        {
            cipherTool.EncryptFile(fileName, password);
            CipherTool cipherTool2 = CipherTool.GetInstance();
            cipherTool2.DecryptFile(newFileName, password);
            CipherTool cipherTool3 = CipherTool.GetInstance();
            cipherTool3.EncryptFile(fileName, password);
            cipherTool3.DecryptFile(newFileName, password);
        }
    }
}
