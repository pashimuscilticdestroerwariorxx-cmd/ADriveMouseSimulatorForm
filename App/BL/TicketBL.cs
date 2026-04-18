using ADriveMouseSimulatorForm.App.Models;

namespace ADriveMouseSimulatorForm.App.BL
{
    public class TicketBL
    {
        //private  Queue<int> _lastThemes = new Queue<int>();

        private List<int> _lastListThemes = new List<int>();
        private int _lastTheme { get; set; } = 1;


        private int _limitHistoryTicket { get; set; } = 5;

        public int CounterTicket { get; set; } = 0;

        private  Dictionary<int, Queue<int>> _lastTickets = new Dictionary<int, Queue<int>>();
      
        private List<Theme> _listThemes = new List<Theme>
        {
            new Theme { Number = 1, TicketCount = 44 },
            new Theme { Number = 2, TicketCount = 49 },
            new Theme { Number = 3, TicketCount = 29 },
            new Theme { Number = 4, TicketCount = 54 },
            new Theme { Number = 5, TicketCount = 47 },
            new Theme { Number = 6, TicketCount = 19 },
            new Theme { Number = 7, TicketCount = 16 }
        };
         

        #region Билеты
        public List<int> GetListTicket(int themeNumber)
        {
            CounterTicket++;
            Theme selectedTheme = _listThemes[themeNumber - 1];
            int ticketCount = selectedTheme.TicketCount;
            return Enumerable.Range(1, ticketCount).ToList();
        }

        public List<int> GetSaveListTicket(int themeNumber)
        {
            var listSaveTicket = Program.ADriveDB.QueryAsync<Ticket>($"SELECT Number FROM Ticket WHERE Theme = {themeNumber} GROUP BY Number").Result;
            var uniqueTicket = listSaveTicket.Select(t => t.Number).ToList();
            var listTicket = uniqueTicket.Except(_lastListThemes).ToList();

            if (listTicket.Count == 0)
            {
                listTicket = uniqueTicket;
                _lastTickets.Clear();
            }

            return listTicket;
        }


        /// <summary>
        /// Получает случайный билет для указанной темы.
        /// </summary>
        /// <param name="themeNumber">Номер темы (1..7)</param>
        /// <param name="allowedNumbers">Список разрешённых номеров билетов (если null, берутся все номера от 1 до TicketCount)</param>
        /// <returns>Номер билета</returns>
        public int GetRandTicket(List<int> pool,int themeNumber)
        {
            if(pool.Count == 0)
                return 0;

            // Получаем историю для данной темы
            if (!_lastTickets.ContainsKey(themeNumber))
                _lastTickets[themeNumber] = new Queue<int>();
            var history = _lastTickets[themeNumber];

            // Исключаем недавно использованные билеты
            var available = pool.Except(history).ToList();

            // Если все билеты были в истории, используем весь пул и очищаем историю
            if (available.Count == 0)
            {
                available = pool;
                history.Clear();
            }

            // Случайный выбор
            int ticketNumber = available[new Random().Next(available.Count)];

            // Обновляем историю
            history.Enqueue(ticketNumber);
            if (history.Count > available.Count)
                history.Dequeue();

            return ticketNumber;
        }

        public (int x, int y) GetTicketXY(int ticketNumber)
        {
            int StartX = 448;
            int StartY = 142;
            int StepX = 56;
            int StepY = 58;
            int TicketsPerRow = 26;

            int row = (ticketNumber - 1) / TicketsPerRow;
            int col = (ticketNumber - 1) % TicketsPerRow;
            int x = StartX + col * StepX;
            int y = StartY + row * StepY;

            return (x, y);
        }
        #endregion




        #region Темы
        /// <summary>
        /// Получаем список тем.
        /// </summary>
        /// <param name="inputThemeNumber"></param>
        /// <returns></returns>
        public List<int> GetListThemes(int inputThemeNumber)
        {
            var listThemes = Enumerable.Range(1, inputThemeNumber)
                                            .Except(_lastListThemes)
                                            .ToList();

            if (listThemes.Count == 0)
            {
                listThemes = Enumerable.Range(1, inputThemeNumber).Where(x => x != _lastTheme).ToList();
                _lastListThemes.Clear();
            }

            return listThemes;
        }

        /// <summary>
        /// Получаем список сохраненых тем.
        /// </summary>
        /// <param name="inputThemeNumber"></param>
        /// <param name="isRand"></param>
        /// <returns></returns>
        public List<int> GetListSaveThemes(int inputThemeNumber, bool isRand)
        {
            string @filter = isRand ? "1 = 1" : "Theme = " + inputThemeNumber;

            var listSaveTicket = Program.ADriveDB.QueryAsync<Ticket>($"SELECT Theme,Number FROM Ticket WHERE {@filter} GROUP BY Theme,Number").Result;
            var uniqueThemes = listSaveTicket.Select(t => t.Theme).Distinct().ToList();
            var listThemes = uniqueThemes.Except(_lastListThemes).ToList();

            if (listThemes.Count == 0)
            {
                listThemes = uniqueThemes;
                _lastListThemes.Clear();
            }

            return listThemes;
        }

        /// <summary>
        /// Получаем случайную тему.
        /// </summary>
        /// <param name="listThemes"></param>
        /// <returns></returns>
        public int GetRandThemeNumber(List<int> listThemes)
        {
            if (listThemes.Count == 0)
                return 0;

            int themeNumber = listThemes[new Random().Next(listThemes.Count)];
            _lastListThemes.Add(themeNumber);
            _lastTheme = themeNumber;

            return themeNumber;

            //Random rand = new Random();
            //int themeNumber = listThemes[rand.Next(listThemes.Count)];

            //// Добавляем выбранную тему в историю
            //_lastThemes.Enqueue(themeNumber);
            //if (_lastThemes.Count > 2) // храним последние 5 тем (можно вынести в константу)
            //    _lastThemes.Dequeue();

            //return themeNumber;
        }
       
        /// <summary>
        /// Получаем координаты темы. 
        /// </summary>
        /// <param name="themeNumber"></param>
        /// <returns></returns>
        public (int x, int y) GetThemesXY(int themeNumber)
        {
            int startX = 480;
            int startY = 90;
            int stepX = 120;
            int stepY = 0;
            int themePerRow = 7;

            int row = (themeNumber - 1) / themePerRow;
            int col = (themeNumber - 1) % themePerRow;
            int x = startX + col * stepX;
            int y = startY + row * stepY;

            return (x, y);
        }
        #endregion

    }
}
