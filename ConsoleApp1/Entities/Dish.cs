using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность блюда
    /// </summary>
    public class Dish
    {
        /// <summary>
        /// Идентификационный номер блюда
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название блюда
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Стоимость блюда
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// Категория блюда
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Идентификационный номер заказа
        /// </summary>
        public int OrderId { get; set; }

        #region Навигационные свойства
        public List<Ingridient> Ingridients { get; set; }
        public Order Order { get; set; }
        #endregion
    }
}
