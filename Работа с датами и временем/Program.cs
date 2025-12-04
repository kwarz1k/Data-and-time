////1
//Console.Write("Часы: ");
//int h = int.Parse(Console.ReadLine());
//Console.Write("Минуты: ");
//int m = int.Parse(Console.ReadLine());
//Console.Write("Секунды: ");
//int s = int.Parse(Console.ReadLine());
//Console.Write("Миллисекунды: ");
//int ms = int.Parse(Console.ReadLine());
//TimeOnly time = new TimeOnly(h, m, s, ms);
//Console.WriteLine($"Время: {time}");

////2
//Console.WriteLine("Введите дату (формат: yyyy-MM-dd)");
//DateTime date = DateTime.Parse(Console.ReadLine());
//if (DateTime.IsLeapYear(date.Year))
//    Console.WriteLine("Год високосный, поздравляю!");
//else
//{
//    Console.WriteLine("Год не високосный, ничего страшного.");
//    int years = 1;
//    while (!DateTime.IsLeapYear(date.Year + years))
//        years++;
//    Console.WriteLine($"Лет до ближайшего високосного года: {years}");
//}