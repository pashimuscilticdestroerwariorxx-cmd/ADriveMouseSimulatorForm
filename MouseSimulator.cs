using System.Runtime.InteropServices;

namespace ADriveMouseSimulatorForm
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

        /// <summary>
        /// Перемещает курсор в заданные координаты и выполняет щелчок левой кнопкой мыши.
        /// </summary>
        /// <param name="x">Координата X (в пикселях экрана)</param>
        /// <param name="y">Координата Y (в пикселях экрана)</param>
        public static void MoveAndClick(int x, int y)
        {
            // Перемещаем курсор
            SetCursorPos(x, y);
            System.Threading.Thread.Sleep(50);
            //Cursor.Position = new Point(500, 300);

            //bool success = SetCursorPos(x, y);
            //GetCursorPos(out Point currentPos);
            //Console.WriteLine($"SetCursorPos вернул {success}. Текущая позиция: ({currentPos.X}, {currentPos.Y})");


            // Нажимаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            // Отпускаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
        }

        public static void MoveClickAndEnter(int x, int y)
        {
            // Перемещаем курсор
            SetCursorPos(x, y);
            Thread.Sleep(50);

            // Нажимаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            // Отпускаем левую кнопку
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

            Thread.Sleep(300);
            SendKeys.Send("{ENTER}");
        }

        public static void MoveAndClick3(int x, int y)
        {
            // Перемещаем курсор
            SetCursorPos(x, y);
            System.Threading.Thread.Sleep(50);
            //Cursor.Position = new Point(500, 300);

        }


    }
}
