using System;

int[] price = new int[100];
string[] name = new string[100];
int count = 0;

while (true)
{
    Console.WriteLine("Итальянский ресторан Santa Maria");
    Console.WriteLine("Главное меню:");
    Console.WriteLine("1. Забронировать столик");
    Console.WriteLine("2. Посмотреть меню и сделать заказ");
    Console.WriteLine("3. Ваш заказ");
    Console.WriteLine("4. Оставить отзыв");
    Console.WriteLine("5. Информация о ресторане и календарь событий");
    Console.WriteLine("0. Выход");
    Console.WriteLine("Ваш выбор: ");

    string c = Console.ReadLine();

    switch (c)
    {
        case "1":
            Console.WriteLine();
            Console.WriteLine("Бронирование столика");
            Console.WriteLine("Хотите ли вы забронировать столик? 1 - да, 0 - назад");
            Console.WriteLine("Ваш выбор: ");

            string a = Console.ReadLine();

            if (a == "1")
            {
                Console.WriteLine("Дата и время: ");
                string d = Console.ReadLine();

                Console.WriteLine("Сколько человек? ");
                string p = Console.ReadLine();

                Console.WriteLine($"Ваш столик на {d} на {p} персон забронирован, ждем вас!");
            }
            else
            {
                Console.WriteLine("Возврат в главное меню.");
            }
            break;

        case "2":
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Посмотреть меню и сделать заказ");
                Console.WriteLine("Разделы:");
                Console.WriteLine("1) Паста и ризотто");
                Console.WriteLine("2) Пицца");
                Console.WriteLine("3) Десерты");
                Console.WriteLine("4) Салаты");
                Console.WriteLine("5) Напитки");
                Console.WriteLine("0) Назад в главное меню");
                Console.WriteLine("Выберите раздел: ");

                string s = Console.ReadLine();

                if (s == "0")
                    break;

                if (s == "1")
                {
                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Паста и ризотто");
                        Console.WriteLine("1) Карбонара - 550 руб.");
                        Console.WriteLine("2) Болоньезе - 500 руб.");
                        Console.WriteLine("3) Ризотто с грибами - 600 руб.");
                        Console.WriteLine("4) Ризотто с морепродуктами - 800 руб.");
                        Console.WriteLine("0) Назад к разделам");
                        Console.WriteLine("Выберите блюдо: ");

                        string i = Console.ReadLine();

                        if (i == "0")
                        {
                            break;
                        }

                        if (i == "1")
                        {
                            name[count] = "Карбонара";
                            price[count] = 550;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "2")
                        {
                            name[count] = "Болоньезе";
                            price[count] = 500;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "3")
                        {
                            name[count] = "Ризотто с грибами";
                            price[count] = 600;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "4")
                        {
                            name[count] = "Ризотто с морепродуктами";
                            price[count] = 800;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор.");
                        }
                    }
                }
                else if (s == "2")
                {
                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Пицца");
                        Console.WriteLine("1) Маргарита - 600 руб.");
                        Console.WriteLine("2) Пепперони - 700 руб.");
                        Console.WriteLine("3) Сырная - 600 руб.");
                        Console.WriteLine("4) Мясная - 800 руб.");
                        Console.WriteLine("0) Назад к разделам");
                        Console.WriteLine("Выберите блюдо: ");

                        string i = Console.ReadLine();

                        if (i == "0")
                        {
                            break;
                        }

                        if (i == "1")
                        {
                            name[count] = "Пицца Маргарита";
                            price[count] = 600;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "2")
                        {
                            name[count] = "Пицца Пепперони";
                            price[count] = 700;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "3")
                        {
                            name[count] = "Пицца Сырная";
                            price[count] = 600;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "4")
                        {
                            name[count] = "Пицца Мясная";
                            price[count] = 800;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор.");
                        }
                    }
                }
                else if (s == "3")
                {
                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Десерты");
                        Console.WriteLine("1) Тирамису - 200 руб.");
                        Console.WriteLine("2) Панна-котта - 300 руб.");
                        Console.WriteLine("3) Наполеон - 350 руб.");
                        Console.WriteLine("4) Медовик - 250 руб.");
                        Console.WriteLine("0) Назад к разделам");
                        Console.WriteLine("Выберите блюдо: ");

                        string i = Console.ReadLine();

                        if (i == "0")
                        {
                            break;
                        }

                        if (i == "1")
                        {
                            name[count] = "Тирамису";
                            price[count] = 200;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "2")
                        {
                            name[count] = "Панна-котта";
                            price[count] = 300;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "3")
                        {
                            name[count] = "Наполеон";
                            price[count] = 350;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "4")
                        {
                            name[count] = "Медовик";
                            price[count] = 250;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор.");
                        }
                    }
                }
                else if (s == "4")
                {
                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Салаты");
                        Console.WriteLine("1) Капрезе - 500 руб.");
                        Console.WriteLine("2) Цезарь - 400 руб.");
                        Console.WriteLine("3) Салат с креветками и рукколой - 600 руб.");
                        Console.WriteLine("0) Назад к разделам");
                        Console.WriteLine("Выберите блюдо: ");

                        string i = Console.ReadLine();

                        if (i == "0")
                        {
                            break;
                        }

                        if (i == "1")
                        {
                            name[count] = "Салат Капрезе";
                            price[count] = 500;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "2")
                        {
                            name[count] = "Салат Цезарь";
                            price[count] = 400;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "3")
                        {
                            name[count] = "Салат с креветками и рукколой";
                            price[count] = 600;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор.");
                        }
                    }
                }
                else if (s == "5")
                {
                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Напитки");
                        Console.WriteLine("Соки:");
                        Console.WriteLine("1) Мультифрукт 1л - 250 руб.");
                        Console.WriteLine("2) Яблочный 1л - 250 руб.");
                        Console.WriteLine("3) Виноградный 1л - 300 руб.");
                        Console.WriteLine("Лимонады:");
                        Console.WriteLine("4) Лимон-лайм 1л - 250 руб.");
                        Console.WriteLine("5) Апельсин 1л - 250 руб.");
                        Console.WriteLine("6) Манго-маракуйя 1л - 300 руб.");
                        Console.WriteLine("0) Назад к разделам");
                        Console.WriteLine("Выберите напиток: ");

                        string i = Console.ReadLine();

                        if (i == "0")
                        {
                            break;
                        }

                        if (i == "1")
                        {
                            name[count] = "Сок Мультифрукт 1л";
                            price[count] = 250;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "2")
                        {
                            name[count] = "Сок Яблочный 1л";
                            price[count] = 250;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "3")
                        {
                            name[count] = "Сок Виноградный 1л";
                            price[count] = 300;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "4")
                        {
                            name[count] = "Лимонад Лимон-лайм 1л";
                            price[count] = 250;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "5")
                        {
                            name[count] = "Лимонад Апельсин 1л";
                            price[count] = 250;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else if (i == "6")
                        {
                            name[count] = "Лимонад Манго-маракуйя 1л";
                            price[count] = 300;
                            count++;
                            Console.WriteLine("Добавлено");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор.");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Неверный раздел.");
                }
            }
            break;

        case "3":
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Ваш заказ");

                if (count == 0)
                {
                    Console.WriteLine("Корзина пуста.");
                }
                else
                {
                    int sum = 0;
                    for (int j = 0; j < count; j++)
                    {
                        Console.WriteLine($"{j + 1}. {name[j]} — {price[j]} руб.");
                        sum += price[j];
                    }
                    Console.WriteLine($"Итоговая сумма: {sum} руб.");
                }

                Console.WriteLine("1. Удалить позицию");
                Console.WriteLine("0. Назад в главное меню");
                Console.WriteLine("Ваш выбор: ");

                string k = Console.ReadLine();

                if (k == "0")
                {
                    break;
                }

                if (k == "1")
                {
                    if (count == 0)
                    {
                        Console.WriteLine("Нечего удалять.");
                    }
                    else
                    {
                        Console.WriteLine("Введите номер позиции для удаления: ");
                        int n = int.Parse(Console.ReadLine());
                        n = n - 1;

                        for (int j = n; j < count - 1; j++)
                        {
                            name[j] = name[j + 1];
                            price[j] = price[j + 1];
                        }

                        count--;
                        Console.WriteLine("Позиция удалена.");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод.");
                }
            }
            break;

        case "4":
            Console.WriteLine();
            Console.WriteLine("Оставить отзыв");
            Console.WriteLine("Оценка от 1 до 5 звезд: ");

            int r = int.Parse(Console.ReadLine());

            Console.WriteLine("Напишите ваш отзыв: ");
            Console.ReadLine();

            Console.WriteLine($"Ваша оценка: {r} звезд. Ваш отзыв отправлен.");
            break;

        case "5":
            Console.WriteLine();
            Console.WriteLine("Информация о ресторане");
            Console.WriteLine("Наш ресторан — это маленький уголок Италии в вашем городе. Был основан в 2016 году. Мы готовим по классическим рецептам, используем свежие продукты и стараемся, чтобы каждый гость чувствовал себя как в гостях у итальянской семьи.");
            Console.WriteLine("Часы работы:");
            Console.WriteLine("Пн-Чт: 10:00–23:00");
            Console.WriteLine("Пт-Сб: 10:00–01:00");
            Console.WriteLine("Вс: 11:00–22:00");
            Console.WriteLine("Адрес: Ул. Волгоградская 67");
            Console.WriteLine("Контакты: +7-904-452-72-25, Santamaria@gmail.com");
            Console.WriteLine("Календарь событий:");
            Console.WriteLine("Живая музыка: каждую пятницу в 20:00");
            Console.WriteLine("Мастер-класс: готовим пасту вместе с шефом (Суббота, 15:00)");
            Console.WriteLine("Записаться можно по телефону.");
            Console.WriteLine("Нажмите Enter, чтобы вернуться в главное меню...");
            Console.ReadLine();
            break;

        case "0":
            Console.WriteLine("Спасибо, что посетили ресторан Santa Maria! До свидания.");
            return;

        default:
            Console.WriteLine("Неверный ввод.");
            break;
    }
}