using System.Runtime.InteropServices;

namespace ADriveMouseSimulatorForm.App.BL
{
    public class MouseSimulator
    {
        // Импорт функции SetCursorPos из user32.dll
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        // Импорт функции mouse_event из user32.dll
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        // Константы для mouse_event
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out Point lpPoint);

        public static void Move(int x, int y)
        {
            SetCursorPos(x, y);
            Thread.Sleep(50);
        }

        public static void MoveAndClick(int x, int y)
        {
            MouseSimulator.SetCursorPos(x, y);

            // Нажимаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            // Отпускаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
        }

        public static void MoveClickAndEnter(int x, int y)
        {
            MouseSimulator.SetCursorPos(x, y);

            // Нажимаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            // Отпускаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

            Thread.Sleep(300);
            SendKeys.Send("{ENTER}");
        }

 


    }
}
