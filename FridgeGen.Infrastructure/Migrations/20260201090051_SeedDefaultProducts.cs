using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeGen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Добавляем ингредиенты только если таблица пустая
            migrationBuilder.Sql(@"
                INSERT INTO ""Products"" (""Id"", ""Name"", ""Unit"", ""DisplayOrder"", ""ProductCategoryId"", ""IconUrl"")
                SELECT * FROM (VALUES 
                    (gen_random_uuid(), 'Лук', 'шт', 100, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Морковь', 'шт', 101, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Картофель', 'шт', 102, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Чеснок', 'зубчик', 103, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Помидоры', 'шт', 104, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Помидоры черри', 'шт', 105, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сладкий перец', 'шт', 106, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Свекла', 'шт', 107, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Капуста белокочанная', 'кг', 108, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Капуста цветная', 'шт', 109, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Брокколи', 'шт', 110, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Огурцы', 'шт', 111, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кабачки', 'шт', 112, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Баклажаны', 'шт', 113, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Тыква', 'кг', 114, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сельдерей', 'шт', 115, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Грибы шампиньоны', 'г', 116, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Грибы белые', 'г', 117, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Укроп', 'пучок', 118, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Петрушка', 'пучок', 119, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кинза', 'пучок', 120, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Базилик', 'пучок', 121, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Шпинат', 'г', 122, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Руккола', 'г', 123, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Салат айсберг', 'шт', 124, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Зеленый лук', 'пучок', 125, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Мята', 'пучок', 126, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Курица филе', 'г', 127, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Курица бедра', 'г', 128, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Курица крылья', 'г', 129, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Говядина вырезка', 'г', 130, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Говядина фарш', 'г', 131, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Свинина лопатка', 'г', 132, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Свинина ребра', 'г', 133, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Индейка филе', 'г', 134, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Индейка грудка', 'г', 135, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Минтай', 'г', 136, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Скумбрия', 'шт', 137, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Треска', 'г', 138, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Семга', 'г', 139, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Форель', 'г', 140, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Тунец консервированный', 'банка', 141, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Яйца куриные', 'шт', 142, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Яйца перепелиные', 'шт', 143, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко 1%', 'л', 144, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко 1.5%', 'л', 145, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко 2.5%', 'л', 146, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко 3.2%', 'л', 147, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко 3.5%', 'л', 148, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Молоко ультрапастеризованное 1-3.5%', 'л', 149, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сливки 10%', 'мл', 150, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сливки 20%', 'мл', 151, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сливки 33%', 'мл', 152, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сметана 15%', 'г', 153, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сметана 20%', 'г', 154, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Творог 5%', 'г', 155, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Творог 9%', 'г', 156, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сыр твердый чеддер', 'г', 157, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сыр твердый пармезан', 'г', 158, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сыр твердый российский', 'г', 159, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сыр мягкий филадельфия', 'г', 160, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сыр мягкий маскарпоне', 'г', 161, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сливочное масло', 'г', 162, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Йогурт натуральный', 'г', 163, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кефир', 'мл', 164, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Соль', 'г', 165, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сахар белый', 'г', 166, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Сахар коричневый', 'г', 167, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Черный перец молотый', 'г', 168, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Черный перец горошек', 'г', 169, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Лавровый лист', 'шт', 170, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Паприка сладкая', 'г', 171, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Паприка острая', 'г', 172, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Куркума', 'г', 173, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Корица', 'г', 174, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Имбирь молотый', 'г', 175, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Орегано', 'г', 176, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Тимьян', 'г', 177, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Мускатный орех', 'г', 178, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Растительное масло подсолнечное', 'мл', 179, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Растительное масло оливковое', 'мл', 180, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Томатная паста', 'г', 181, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Майонез', 'г', 182, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Горчица', 'г', 183, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Соевый соус', 'мл', 184, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Уксус бальзамический', 'мл', 185, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Уксус яблочный', 'мл', 186, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Макароны', 'г', 187, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Рис белый', 'г', 188, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Рис бурый', 'г', 189, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Гречка', 'г', 190, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Пшеничная мука высший сорт', 'г', 191, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Овсяные хлопья', 'г', 192, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Манка', 'г', 193, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кускус', 'г', 194, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Перловка', 'г', 195, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Яблоки', 'шт', 196, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Бананы', 'шт', 197, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Апельсины', 'шт', 198, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Лимон', 'шт', 199, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Киви', 'шт', 200, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Клубника', 'г', 201, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Малина', 'г', 202, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Черника', 'г', 203, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Виноград', 'г', 204, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Миндаль', 'г', 205, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Грецкие орехи', 'г', 206, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Курага', 'г', 207, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Изюм', 'г', 208, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Чернослив', 'г', 209, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Фасоль консервированная', 'банка', 210, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кукуруза консервированная', 'банка', 211, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Горошек консервированный', 'банка', 212, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Оливки', 'банка', 213, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Ананасы консервированные', 'банка', 214, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Чеснок сушеный', 'г', 215, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Лук-порей', 'шт', 216, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Редис', 'пучок', 217, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Артишоки', 'шт', 218, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Спаржа', 'пучок', 219, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Авокадо', 'шт', 220, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кокосовое молоко', 'мл', 221, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Мед', 'г', 222, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Дрожжи сухие', 'г', 223, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Разрыхлитель', 'г', 224, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Ванильный сахар', 'г', 225, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Лимонная цедра', 'г', 226, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Апельсиновая цедра', 'г', 227, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Шоколад горький', 'г', 228, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Шоколад молочный', 'г', 229, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Какао-порошок', 'г', 230, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кофе растворимый', 'г', 231, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Тесто слоеное замороженное', 'г', 232, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Тесто дрожжевое', 'г', 233, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Панировочные сухари', 'г', 234, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Семена чиа', 'г', 235, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Семена льна', 'г', 236, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кунжут', 'г', 237, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Подсолнечные семечки', 'г', 238, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Арахис', 'г', 239, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Фисташки', 'г', 240, NULL::uuid, NULL),
                    (gen_random_uuid(), 'Кокосовая стружка', 'г', 241, NULL::uuid, NULL)
                ) AS t(""Id"", ""Name"", ""Unit"", ""DisplayOrder"", ""ProductCategoryId"", ""IconUrl"")
                WHERE NOT EXISTS (SELECT 1 FROM ""Products"");
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Удаляем все добавленные ингредиенты
            migrationBuilder.Sql(@"
                DELETE FROM ""Products"" 
                WHERE ""Name"" IN (
                    'Лук', 'Морковь', 'Картофель', 'Чеснок', 'Помидоры', 'Помидоры черри', 'Сладкий перец', 'Свекла', 'Капуста белокочанная', 'Капуста цветная', 'Брокколи', 'Огурцы', 'Кабачки', 'Баклажаны', 'Тыква', 'Сельдерей', 'Грибы шампиньоны', 'Грибы белые', 'Укроп', 'Петрушка', 'Кинза', 'Базилик', 'Шпинат', 'Руккола', 'Салат айсберг', 'Зеленый лук', 'Мята', 'Курица филе', 'Курица бедра', 'Курица крылья', 'Говядина вырезка', 'Говядина фарш', 'Свинина лопатка', 'Свинина ребра', 'Индейка филе', 'Индейка грудка', 'Минтай', 'Скумбрия', 'Треска', 'Семга', 'Форель', 'Тунец консервированный', 'Яйца куриные', 'Яйца перепелиные', 'Молоко 1%', 'Молоко 1.5%', 'Молоко 2.5%', 'Молоко 3.2%', 'Молоко 3.5%', 'Молоко ультрапастеризованное 1-3.5%', 'Сливки 10%', 'Сливки 20%', 'Сливки 33%', 'Сметана 15%', 'Сметана 20%', 'Творог 5%', 'Творог 9%', 'Сыр твердый чеддер', 'Сыр твердый пармезан', 'Сыр твердый российский', 'Сыр мягкий филадельфия', 'Сыр мягкий маскарпоне', 'Сливочное масло', 'Йогурт натуральный', 'Кефир', 'Соль', 'Сахар белый', 'Сахар коричневый', 'Черный перец молотый', 'Черный перец горошек', 'Лавровый лист', 'Паприка сладкая', 'Паприка острая', 'Куркума', 'Корица', 'Имбирь молотый', 'Орегано', 'Тимьян', 'Мускатный орех', 'Растительное масло подсолнечное', 'Растительное масло оливковое', 'Томатная паста', 'Майонез', 'Горчица', 'Соевый соус', 'Уксус бальзамический', 'Уксус яблочный', 'Макароны', 'Рис белый', 'Рис бурый', 'Гречка', 'Пшеничная мука высший сорт', 'Овсяные хлопья', 'Манка', 'Кускус', 'Перловка', 'Яблоки', 'Бананы', 'Апельсины', 'Лимон', 'Киви', 'Клубника', 'Малина', 'Черника', 'Виноград', 'Миндаль', 'Грецкие орехи', 'Курага', 'Изюм', 'Чернослив', 'Фасоль консервированная', 'Кукуруза консервированная', 'Горошек консервированный', 'Оливки', 'Ананасы консервированные', 'Чеснок сушеный', 'Лук-порей', 'Редис', 'Артишоки', 'Спаржа', 'Авокадо', 'Кокосовое молоко', 'Мед', 'Дрожжи сухие', 'Разрыхлитель', 'Ванильный сахар', 'Лимонная цедра', 'Апельсиновая цедра', 'Шоколад горький', 'Шоколад молочный', 'Какао-порошок', 'Кофе растворимый', 'Тесто слоеное замороженное', 'Тесто дрожжевое', 'Панировочные сухари', 'Семена чиа', 'Семена льна', 'Кунжут', 'Подсолнечные семечки', 'Арахис', 'Фисташки', 'Кокосовая стружка'
                );
            ");
        }
    }
}
