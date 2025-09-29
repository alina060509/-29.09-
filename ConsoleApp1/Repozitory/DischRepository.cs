using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Repozitory
{
    public class DischRepository
    {
        private readonly RestaurantContext _db;

        public DischRepository(RestaurantContext db) {
            _db = db;
        }
        public async Task AddAsync(Dish dish)
        {
            await _db.Dishes.AddAsync(dish);
            await _db.SaveChangesAsync();
        }
        public async Task RemoveAsync(Dish dish)
        {
            _db.Remove(dish);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(Dish dish)
        {
            _db.Update(dish);
            await _db.SaveChangesAsync();
        }
        public async Task<List<Dish>> GetAllAsync()
        {
            var dishes = await _db.Dishes.ToListAsync();
            return dishes;
        }
        public async Task<Dish?> GetByIDAsync(int Id)
        {
            var dish = await _db.Dishes.FindAsync(Id);//поиск идет по первичному ключу
            return dish;
        }

        public async Task<Dish> GetByNameAsync(string name)
        {
            var dish = await _db.Dishes.FirstOrDefaultAsync(d => d.Name == name);
            return dish;
        }
    }
}
