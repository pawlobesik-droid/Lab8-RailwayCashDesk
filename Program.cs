using System.Globalization;
using System.Text;
using Lab8.Railway;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("uk-UA");

RailwayCashDesk cashDesk = CreateCashDesk();
int nextWagonId = 8;

while (true)
{
    DrawHeader("ЗАЛІЗНИЧНА КАСА");
    Console.WriteLine("Продаж та бронювання проїзних квитків на потяги");
    Console.WriteLine();
    PrintMenu("Головне меню", new[]
    {
        "1. Управління поїздами",
        "2. Управління вагонами",
        "3. Управління бронюваннями",
        "4. Пошук",
        "0. Вихід"
    });

    switch (ReadInt("Оберіть розділ", 0, 4))
    {
        case 1:
            TrainMenu();
            break;
        case 2:
            WagonMenu();
            break;
        case 3:
            BookingMenu();
            break;
        case 4:
            SearchMenu();
            break;
        case 0:
            return;
    }
}

void TrainMenu()
{
    while (true)
    {
        DrawHeader("УПРАВЛІННЯ ПОЇЗДАМИ");
        PrintMenu("Оберіть дію", new[]
        {
            "1. Додати поїзд",
            "2. Видалити поїзд",
            "3. Переглянути всі поїзди",
            "4. Переглянути дані конкретного поїзда",
            "5. Переглянути вагони поїзда з відсотками заброньованих місць",
            "0. Назад"
        });

        switch (ReadInt("Ваш вибір", 0, 5))
        {
            case 1:
                Execute(AddTrain);
                break;
            case 2:
                Execute(RemoveTrain);
                break;
            case 3:
                DrawHeader("УСІ ПОЇЗДИ");
                PrintTrains(cashDesk.Trains);
                Pause();
                break;
            case 4:
                Execute(ShowTrainDetails);
                break;
            case 5:
                Execute(ShowTrainWagons);
                break;
            case 0:
                return;
        }
    }
}

void WagonMenu()
{
    while (true)
    {
        DrawHeader("УПРАВЛІННЯ ВАГОНАМИ");
        PrintMenu("Оберіть дію", new[]
        {
            "1. Додати вагон до поїзда",
            "2. Видалити вагон з поїзда",
            "3. Переглянути зайняті/не зайняті місця вагона",
            "0. Назад"
        });

        switch (ReadInt("Ваш вибір", 0, 3))
        {
            case 1:
                Execute(AddWagon);
                break;
            case 2:
                Execute(RemoveWagon);
                break;
            case 3:
                Execute(ShowWagonSeats);
                break;
            case 0:
                return;
        }
    }
}

void BookingMenu()
{
    while (true)
    {
        DrawHeader("УПРАВЛІННЯ БРОНЮВАННЯМИ");
        PrintMenu("Оберіть дію", new[]
        {
            "1. Додати бронювання",
            "2. Відмінити бронювання",
            "3. Змінити бронювання",
            "4. Переглянути інформацію про бронювання",
            "5. Переглянути всі бронювання",
            "0. Назад"
        });

        switch (ReadInt("Ваш вибір", 0, 5))
        {
            case 1:
                Execute(AddBooking);
                break;
            case 2:
                Execute(CancelBooking);
                break;
            case 3:
                Execute(ChangeBooking);
                break;
            case 4:
                Execute(ShowBookingDetails);
                break;
            case 5:
                DrawHeader("УСІ БРОНЮВАННЯ");
                PrintBookings(cashDesk.Bookings);
                Pause();
                break;
            case 0:
                return;
        }
    }
}

void SearchMenu()
{
    while (true)
    {
        DrawHeader("ПОШУК");
        PrintMenu("Оберіть дію", new[]
        {
            "1. Пошук по ключовому слову серед поїздів",
            "2. Пошук броні по даті бронювання",
            "0. Назад"
        });

        switch (ReadInt("Ваш вибір", 0, 2))
        {
            case 1:
                DrawHeader("ПОШУК ПОЇЗДІВ");
                PrintTrains(cashDesk.SearchTrains(ReadText("Ключове слово")).ToList());
                Pause();
                break;
            case 2:
                DrawHeader("ПОШУК БРОНІ ЗА ДАТОЮ");
                PrintBookings(cashDesk.SearchBookingsByDate(ReadDate("Дата бронювання")).ToList());
                Pause();
                break;
            case 0:
                return;
        }
    }
}

void AddTrain()
{
    DrawHeader("ДОДАТИ ПОЇЗД");
    Train train = cashDesk.AddTrain(
        ReadText("Номер поїзда"),
        ReadText("Назва поїзда"),
        ReadText("Станція відправлення"),
        ReadText("Станція прибуття"),
        ReadDateTime("Дата і час відправлення"));
    Console.WriteLine($"Поїзд додано: {FormatTrain(train)}");
    Pause();
}

void RemoveTrain()
{
    DrawHeader("ВИДАЛИТИ ПОЇЗД");
    PrintTrains(cashDesk.Trains);
    cashDesk.RemoveTrain(ReadInt("ID поїзда", 1));
    Console.WriteLine("Поїзд видалено.");
    Pause();
}

void ShowTrainDetails()
{
    DrawHeader("ДАНІ ПОЇЗДА");
    Train train = SelectTrain();
    Console.WriteLine(FormatTrain(train));
    Console.WriteLine($"Вагонів: {train.Wagons.Count}");
    Console.WriteLine($"Усього місць: {train.TotalSeats}");
    Console.WriteLine($"Заброньовано: {train.ReservedSeats}");
    Console.WriteLine($"Відсоток бронювання: {train.ReservedPercent:F1}%");
    Pause();
}

void ShowTrainWagons()
{
    DrawHeader("ВАГОНИ ПОЇЗДА");
    PrintWagons(SelectTrain());
    Pause();
}

void AddWagon()
{
    DrawHeader("ДОДАТИ ВАГОН");
    Train train = SelectTrain();
    int number = ReadInt("Номер вагона", 1);
    int seatCount = ReadInt("Кількість місць", 1, 120);
    train.AddWagon(new Wagon(nextWagonId++, number, seatCount, ReadSeatClass()));
    Console.WriteLine("Вагон додано.");
    Pause();
}

void RemoveWagon()
{
    DrawHeader("ВИДАЛИТИ ВАГОН");
    Train train = SelectTrain();
    PrintWagons(train);
    train.RemoveWagon(ReadInt("Номер вагона", 1));
    Console.WriteLine("Вагон видалено.");
    Pause();
}

void ShowWagonSeats()
{
    DrawHeader("МІСЦЯ ВАГОНА");
    Train train = SelectTrain();
    PrintWagons(train);
    PrintSeats(train.GetWagon(ReadInt("Номер вагона", 1)));
    Pause();
}

void AddBooking()
{
    DrawHeader("ДОДАТИ БРОНЮВАННЯ");
    Train train = SelectTrain();
    PrintWagons(train);
    int wagonNumber = ReadInt("Номер вагона", 1);
    PrintSeats(train.GetWagon(wagonNumber));
    Booking booking = cashDesk.AddBooking(
        ReadText("ПІБ пасажира"),
        ReadPhone("Телефон пасажира"),
        train.Id,
        wagonNumber,
        ReadInt("Номер місця", 1),
        ReadDate("Дата бронювання"));
    Console.WriteLine($"Бронювання додано: {FormatBooking(booking)}");
    Pause();
}

void CancelBooking()
{
    DrawHeader("ВІДМІНИТИ БРОНЮВАННЯ");
    PrintBookings(cashDesk.Bookings);
    cashDesk.CancelBooking(ReadInt("ID бронювання", 1));
    Console.WriteLine("Бронювання відмінено.");
    Pause();
}

void ChangeBooking()
{
    DrawHeader("ЗМІНИТИ БРОНЮВАННЯ");
    PrintBookings(cashDesk.Bookings);
    Booking booking = cashDesk.GetBooking(ReadInt("ID бронювання", 1));
    PrintMenu("Що змінити", new[]
    {
        "1. Дані пасажира",
        "2. Місце",
        "3. Дані пасажира і місце"
    });
    int choice = ReadInt("Ваш вибір", 1, 3);

    if (choice is 1 or 3)
    {
        booking.ChangePassenger(ReadText("Нове ПІБ пасажира"), ReadPhone("Новий телефон"));
    }

    if (choice is 2 or 3)
    {
        PrintWagons(booking.Train);
        int wagonNumber = ReadInt("Новий номер вагона", 1);
        PrintSeats(booking.Train.GetWagon(wagonNumber));
        cashDesk.ChangeBookingSeat(booking.Id, wagonNumber, ReadInt("Новий номер місця", 1));
    }

    Console.WriteLine($"Бронювання змінено: {FormatBooking(booking)}");
    Pause();
}

void ShowBookingDetails()
{
    DrawHeader("ІНФОРМАЦІЯ ПРО БРОНЮВАННЯ");
    PrintBookings(cashDesk.Bookings);
    Booking booking = cashDesk.GetBooking(ReadInt("ID бронювання", 1));
    Console.WriteLine(FormatBooking(booking));
    Console.WriteLine($"Маршрут: {booking.Train.From} -> {booking.Train.To}");
    Console.WriteLine($"Відправлення: {booking.Train.DepartureTime:dd.MM.yyyy HH:mm}");
    Console.WriteLine($"Клас вагона: {DisplaySeatClass(booking.Wagon.SeatClass)}");
    Pause();
}

Train SelectTrain()
{
    PrintTrains(cashDesk.Trains);
    return cashDesk.GetTrain(ReadInt("ID поїзда", 1));
}

void PrintTrains(IReadOnlyCollection<Train> trains)
{
    if (trains.Count == 0)
    {
        Console.WriteLine("Поїздів не знайдено.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"{"ID",-4} {"Номер",-8} {"Назва",-22} {"Маршрут",-24} {"Відправлення",-18} {"Бронь"}");
    Console.WriteLine(new string('-', 90));

    foreach (Train train in trains)
    {
        Console.WriteLine($"{train.Id,-4} {train.Number,-8} {Short(train.Name, 21),-22} {Short($"{train.From} -> {train.To}", 23),-24} {train.DepartureTime:dd.MM.yyyy HH:mm}   {train.ReservedPercent:F1}%");
    }

    Console.WriteLine();
}

void PrintWagons(Train train)
{
    if (train.Wagons.Count == 0)
    {
        Console.WriteLine("У цього поїзда немає вагонів.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"Поїзд {train.Number} \"{train.Name}\"");
    Console.WriteLine($"{"Вагон",-8} {"Клас",-12} {"Усього",-8} {"Зайнято",-8} {"Вільно",-8} {"Бронь"}");
    Console.WriteLine(new string('-', 62));

    foreach (Wagon wagon in train.Wagons)
    {
        Console.WriteLine($"{wagon.Number,-8} {DisplaySeatClass(wagon.SeatClass),-12} {wagon.SeatCount,-8} {wagon.ReservedSeats,-8} {wagon.FreeSeats,-8} {wagon.ReservedPercent:F1}%");
    }

    Console.WriteLine();
}

void PrintSeats(Wagon wagon)
{
    Console.WriteLine();
    Console.WriteLine($"Вагон {wagon.Number}, клас {DisplaySeatClass(wagon.SeatClass)}. [05] - вільно, [05*] - заброньовано.");

    for (int index = 0; index < wagon.Seats.Count; index++)
    {
        Seat seat = wagon.Seats[index];
        Console.Write($"[{seat.Number,2}{(seat.IsReserved ? "*" : " ")}] ");

        if ((index + 1) % 8 == 0)
        {
            Console.WriteLine();
        }
    }

    Console.WriteLine();
    Console.WriteLine();
}

void PrintBookings(IReadOnlyCollection<Booking> bookings)
{
    if (bookings.Count == 0)
    {
        Console.WriteLine("Бронювань не знайдено.");
        return;
    }

    Console.WriteLine();

    foreach (Booking booking in bookings)
    {
        Console.WriteLine(FormatBooking(booking));
    }

    Console.WriteLine();
}

SeatClass ReadSeatClass()
{
    PrintMenu("Клас вагона", new[]
    {
        "1. Плацкарт",
        "2. Купе",
        "3. Люкс",
        "4. Інтерсіті"
    });

    return ReadInt("Оберіть клас", 1, 4) switch
    {
        1 => SeatClass.Platskart,
        2 => SeatClass.Coupe,
        3 => SeatClass.Lux,
        _ => SeatClass.Intercity
    };
}

string ReadText(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        string value = Clean(Console.ReadLine());

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("Поле не може бути порожнім. Введіть значення ще раз.");
    }
}

string ReadPhone(string prompt)
{
    while (true)
    {
        string phone = ReadText(prompt);
        string normalized = new(phone.Where(char.IsDigit).ToArray());

        if (!normalized.StartsWith('7'))
        {
            return phone;
        }

        Console.WriteLine("це зрада: номер російського формату. Введіть інший номер.");
    }
}

int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        string value = Clean(Console.ReadLine());

        if (int.TryParse(value, out int number) && number >= min && number <= max)
        {
            return number;
        }

        string range = min == int.MinValue && max == int.MaxValue
            ? "ціле число"
            : max == int.MaxValue
                ? $"ціле число від {min}"
                : $"ціле число від {min} до {max}";
        Console.WriteLine($"Некоректний ввід. Введіть {range}.");
    }
}

DateOnly ReadDate(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt} (дд.мм.рррр): ");

        if (DateOnly.TryParseExact(Clean(Console.ReadLine()), "dd.MM.yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateOnly date))
        {
            return date;
        }

        Console.WriteLine("Некоректна дата. Приклад: 12.05.2026");
    }
}

DateTime ReadDateTime(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt} (дд.мм.рррр гг:хх): ");

        if (DateTime.TryParseExact(Clean(Console.ReadLine()), "dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime dateTime))
        {
            return dateTime;
        }

        Console.WriteLine("Некоректні дата або час. Приклад: 12.05.2026 18:30");
    }
}

void Execute(Action action)
{
    while (true)
    {
        try
        {
            action();
            return;
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or ArgumentOutOfRangeException)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Помилка: {TranslateError(exception.Message)}");
            Console.ResetColor();
            Console.WriteLine("1. Спробувати ще раз");
            Console.WriteLine("0. Повернутися назад");

            if (ReadInt("Ваш вибір", 0, 1) == 0)
            {
                return;
            }
        }
    }
}

void DrawHeader(string title)
{
    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(new string('=', 92));
    Console.WriteLine(title);
    Console.WriteLine(new string('=', 92));
    Console.ResetColor();
    Console.WriteLine();
}

void PrintMenu(string title, IEnumerable<string> items)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(title);
    Console.ResetColor();
    Console.WriteLine(new string('-', 92));

    foreach (string item in items)
    {
        Console.WriteLine($"  {item}");
    }

    Console.WriteLine(new string('-', 92));
}

void Pause()
{
    Console.WriteLine();
    Console.Write("Натисніть будь-яку клавішу для продовження...");

    if (Console.IsInputRedirected)
    {
        Console.ReadLine();
    }
    else
    {
        Console.ReadKey(intercept: true);
    }
}

string FormatTrain(Train train)
{
    return $"#{train.Id} | Поїзд {train.Number} \"{train.Name}\" | {train.From} -> {train.To} | {train.DepartureTime:dd.MM.yyyy HH:mm}";
}

string FormatBooking(Booking booking)
{
    string status = booking.Status == BookingStatus.Active ? "Активне" : "Скасоване";
    return $"Бронь #{booking.Id} | {booking.PassengerName}, {booking.PassengerPhone} | поїзд {booking.Train.Number}, вагон {booking.Wagon.Number}, місце {booking.Seat.Number} | {booking.BookingDate:dd.MM.yyyy} | {status}";
}

string DisplaySeatClass(SeatClass seatClass)
{
    return seatClass switch
    {
        SeatClass.Platskart => "Плацкарт",
        SeatClass.Coupe => "Купе",
        SeatClass.Lux => "Люкс",
        SeatClass.Intercity => "Інтерсіті",
        _ => seatClass.ToString()
    };
}

string TranslateError(string message)
{
    return message switch
    {
        "Cannot remove a wagon with reserved seats." => "Вагон не можна видалити, бо в ньому є заброньовані місця.",
        "Selected seat is already reserved." => "Обране місце вже заброньоване.",
        "Cannot remove a train with active bookings." => "Поїзд не можна видалити, бо на нього є активні бронювання.",
        "A wagon with this number already exists." => "Вагон з таким номером уже існує.",
        "Train with this number already exists." => "Поїзд з таким номером уже існує.",
        "Train was not found." => "Поїзд не знайдено.",
        "Wagon was not found." => "Вагон не знайдено.",
        "Seat was not found." => "Місце не знайдено.",
        "Booking was not found." => "Бронювання не знайдено.",
        "Cancelled booking cannot be changed." => "Скасоване бронювання не можна змінювати.",
        _ => message
    };
}

string Short(string text, int length)
{
    return text.Length <= length ? text : text[..(length - 1)] + "...";
}

string Clean(string? value)
{
    return (value ?? string.Empty).Trim().Trim('\uFEFF');
}

RailwayCashDesk CreateCashDesk()
{
    RailwayCashDesk office = new();

    Train kyivLviv = office.AddTrain("743К", "Столичний експрес", "Київ", "Львів", new DateTime(2026, 5, 13, 7, 15, 0));
    kyivLviv.AddWagon(new Wagon(1, 1, 24, SeatClass.Intercity));
    kyivLviv.AddWagon(new Wagon(2, 2, 36, SeatClass.Coupe));
    kyivLviv.AddWagon(new Wagon(3, 3, 54, SeatClass.Platskart));

    Train odesaKharkiv = office.AddTrain("092Ш", "Чорноморець", "Одеса", "Харків", new DateTime(2026, 5, 13, 20, 40, 0));
    odesaKharkiv.AddWagon(new Wagon(4, 1, 18, SeatClass.Lux));
    odesaKharkiv.AddWagon(new Wagon(5, 2, 36, SeatClass.Coupe));

    Train dniproKyiv = office.AddTrain("732П", "Дніпровський", "Дніпро", "Київ", new DateTime(2026, 5, 14, 6, 5, 0));
    dniproKyiv.AddWagon(new Wagon(6, 1, 48, SeatClass.Intercity));
    dniproKyiv.AddWagon(new Wagon(7, 2, 48, SeatClass.Intercity));

    office.AddBooking("Іваненко Марія Петрівна", "+380671112233", kyivLviv.Id, 1, 4, new DateOnly(2026, 5, 12));
    office.AddBooking("Петренко Олег Андрійович", "+380501234567", kyivLviv.Id, 2, 12, new DateOnly(2026, 5, 12));
    office.AddBooking("Коваль Софія Ігорівна", "+380931010101", odesaKharkiv.Id, 1, 2, new DateOnly(2026, 5, 11));
    office.AddBooking("Мельник Назар Богданович", "+380991234321", dniproKyiv.Id, 2, 16, new DateOnly(2026, 5, 12));

    return office;
}
