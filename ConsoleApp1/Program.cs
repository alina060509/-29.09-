// See https://aka.ms/new-console-template for more information
using ConsoleApp1;
using ConsoleApp1.Entities;

Console.WriteLine("Hello, World!");
var _db = new RestaurantContext();
//var ingridient = new Ingridient() { Name = "sdfsf " };

// _db.Ingridients.AddAsync(ingridient);
//await _db.SaveChangesAsync();

var position = new Position()
{
    Name = "Официант",
    Salary = 60000
};

await _db.Positions.AddAsync(position);
await _db.SaveChangesAsync();

// add-migration NameMigration -- создание миграции
// update-database -- обновление БД до ПОСЛЕДНЕЙ добавленной миграции
// update-database -migration:InitialCreate -- обновление до конкретной миграции
// remove migration -- удаление последней добавленной миграции