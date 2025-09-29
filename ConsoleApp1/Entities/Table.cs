using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность стола
    /// </summary>
    public class Table
    {
        /// <summary>
        /// Идентификационный номер стола
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер стола
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Количество мест
        /// </summary>
        public int CountOfSeats { get; set; }

        /// <summary>
        /// Статус стола.
        /// true, если свободен, false -  занят
        /// </summary>
        public bool IsAvailable { get; set; }

        #region Навигационные свойства
        public Order Order { get; set; }
        #endregion
    }
}
