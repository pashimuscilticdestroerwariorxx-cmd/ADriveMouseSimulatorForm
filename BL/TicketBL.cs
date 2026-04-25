using ADriveMouseSimulatorForm.App.Models;

namespace ADriveMouseSimulatorForm.BL
{
    public class TicketBL
    {
        public int CounterTicket { get; set; } = 0;

        private List<Theme> themes = new List<Theme>
        {
            new Theme { Number = 1, TicketCount = 44 },
            new Theme { Number = 2, TicketCount = 49 },
            new Theme { Number = 3, TicketCount = 29 },
            new Theme { Number = 4, TicketCount = 54 },
            new Theme { Number = 5, TicketCount = 47 },
            new Theme { Number = 6, TicketCount = 19 },
            new Theme { Number = 7, TicketCount = 16 }
        };

        private const int StartX = 448;
        private const int StartY = 142;
        private const int StepX = 56;
        private const int StepY = 58;
        private const int TicketsPerRow = 26;

        private static Dictionary<int, Queue<int>> _lastTickets = new Dictionary<int, Queue<int>>();

        public static int GetRandomTicket(int ticketCount, int themeNumber)
        {
            if (!_lastTickets.ContainsKey(themeNumber))
                _lastTickets[themeNumber] = new Queue<int>();

            var history = _lastTickets[themeNumber];
            Random rand = new Random();

            int maxAttempts = 100;
            int ticketNumber;
            do
            {
                ticketNumber = rand.Next(1, ticketCount + 1);
                maxAttempts--;
                if (maxAttempts == 0) break;
            } while (history.Contains(ticketNumber));

            history.Enqueue(ticketNumber);
            if (history.Count > 5)
                history.Dequeue();

            return ticketNumber;
        }

        public (int x, int y) GetXY(int ticketNumber)
        {
            int row = (ticketNumber - 1) / TicketsPerRow;
            int col = (ticketNumber - 1) % TicketsPerRow;
            int x = StartX + col * StepX;
            int y = StartY + row * StepY;

            return (x, y);
        }

        public int GetTicketNumber(int themeNumber)
        {
            CounterTicket++;
            Theme selectedTheme = themes[themeNumber - 1];
            int ticketCount = selectedTheme.TicketCount;

            Random rand = new Random();
            return GetRandomTicket(ticketCount, themeNumber);
        }

        private static Queue<int> _lastThemes = new Queue<int>();

        public int GetTicketNumberFromRange(int fromTheme, int toTheme)
        {
            // Получаем список доступных тем (все темы в диапазоне, исключая последние N)
            var availableThemes = Enumerable.Range(fromTheme, toTheme - fromTheme + 1)
                                            .Except(_lastThemes)
                                            .ToList();

            // Если нет доступных тем (например, все темы из диапазона были в истории), используем все темы диапазона
            if (availableThemes.Count == 0)
            {
                availableThemes = Enumerable.Range(fromTheme, toTheme - fromTheme + 1).ToList();
                _lastThemes.Clear(); // опционально: очищаем историю, чтобы продолжить
            }

            Random rand = new Random();
            int themeNumber = availableThemes[rand.Next(availableThemes.Count)];

            // Добавляем выбранную тему в историю
            _lastThemes.Enqueue(themeNumber);
            if (_lastThemes.Count > 1) // храним последние 5 тем (можно вынести в константу)
                _lastThemes.Dequeue();

            return GetTicketNumber(themeNumber);
        }

    }
}
