using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using System.Linq;
using System.Threading;

namespace NotepadAutomation.Pages
{
    public class NotepadPage
    {
        private readonly Window _window;

        public NotepadPage(Window window)
        {
            _window = window;
        }

        public void ClearText()
        {
            var editor = _window.FindFirstDescendant(cf => cf.ByControlType(ControlType.Edit))
                      ?? _window.FindFirstDescendant(cf => cf.ByControlType(ControlType.Document));

            editor!.AsTextBox().Text = "";
        }

        public void EnterText(string text)
        {
            var editor = _window.FindFirstDescendant(cf => cf.ByControlType(ControlType.Edit))
                      ?? _window.FindFirstDescendant(cf => cf.ByControlType(ControlType.Document));

            editor!.AsTextBox().Enter(text);
        }

        public void SaveFile(string filePath)
        {
            // Press Ctrl + S
            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.CONTROL);
            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_S);
            Keyboard.Release(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_S);
            Keyboard.Release(FlaUI.Core.WindowsAPI.VirtualKeyShort.CONTROL);

            Thread.Sleep(2000);

            var saveWindow = _window.ModalWindows.FirstOrDefault();
            if (saveWindow == null) return;

            var fileNameBox = saveWindow.FindFirstDescendant(cf => cf.ByAutomationId("1001"));
            fileNameBox!.AsTextBox().Enter(filePath);

            var saveBtn = saveWindow.FindFirstDescendant(cf => cf.ByText("Save"));
            saveBtn!.AsButton().Invoke();

            // overwrite if exists
            Thread.Sleep(1000);
            var confirm = saveWindow.FindFirstDescendant(cf => cf.ByText("Yes"));
            if (confirm != null)
            {
                confirm.AsButton().Invoke();
            }
        }
    }
}