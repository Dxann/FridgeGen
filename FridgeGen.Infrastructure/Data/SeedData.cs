using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FridgeGen.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db, IConfiguration configuration)
    {
        if (await db.AdminUsers.AnyAsync()) return;

        var defaultLogin = configuration["Admin:DefaultLogin"] ?? "Dxan";
        var defaultPassword = configuration["Admin:DefaultPassword"] ?? "MySiteAdmin9#@!";

        db.AdminUsers.Add(new AdminUser
        {
            Id = Guid.NewGuid(),
            Login = defaultLogin,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(defaultPassword),
            Permissions = AdminPermission.FullAccess,
            CreatedAt = DateTime.UtcNow
        });

        if (!await db.Categories.AnyAsync())
        {
            var categoryNames = new[] { "ЗОЖ", "Закуски", "Салаты", "Первые блюда", "Вторые блюда", "Гарниры", "Десерты", "Выпечка", "Напитки", "Заготовки и консервы", "Соусы и маринады" };
            for (var i = 0; i < categoryNames.Length; i++)
                db.Categories.Add(new Category { Id = Guid.NewGuid(), Name = categoryNames[i], DisplayOrder = i, IsCalorieCalculator = false });
            db.Categories.Add(new Category { Id = Guid.NewGuid(), Name = "Калькулятор калорий", DisplayOrder = categoryNames.Length, IsCalorieCalculator = true });
        }

        // Добавление ингредиентов по умолчанию
        if (!await db.Products.AnyAsync())
        {
            var products = new[]
            {
                // Овощи
                new Product { Name = "Лук", Unit = "шт", DisplayOrder = 100 },
                new Product { Name = "Морковь", Unit = "шт", DisplayOrder = 101 },
                new Product { Name = "Картофель", Unit = "шт", DisplayOrder = 102 },
                new Product { Name = "Чеснок", Unit = "зубчик", DisplayOrder = 103 },
                new Product { Name = "Помидоры", Unit = "шт", DisplayOrder = 104 },
                new Product { Name = "Помидоры черри", Unit = "шт", DisplayOrder = 105 },
                new Product { Name = "Сладкий перец", Unit = "шт", DisplayOrder = 106 },
                new Product { Name = "Свекла", Unit = "шт", DisplayOrder = 107 },
                new Product { Name = "Капуста белокочанная", Unit = "кг", DisplayOrder = 108 },
                new Product { Name = "Капуста цветная", Unit = "шт", DisplayOrder = 109 },
                new Product { Name = "Брокколи", Unit = "шт", DisplayOrder = 110 },
                new Product { Name = "Огурцы", Unit = "шт", DisplayOrder = 111 },
                new Product { Name = "Кабачки", Unit = "шт", DisplayOrder = 112 },
                new Product { Name = "Баклажаны", Unit = "шт", DisplayOrder = 113 },
                new Product { Name = "Тыква", Unit = "кг", DisplayOrder = 114 },
                new Product { Name = "Сельдерей", Unit = "шт", DisplayOrder = 115 },
                new Product { Name = "Грибы шампиньоны", Unit = "г", DisplayOrder = 116 },
                new Product { Name = "Грибы белые", Unit = "г", DisplayOrder = 117 },

                // Зелень
                new Product { Name = "Укроп", Unit = "пучок", DisplayOrder = 118 },
                new Product { Name = "Петрушка", Unit = "пучок", DisplayOrder = 119 },
                new Product { Name = "Кинза", Unit = "пучок", DisplayOrder = 120 },
                new Product { Name = "Базилик", Unit = "пучок", DisplayOrder = 121 },
                new Product { Name = "Шпинат", Unit = "г", DisplayOrder = 122 },
                new Product { Name = "Руккола", Unit = "г", DisplayOrder = 123 },
                new Product { Name = "Салат айсберг", Unit = "шт", DisplayOrder = 124 },
                new Product { Name = "Зеленый лук", Unit = "пучок", DisplayOrder = 125 },
                new Product { Name = "Мята", Unit = "пучок", DisplayOrder = 126 },

                // Мясо и птица
                new Product { Name = "Курица филе", Unit = "г", DisplayOrder = 127 },
                new Product { Name = "Курица бедра", Unit = "г", DisplayOrder = 128 },
                new Product { Name = "Курица крылья", Unit = "г", DisplayOrder = 129 },
                new Product { Name = "Говядина вырезка", Unit = "г", DisplayOrder = 130 },
                new Product { Name = "Говядина фарш", Unit = "г", DisplayOrder = 131 },
                new Product { Name = "Свинина лопатка", Unit = "г", DisplayOrder = 132 },
                new Product { Name = "Свинина ребра", Unit = "г", DisplayOrder = 133 },
                new Product { Name = "Индейка филе", Unit = "г", DisplayOrder = 134 },
                new Product { Name = "Индейка грудка", Unit = "г", DisplayOrder = 135 },

                // Рыба и морепродукты
                new Product { Name = "Минтай", Unit = "г", DisplayOrder = 136 },
                new Product { Name = "Скумбрия", Unit = "шт", DisplayOrder = 137 },
                new Product { Name = "Треска", Unit = "г", DisplayOrder = 138 },
                new Product { Name = "Семга", Unit = "г", DisplayOrder = 139 },
                new Product { Name = "Форель", Unit = "г", DisplayOrder = 140 },
                new Product { Name = "Тунец консервированный", Unit = "банка", DisplayOrder = 141 },

                // Яйца
                new Product { Name = "Яйца куриные", Unit = "шт", DisplayOrder = 142 },
                new Product { Name = "Яйца перепелиные", Unit = "шт", DisplayOrder = 143 },

                // Молочные продукты
                new Product { Name = "Молоко 1%", Unit = "л", DisplayOrder = 144 },
                new Product { Name = "Молоко 1.5%", Unit = "л", DisplayOrder = 145 },
                new Product { Name = "Молоко 2.5%", Unit = "л", DisplayOrder = 146 },
                new Product { Name = "Молоко 3.2%", Unit = "л", DisplayOrder = 147 },
                new Product { Name = "Молоко 3.5%", Unit = "л", DisplayOrder = 148 },
                new Product { Name = "Молоко ультрапастеризованное 1-3.5%", Unit = "л", DisplayOrder = 149 },
                new Product { Name = "Сливки 10%", Unit = "мл", DisplayOrder = 150 },
                new Product { Name = "Сливки 20%", Unit = "мл", DisplayOrder = 151 },
                new Product { Name = "Сливки 33%", Unit = "мл", DisplayOrder = 152 },
                new Product { Name = "Сметана 15%", Unit = "г", DisplayOrder = 153 },
                new Product { Name = "Сметана 20%", Unit = "г", DisplayOrder = 154 },
                new Product { Name = "Творог 5%", Unit = "г", DisplayOrder = 155 },
                new Product { Name = "Творог 9%", Unit = "г", DisplayOrder = 156 },
                new Product { Name = "Сыр твердый чеддер", Unit = "г", DisplayOrder = 157 },
                new Product { Name = "Сыр твердый пармезан", Unit = "г", DisplayOrder = 158 },
                new Product { Name = "Сыр твердый российский", Unit = "г", DisplayOrder = 159 },
                new Product { Name = "Сыр мягкий филадельфия", Unit = "г", DisplayOrder = 160 },
                new Product { Name = "Сыр мягкий маскарпоне", Unit = "г", DisplayOrder = 161 },
                new Product { Name = "Сливочное масло", Unit = "г", DisplayOrder = 162 },
                new Product { Name = "Йогурт натуральный", Unit = "г", DisplayOrder = 163 },
                new Product { Name = "Кефир", Unit = "мл", DisplayOrder = 164 },

                // Специи и приправы
                new Product { Name = "Соль", Unit = "г", DisplayOrder = 165 },
                new Product { Name = "Сахар белый", Unit = "г", DisplayOrder = 166 },
                new Product { Name = "Сахар коричневый", Unit = "г", DisplayOrder = 167 },
                new Product { Name = "Черный перец молотый", Unit = "г", DisplayOrder = 168 },
                new Product { Name = "Черный перец горошек", Unit = "г", DisplayOrder = 169 },
                new Product { Name = "Лавровый лист", Unit = "шт", DisplayOrder = 170 },
                new Product { Name = "Паприка сладкая", Unit = "г", DisplayOrder = 171 },
                new Product { Name = "Паприка острая", Unit = "г", DisplayOrder = 172 },
                new Product { Name = "Куркума", Unit = "г", DisplayOrder = 173 },
                new Product { Name = "Корица", Unit = "г", DisplayOrder = 174 },
                new Product { Name = "Имбирь молотый", Unit = "г", DisplayOrder = 175 },
                new Product { Name = "Орегано", Unit = "г", DisplayOrder = 176 },
                new Product { Name = "Тимьян", Unit = "г", DisplayOrder = 177 },
                new Product { Name = "Мускатный орех", Unit = "г", DisplayOrder = 178 },

                // Масла и соусы
                new Product { Name = "Растительное масло подсолнечное", Unit = "мл", DisplayOrder = 179 },
                new Product { Name = "Растительное масло оливковое", Unit = "мл", DisplayOrder = 180 },
                new Product { Name = "Томатная паста", Unit = "г", DisplayOrder = 181 },
                new Product { Name = "Майонез", Unit = "г", DisplayOrder = 182 },
                new Product { Name = "Горчица", Unit = "г", DisplayOrder = 183 },
                new Product { Name = "Соевый соус", Unit = "мл", DisplayOrder = 184 },
                new Product { Name = "Уксус бальзамический", Unit = "мл", DisplayOrder = 185 },
                new Product { Name = "Уксус яблочный", Unit = "мл", DisplayOrder = 186 },

                // Крупы и макароны
                new Product { Name = "Макароны", Unit = "г", DisplayOrder = 187 },
                new Product { Name = "Рис белый", Unit = "г", DisplayOrder = 188 },
                new Product { Name = "Рис бурый", Unit = "г", DisplayOrder = 189 },
                new Product { Name = "Гречка", Unit = "г", DisplayOrder = 190 },
                new Product { Name = "Пшеничная мука высший сорт", Unit = "г", DisplayOrder = 191 },
                new Product { Name = "Овсяные хлопья", Unit = "г", DisplayOrder = 192 },
                new Product { Name = "Манка", Unit = "г", DisplayOrder = 193 },
                new Product { Name = "Кускус", Unit = "г", DisplayOrder = 194 },
                new Product { Name = "Перловка", Unit = "г", DisplayOrder = 195 },

                // Фрукты и ягоды
                new Product { Name = "Яблоки", Unit = "шт", DisplayOrder = 196 },
                new Product { Name = "Бананы", Unit = "шт", DisplayOrder = 197 },
                new Product { Name = "Апельсины", Unit = "шт", DisplayOrder = 198 },
                new Product { Name = "Лимон", Unit = "шт", DisplayOrder = 199 },
                new Product { Name = "Киви", Unit = "шт", DisplayOrder = 200 },
                new Product { Name = "Клубника", Unit = "г", DisplayOrder = 201 },
                new Product { Name = "Малина", Unit = "г", DisplayOrder = 202 },
                new Product { Name = "Черника", Unit = "г", DisplayOrder = 203 },
                new Product { Name = "Виноград", Unit = "г", DisplayOrder = 204 },

                // Орехи и сухофрукты
                new Product { Name = "Миндаль", Unit = "г", DisplayOrder = 205 },
                new Product { Name = "Грецкие орехи", Unit = "г", DisplayOrder = 206 },
                new Product { Name = "Курага", Unit = "г", DisplayOrder = 207 },
                new Product { Name = "Изюм", Unit = "г", DisplayOrder = 208 },
                new Product { Name = "Чернослив", Unit = "г", DisplayOrder = 209 },

                // Консервированные продукты
                new Product { Name = "Фасоль консервированная", Unit = "банка", DisplayOrder = 210 },
                new Product { Name = "Кукуруза консервированная", Unit = "банка", DisplayOrder = 211 },
                new Product { Name = "Горошек консервированный", Unit = "банка", DisplayOrder = 212 },
                new Product { Name = "Оливки", Unit = "банка", DisplayOrder = 213 },
                new Product { Name = "Ананасы консервированные", Unit = "банка", DisplayOrder = 214 },

                // Дополнительные овощи и зелень
                new Product { Name = "Чеснок сушеный", Unit = "г", DisplayOrder = 215 },
                new Product { Name = "Лук-порей", Unit = "шт", DisplayOrder = 216 },
                new Product { Name = "Редис", Unit = "пучок", DisplayOrder = 217 },
                new Product { Name = "Артишоки", Unit = "шт", DisplayOrder = 218 },
                new Product { Name = "Спаржа", Unit = "пучок", DisplayOrder = 219 },
                new Product { Name = "Авокадо", Unit = "шт", DisplayOrder = 220 },

                // Дополнительные ингредиенты
                new Product { Name = "Кокосовое молоко", Unit = "мл", DisplayOrder = 221 },
                new Product { Name = "Мед", Unit = "г", DisplayOrder = 222 },
                new Product { Name = "Дрожжи сухие", Unit = "г", DisplayOrder = 223 },
                new Product { Name = "Разрыхлитель", Unit = "г", DisplayOrder = 224 },
                new Product { Name = "Ванильный сахар", Unit = "г", DisplayOrder = 225 },
                new Product { Name = "Лимонная цедра", Unit = "г", DisplayOrder = 226 },
                new Product { Name = "Апельсиновая цедра", Unit = "г", DisplayOrder = 227 },
                new Product { Name = "Шоколад горький", Unit = "г", DisplayOrder = 228 },
                new Product { Name = "Шоколад молочный", Unit = "г", DisplayOrder = 229 },
                new Product { Name = "Какао-порошок", Unit = "г", DisplayOrder = 230 },
                new Product { Name = "Кофе растворимый", Unit = "г", DisplayOrder = 231 },
                new Product { Name = "Тесто слоеное замороженное", Unit = "г", DisplayOrder = 232 },
                new Product { Name = "Тесто дрожжевое", Unit = "г", DisplayOrder = 233 },
                new Product { Name = "Панировочные сухари", Unit = "г", DisplayOrder = 234 },

                // Семена и орехи
                new Product { Name = "Семена чиа", Unit = "г", DisplayOrder = 235 },
                new Product { Name = "Семена льна", Unit = "г", DisplayOrder = 236 },
                new Product { Name = "Кунжут", Unit = "г", DisplayOrder = 237 },
                new Product { Name = "Подсолнечные семечки", Unit = "г", DisplayOrder = 238 },
                new Product { Name = "Арахис", Unit = "г", DisplayOrder = 239 },
                new Product { Name = "Фисташки", Unit = "г", DisplayOrder = 240 },
                new Product { Name = "Кокосовая стружка", Unit = "г", DisplayOrder = 241 }
            };

            foreach (var product in products)
            {
                product.Id = Guid.NewGuid();
                db.Products.Add(product);
            }
        }

        if (!await db.SiteSettings.AnyAsync(s => s.Key == "UserAgreementUrl"))
            db.SiteSettings.Add(new SiteSetting { Key = "UserAgreementUrl", Value = "https://fridgegen.ru/agreement", UpdatedAt = DateTime.UtcNow });

        await db.SaveChangesAsync();
    }
}
