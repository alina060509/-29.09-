using ConsoleApp1.Configurations;
using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    /// <summary>
    /// Контекст базы данных
    /// </summary>
    public class RestaurantContext : DbContext
    {
        /// <summary>
        /// Таблица блюд
        /// </summary>
        public DbSet<Dish> Dishes { get; set; }
        /// <summary>
        /// Таблица сотрудников
        /// </summary>
        public DbSet<Employee> Employees { get; set; }
        /// <summary>
        /// Таблица ингридиентов
        /// </summary>
        public DbSet<Ingridient> Ingridients { get; set; }
        /// <summary>
        /// Таблица заказов
        /// </summary>
        public DbSet<Order> Orders { get; set; }
        /// <summary>
        /// Таблица должностей
        /// </summary>
        public DbSet<Position> Positions { get; set; }
        /// <summary>
        /// Таблица столов
        /// </summary>
        public DbSet<Table> Tables { get; set; }

        private readonly string _connectionString = "Server=SCRUM-PC-13;Database=RestaurantDb;Trusted_Connection=True;TrustServerCertificate=True;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //FluentAPI
            modelBuilder.ApplyConfiguration(new DishConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            modelBuilder.ApplyConfiguration(new IngridientConfiguration());
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new PositionConfiguration());
            modelBuilder.ApplyConfiguration(new TableConfiguration());
        }
    }
}
