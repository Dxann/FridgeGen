-- Добавление новых ингредиентов в базу данных
-- Скрипт для PostgreSQL

INSERT INTO "Products" ("Id", "Name", "Unit", "DisplayOrder", "ProductCategoryId", "IconUrl")
VALUES 
-- Овощи
(gen_random_uuid(), 'Лук', 'шт', 100, NULL, NULL),
(gen_random_uuid(), 'Морковь', 'шт', 101, NULL, NULL),
(gen_random_uuid(), 'Картофель', 'шт', 102, NULL, NULL),
(gen_random_uuid(), 'Чеснок', 'зубчик', 103, NULL, NULL),
(gen_random_uuid(), 'Помидоры', 'шт', 104, NULL, NULL),
(gen_random_uuid(), 'Помидоры черри', 'шт', 105, NULL, NULL),
(gen_random_uuid(), 'Сладкий перец', 'шт', 106, NULL, NULL),
(gen_random_uuid(), 'Свекла', 'шт', 107, NULL, NULL),
(gen_random_uuid(), 'Капуста белокочанная', 'кг', 108, NULL, NULL),
(gen_random_uuid(), 'Капуста цветная', 'шт', 109, NULL, NULL),
(gen_random_uuid(), 'Брокколи', 'шт', 110, NULL, NULL),
(gen_random_uuid(), 'Огурцы', 'шт', 111, NULL, NULL),
(gen_random_uuid(), 'Кабачки', 'шт', 112, NULL, NULL),
(gen_random_uuid(), 'Баклажаны', 'шт', 113, NULL, NULL),
(gen_random_uuid(), 'Тыква', 'кг', 114, NULL, NULL),
(gen_random_uuid(), 'Сельдерей', 'шт', 115, NULL, NULL),
(gen_random_uuid(), 'Грибы шампиньоны', 'г', 116, NULL, NULL),
(gen_random_uuid(), 'Грибы белые', 'г', 117, NULL, NULL),

-- Зелень
(gen_random_uuid(), 'Укроп', 'пучок', 118, NULL, NULL),
(gen_random_uuid(), 'Петрушка', 'пучок', 119, NULL, NULL),
(gen_random_uuid(), 'Кинза', 'пучок', 120, NULL, NULL),
(gen_random_uuid(), 'Базилик', 'пучок', 121, NULL, NULL),
(gen_random_uuid(), 'Шпинат', 'г', 122, NULL, NULL),
(gen_random_uuid(), 'Руккола', 'г', 123, NULL, NULL),
(gen_random_uuid(), 'Салат айсберг', 'шт', 124, NULL, NULL),
(gen_random_uuid(), 'Зеленый лук', 'пучок', 125, NULL, NULL),
(gen_random_uuid(), 'Мята', 'пучок', 126, NULL, NULL),

-- Мясо и птица
(gen_random_uuid(), 'Курица филе', 'г', 127, NULL, NULL),
(gen_random_uuid(), 'Курица бедра', 'г', 128, NULL, NULL),
(gen_random_uuid(), 'Курица крылья', 'г', 129, NULL, NULL),
(gen_random_uuid(), 'Говядина вырезка', 'г', 130, NULL, NULL),
(gen_random_uuid(), 'Говядина фарш', 'г', 131, NULL, NULL),
(gen_random_uuid(), 'Свинина лопатка', 'г', 132, NULL, NULL),
(gen_random_uuid(), 'Свинина ребра', 'г', 133, NULL, NULL),
(gen_random_uuid(), 'Индейка филе', 'г', 134, NULL, NULL),
(gen_random_uuid(), 'Индейка грудка', 'г', 135, NULL, NULL),

-- Рыба и морепродукты
(gen_random_uuid(), 'Минтай', 'г', 136, NULL, NULL),
(gen_random_uuid(), 'Скумбрия', 'шт', 137, NULL, NULL),
(gen_random_uuid(), 'Треска', 'г', 138, NULL, NULL),
(gen_random_uuid(), 'Семга', 'г', 139, NULL, NULL),
(gen_random_uuid(), 'Форель', 'г', 140, NULL, NULL),
(gen_random_uuid(), 'Тунец консервированный', 'банка', 141, NULL, NULL),

-- Яйца
(gen_random_uuid(), 'Яйца куриные', 'шт', 142, NULL, NULL),
(gen_random_uuid(), 'Яйца перепелиные', 'шт', 143, NULL, NULL),

-- Молочные продукты
(gen_random_uuid(), 'Молоко 1%', 'л', 144, NULL, NULL),
(gen_random_uuid(), 'Молоко 1.5%', 'л', 145, NULL, NULL),
(gen_random_uuid(), 'Молоко 2.5%', 'л', 146, NULL, NULL),
(gen_random_uuid(), 'Молоко 3.2%', 'л', 147, NULL, NULL),
(gen_random_uuid(), 'Молоко 3.5%', 'л', 148, NULL, NULL),
(gen_random_uuid(), 'Молоко ультрапастеризованное 1-3.5%', 'л', 149, NULL, NULL),
(gen_random_uuid(), 'Сливки 10%', 'мл', 150, NULL, NULL),
(gen_random_uuid(), 'Сливки 20%', 'мл', 151, NULL, NULL),
(gen_random_uuid(), 'Сливки 33%', 'мл', 152, NULL, NULL),
(gen_random_uuid(), 'Сметана 15%', 'г', 153, NULL, NULL),
(gen_random_uuid(), 'Сметана 20%', 'г', 154, NULL, NULL),
(gen_random_uuid(), 'Творог 5%', 'г', 155, NULL, NULL),
(gen_random_uuid(), 'Творог 9%', 'г', 156, NULL, NULL),
(gen_random_uuid(), 'Сыр твердый чеддер', 'г', 157, NULL, NULL),
(gen_random_uuid(), 'Сыр твердый пармезан', 'г', 158, NULL, NULL),
(gen_random_uuid(), 'Сыр твердый российский', 'г', 159, NULL, NULL),
(gen_random_uuid(), 'Сыр мягкий филадельфия', 'г', 160, NULL, NULL),
(gen_random_uuid(), 'Сыр мягкий маскарпоне', 'г', 161, NULL, NULL),
(gen_random_uuid(), 'Сливочное масло', 'г', 162, NULL, NULL),
(gen_random_uuid(), 'Йогурт натуральный', 'г', 163, NULL, NULL),
(gen_random_uuid(), 'Кефир', 'мл', 164, NULL, NULL),

-- Специи и приправы
(gen_random_uuid(), 'Соль', 'г', 165, NULL, NULL),
(gen_random_uuid(), 'Сахар белый', 'г', 166, NULL, NULL),
(gen_random_uuid(), 'Сахар коричневый', 'г', 167, NULL, NULL),
(gen_random_uuid(), 'Черный перец молотый', 'г', 168, NULL, NULL),
(gen_random_uuid(), 'Черный перец горошек', 'г', 169, NULL, NULL),
(gen_random_uuid(), 'Лавровый лист', 'шт', 170, NULL, NULL),
(gen_random_uuid(), 'Паприка сладкая', 'г', 171, NULL, NULL),
(gen_random_uuid(), 'Паприка острая', 'г', 172, NULL, NULL),
(gen_random_uuid(), 'Куркума', 'г', 173, NULL, NULL),
(gen_random_uuid(), 'Корица', 'г', 174, NULL, NULL),
(gen_random_uuid(), 'Имбирь молотый', 'г', 175, NULL, NULL),
(gen_random_uuid(), 'Орегано', 'г', 176, NULL, NULL),
(gen_random_uuid(), 'Тимьян', 'г', 177, NULL, NULL),
(gen_random_uuid(), 'Мускатный орех', 'г', 178, NULL, NULL),

-- Масла и соусы
(gen_random_uuid(), 'Растительное масло подсолнечное', 'мл', 179, NULL, NULL),
(gen_random_uuid(), 'Растительное масло оливковое', 'мл', 180, NULL, NULL),
(gen_random_uuid(), 'Томатная паста', 'г', 181, NULL, NULL),
(gen_random_uuid(), 'Майонез', 'г', 182, NULL, NULL),
(gen_random_uuid(), 'Горчица', 'г', 183, NULL, NULL),
(gen_random_uuid(), 'Соевый соус', 'мл', 184, NULL, NULL),
(gen_random_uuid(), 'Уксус бальзамический', 'мл', 185, NULL, NULL),
(gen_random_uuid(), 'Уксус яблочный', 'мл', 186, NULL, NULL),

-- Крупы и макароны
(gen_random_uuid(), 'Макароны', 'г', 187, NULL, NULL),
(gen_random_uuid(), 'Рис белый', 'г', 188, NULL, NULL),
(gen_random_uuid(), 'Рис бурый', 'г', 189, NULL, NULL),
(gen_random_uuid(), 'Гречка', 'г', 190, NULL, NULL),
(gen_random_uuid(), 'Пшеничная мука высший сорт', 'г', 191, NULL, NULL),
(gen_random_uuid(), 'Овсяные хлопья', 'г', 192, NULL, NULL),
(gen_random_uuid(), 'Манка', 'г', 193, NULL, NULL),
(gen_random_uuid(), 'Кускус', 'г', 194, NULL, NULL),
(gen_random_uuid(), 'Перловка', 'г', 195, NULL, NULL),

-- Фрукты и ягоды
(gen_random_uuid(), 'Яблоки', 'шт', 196, NULL, NULL),
(gen_random_uuid(), 'Бананы', 'шт', 197, NULL, NULL),
(gen_random_uuid(), 'Апельсины', 'шт', 198, NULL, NULL),
(gen_random_uuid(), 'Лимон', 'шт', 199, NULL, NULL),
(gen_random_uuid(), 'Киви', 'шт', 200, NULL, NULL),
(gen_random_uuid(), 'Клубника', 'г', 201, NULL, NULL),
(gen_random_uuid(), 'Малина', 'г', 202, NULL, NULL),
(gen_random_uuid(), 'Черника', 'г', 203, NULL, NULL),
(gen_random_uuid(), 'Виноград', 'г', 204, NULL, NULL),

-- Орехи и сухофрукты
(gen_random_uuid(), 'Миндаль', 'г', 205, NULL, NULL),
(gen_random_uuid(), 'Грецкие орехи', 'г', 206, NULL, NULL),
(gen_random_uuid(), 'Курага', 'г', 207, NULL, NULL),
(gen_random_uuid(), 'Изюм', 'г', 208, NULL, NULL),
(gen_random_uuid(), 'Чернослив', 'г', 209, NULL, NULL),

-- Консервированные продукты
(gen_random_uuid(), 'Фасоль консервированная', 'банка', 210, NULL, NULL),
(gen_random_uuid(), 'Кукуруза консервированная', 'банка', 211, NULL, NULL),
(gen_random_uuid(), 'Горошек консервированный', 'банка', 212, NULL, NULL),
(gen_random_uuid(), 'Оливки', 'банка', 213, NULL, NULL),
(gen_random_uuid(), 'Ананасы консервированные', 'банка', 214, NULL, NULL),

-- Дополнительные овощи и зелень
(gen_random_uuid(), 'Чеснок сушеный', 'г', 215, NULL, NULL),
(gen_random_uuid(), 'Лук-порей', 'шт', 216, NULL, NULL),
(gen_random_uuid(), 'Редис', 'пучок', 217, NULL, NULL),
(gen_random_uuid(), 'Артишоки', 'шт', 218, NULL, NULL),
(gen_random_uuid(), 'Спаржа', 'пучок', 219, NULL, NULL),
(gen_random_uuid(), 'Авокадо', 'шт', 220, NULL, NULL),

-- Дополнительные ингредиенты
(gen_random_uuid(), 'Кокосовое молоко', 'мл', 221, NULL, NULL),
(gen_random_uuid(), 'Мед', 'г', 222, NULL, NULL),
(gen_random_uuid(), 'Дрожжи сухие', 'г', 223, NULL, NULL),
(gen_random_uuid(), 'Разрыхлитель', 'г', 224, NULL, NULL),
(gen_random_uuid(), 'Ванильный сахар', 'г', 225, NULL, NULL),
(gen_random_uuid(), 'Лимонная цедра', 'г', 226, NULL, NULL),
(gen_random_uuid(), 'Апельсиновая цедра', 'г', 227, NULL, NULL),
(gen_random_uuid(), 'Шоколад горький', 'г', 228, NULL, NULL),
(gen_random_uuid(), 'Шоколад молочный', 'г', 229, NULL, NULL),
(gen_random_uuid(), 'Какао-порошок', 'г', 230, NULL, NULL),
(gen_random_uuid(), 'Кофе растворимый', 'г', 231, NULL, NULL),
(gen_random_uuid(), 'Тесто слоеное замороженное', 'г', 232, NULL, NULL),
(gen_random_uuid(), 'Тесто дрожжевое', 'г', 233, NULL, NULL),
(gen_random_uuid(), 'Панировочные сухари', 'г', 234, NULL, NULL),

-- Семена и орехи
(gen_random_uuid(), 'Семена чиа', 'г', 235, NULL, NULL),
(gen_random_uuid(), 'Семена льна', 'г', 236, NULL, NULL),
(gen_random_uuid(), 'Кунжут', 'г', 237, NULL, NULL),
(gen_random_uuid(), 'Подсолнечные семечки', 'г', 238, NULL, NULL),
(gen_random_uuid(), 'Арахис', 'г', 239, NULL, NULL),
(gen_random_uuid(), 'Фисташки', 'г', 240, NULL, NULL),
(gen_random_uuid(), 'Кокосовая стружка', 'г', 241, NULL, NULL);
