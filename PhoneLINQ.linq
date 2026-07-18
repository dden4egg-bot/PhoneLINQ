using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Створення списку телефонів
        var phones = CreatePhones();

        "=== Завдання 3. Агрегатні операції ===".Dump();

        // 1. Кількість телефонів
        "1. Загальна кількість телефонів:".Dump();
        phones.Count().Dump();

        // 2. Кількість телефонів із ціною > 100
        "2. Кількість телефонів із ціною > 100:".Dump();
        phones.Count(p => p.Price > 100).Dump();

        // 3. Кількість телефонів із ціною від 400 до 700
        "3. Кількість телефонів із ціною 400-700:".Dump();
        phones.Count(p => p.Price >= 400 && p.Price <= 700).Dump();

        // 4. Кількість телефонів конкретного виробника (наприклад, Samsung)
        "4. Кількість телефонів Samsung:".Dump();
        phones.Count(p => p.Manufacturer == "Samsung").Dump();

        // 5. Телефон із мінімальною ціною
        "5. Телефон із мінімальною ціною:".Dump();
        phones.OrderBy(p => p.Price).FirstOrDefault().Dump();

        // 6. Телефон із максимальною ціною
        "6. Телефон із максимальною ціною:".Dump();
        phones.OrderByDescending(p => p.Price).FirstOrDefault().Dump();

        // 7. Найстаріший телефон (раніша дата випуску)
        "7. Найстаріший телефон:".Dump();
        phones.OrderBy(p => p.ReleaseDate).FirstOrDefault().Dump();

        // 8. Найсвіжіший телефон (пізніша дата випуску)
        "8. Найсвіжіший телефон:".Dump();
        phones.OrderByDescending(p => p.ReleaseDate).FirstOrDefault().Dump();

        // 9. Середня ціна
        "9. Середня ціна:".Dump();
        phones.Average(p => p.Price).Dump();

        "=== Завдання 4. Take / Skip (топ-5) ===".Dump();

        // 1. П'ять найдорожчих телефонів
        "1. П'ять найдорожчих:".Dump();
        phones.OrderByDescending(p => p.Price).Take(5).Dump();

        // 2. П'ять найдешевших
        "2. П'ять найдешевших:".Dump();
        phones.OrderBy(p => p.Price).Take(5).Dump();

        // 3. Три найстаріші
        "3. Три найстаріші:".Dump();
        phones.OrderBy(p => p.ReleaseDate).Take(3).Dump();

        // 4. Три найновіші
        "4. Три найновіші:".Dump();
        phones.OrderByDescending(p => p.ReleaseDate).Take(3).Dump();

        "=== Завдання 5. Групування та статистика ===".Dump();

        // 1. Статистика за виробниками
        "1. Кількість телефонів кожного виробника:".Dump();
        phones.GroupBy(p => p.Manufacturer)
              .Select(g => new { Manufacturer = g.Key, Count = g.Count() })
              .Dump();

        // 2. Статистика за моделями (назвами)
        "2. Кількість кожної моделі:".Dump();
        phones.GroupBy(p => p.Name)
              .Select(g => new { Model = g.Key, Count = g.Count() })
              .OrderByDescending(x => x.Count)
              .Dump();

        // 3. Статистика за роками випуску
        "3. Кількість телефонів за роками:".Dump();
        phones.GroupBy(p => p.ReleaseDate.Year)
              .Select(g => new { Year = g.Key, Count = g.Count() })
              .OrderBy(x => x.Year)
              .Dump();
    }

    // ------------------------------------------------------------
    // Створення тестових даних
    // ------------------------------------------------------------
    static List<Phone> CreatePhones()
    {
        return new List<Phone>
        {
            new Phone { Name = "Galaxy S22", Manufacturer = "Samsung", Price = 899, ReleaseDate = new DateTime(2022, 2, 9) },
            new Phone { Name = "Galaxy S21", Manufacturer = "Samsung", Price = 699, ReleaseDate = new DateTime(2021, 1, 29) },
            new Phone { Name = "Galaxy A52", Manufacturer = "Samsung", Price = 349, ReleaseDate = new DateTime(2021, 3, 17) },
            new Phone { Name = "iPhone 13", Manufacturer = "Apple", Price = 999, ReleaseDate = new DateTime(2021, 9, 24) },
            new Phone { Name = "iPhone 12", Manufacturer = "Apple", Price = 799, ReleaseDate = new DateTime(2020, 10, 23) },
            new Phone { Name = "iPhone 11", Manufacturer = "Apple", Price = 599, ReleaseDate = new DateTime(2019, 9, 20) },
            new Phone { Name = "Xperia 5 IV", Manufacturer = "Sony", Price = 849, ReleaseDate = new DateTime(2022, 9, 15) },
            new Phone { Name = "Xperia 1 III", Manufacturer = "Sony", Price = 799, ReleaseDate = new DateTime(2021, 8, 6) },
            new Phone { Name = "Xperia 10 III", Manufacturer = "Sony", Price = 399, ReleaseDate = new DateTime(2021, 6, 11) },
            new Phone { Name = "Pixel 6 Pro", Manufacturer = "Google", Price = 899, ReleaseDate = new DateTime(2021, 10, 28) },
            new Phone { Name = "Pixel 6", Manufacturer = "Google", Price = 699, ReleaseDate = new DateTime(2021, 10, 28) },
            new Phone { Name = "Pixel 5", Manufacturer = "Google", Price = 499, ReleaseDate = new DateTime(2020, 10, 15) },
            new Phone { Name = "Mi 11 Ultra", Manufacturer = "Xiaomi", Price = 799, ReleaseDate = new DateTime(2021, 3, 29) },
            new Phone { Name = "Redmi Note 10", Manufacturer = "Xiaomi", Price = 199, ReleaseDate = new DateTime(2021, 3, 4) },
            new Phone { Name = "Poco X3 Pro", Manufacturer = "Xiaomi", Price = 249, ReleaseDate = new DateTime(2021, 3, 22) },
            new Phone { Name = "OnePlus 9 Pro", Manufacturer = "OnePlus", Price = 799, ReleaseDate = new DateTime(2021, 3, 23) },
            new Phone { Name = "OnePlus Nord 2", Manufacturer = "OnePlus", Price = 399, ReleaseDate = new DateTime(2021, 7, 22) },
            new Phone { Name = "Moto G100", Manufacturer = "Motorola", Price = 499, ReleaseDate = new DateTime(2021, 4, 15) },
            new Phone { Name = "Moto Edge 20", Manufacturer = "Motorola", Price = 599, ReleaseDate = new DateTime(2021, 8, 5) },
            new Phone { Name = "Nokia 8.3", Manufacturer = "Nokia", Price = 499, ReleaseDate = new DateTime(2020, 9, 15) }
        };
    }
}

class Phone
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }

    public override string ToString()
    {
        return $"{Name} | {Manufacturer} | {Price} грн | {ReleaseDate:dd.MM.yyyy}";
    }
}