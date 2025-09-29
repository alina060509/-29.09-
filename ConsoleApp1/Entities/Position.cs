using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность должности
    /// </summary>
    public class Position
    {
        /// <summary>
        /// Идентификатор должности
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название должности
        /// </summary>
        public string Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Зарплата не может быть отрицательной")]
        /// <summary>
        /// Ставка
        /// </summary>
        public double Salary { get; set; }

        #region Навигационные свойства
        public List<Employee> Employees { get; set; }
        #endregion
    }
}
