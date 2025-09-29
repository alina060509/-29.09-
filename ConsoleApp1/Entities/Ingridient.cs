using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// Сущность ингридиента
    /// </summary>
    public class Ingridient
    {
        /// <summary>
        /// Идентификационный номер ингридиента
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название ингридиента
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Единицы измерения
        /// </summary>
        public string Unit {  get; set; }

        /// <summary>
        /// Количество на складе
        /// </summary>
        public double QuantityInStock { get; set; }

        /// <summary>
        /// Идентификационный номер блюда
        /// </summary>
        public int DishId { get; set; }

        #region Навигационные свойства
        public Dish Dish { get; set; }
        #endregion
    }
}
