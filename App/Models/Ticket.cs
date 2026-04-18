
using ADriveMouseSimulatorForm.App.Interfaces;
using SQLite;
using System.ComponentModel;

namespace ADriveMouseSimulatorForm.App.Models
{
    internal class Ticket: IEntity
    {
        [PrimaryKey, AutoIncrement]

        [DisplayName("Ид")]
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Тема")]
        [Browsable(true)]
        public int Theme { get; set; } = 0;

        [DisplayName("Номер")]
        [Browsable(true)]
        public int Number { get; set; } = 0;

        public Ticket() { }
        public Ticket(int _theme, int _number)
        { 
            Theme = _theme;
            Number = _number;
        }
    }
}
