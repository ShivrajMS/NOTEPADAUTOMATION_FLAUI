using NUnit.Framework;
using NotepadAutomation.Base;
using NotepadAutomation.Pages;
using System.IO;

namespace NotepadAutomation.Tests
{
    [TestFixture]
    public class NotepadTest : BaseTest
    {
        [Test]
        public void SaveFileTest()
        {
            var notepad = new NotepadPage(window!);

            string folderPath = @"C:\Temp";
            string filePath = @"C:\Temp\testfile.txt";

            // Ensure folder exists
            Directory.CreateDirectory(folderPath);

            // Steps
            notepad.ClearText();
            notepad.EnterText("Hello from FlaUI");
            notepad.SaveFile(filePath);

            // Validation
            Assert.That(File.Exists(filePath), Is.True);
        }
    }
}