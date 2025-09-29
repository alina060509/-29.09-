using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность заказ
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Идентификационный номер заказа
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Общая сумма заказа
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// Идентификационный номер сотрудника
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Идентификационный номер стола
        /// </summary>
        public int TableId { get; set; }

        #region Навигационные свойства
        public Employee Employee { get; set; }
        public Table Table { get; set; }
        public List<Dish> Dishes { get; set; }
        #endregion
    }
}
