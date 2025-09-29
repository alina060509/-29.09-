using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность сотрудник
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Идентификатор сотрудника
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ФИО
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Номер телефона
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Дата приема на работу
        /// </summary>
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Количество отработанных часов
        /// </summary>
        public double CountOfHours { get; set; }
        
        /// <summary>
        /// Идентификационный номер должности
        /// </summary>
        public int PositionId { get; set; }

        public string Adress { get; set; }

        #region Навигационные свойства
        public Position Position { get; set; }
        public List<Order> Orders { get; set; }
        #endregion
    }
}
