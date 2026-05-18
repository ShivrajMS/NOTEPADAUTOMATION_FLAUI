using FlaUI.Core;
using FlaUI.UIA3;
using FlaUI.Core.AutomationElements;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace NotepadAutomation.Base
{
    public class BaseTest
    {
        protected Application? app;
        protected UIA3Automation? automation;
        protected Window? window;

        [SetUp]
        public void Setup()
        {
            var process = Process.Start("notepad.exe");

            Thread.Sleep(3000); // wait for Notepad to fully open

            automation = new UIA3Automation();

            var notepadProcess = Process.GetProcessesByName("notepad").FirstOrDefault();

            if (notepadProcess == null)
                throw new Exception("Notepad process not found");

            app = Application.Attach(notepadProcess);

            window = app.GetMainWindow(automation);
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (app != null && !app.HasExited)
                {
                    var mainWindow = app.GetMainWindow(automation!);

                    // Handle "Save changes?" popup
                    var dontSaveBtn = mainWindow.FindFirstDescendant(cf => cf.ByText("Don't Save"));

                    if (dontSaveBtn != null)
                    {
                        dontSaveBtn.AsButton().Invoke();
                    }
                    else
                    {
                        app.Close();
                    }
                }
            }
            catch
            {
                // ignore cleanup errors
            }

            automation?.Dispose();
        }
    }
}