using System;

namespace CarShowroomLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Початок програми
            // Налаштування кодування для коректного відображення кирилиці
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Лабораторна робота №1. Студент: Фурик Кирило. Група: КН-21";

            // 2. Ініціалізація змінних (назви та ціни)
            string car1 = "Tesla Model 3";
            double p1 = 35000.00;

            string car2 = "BMW X5";
            double p2 = 65000.50;

            string car3 = "Audi A4";
            double p3 = 42000.00;

            string car4 = "Toyota RAV4";
            double p4 = 30500.25;

            string car5 = "Ford Mustang";
            double p5 = 55000.00;

            // Змінні для кількості (unit) та вартості (cost)
            double unit1, unit2, unit3, unit4, unit5;
            double cost1, cost2, cost3, cost4, cost5;
            double sum, discount, discountT, total;

            // 3. Вивести меню товарів
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("         АВТОСАЛОН 'DREAM CARS' - ПРАЙС         ");
            Console.WriteLine("==================================================");
            Console.ResetColor();

            Console.WriteLine($"1. {car1}\t - ${p1}");
            Console.WriteLine($"2. {car2}\t\t - ${p2}");
            Console.WriteLine($"3. {car3}\t\t - ${p3}");
            Console.WriteLine($"4. {car4}\t - ${p4}");
            Console.WriteLine($"5. {car5}\t - ${p5}");
            Console.WriteLine("--------------------------------------------------");

            // 4. Отримати від користувача дані (кількість)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nВведіть кількість автомобілів для замовлення:");
            Console.ResetColor();

            Console.Write($"Кількість {car1}: ");
            unit1 = Convert.ToDouble(Console.ReadLine());

            Console.Write($"Кількість {car2}: ");
            unit2 = Convert.ToDouble(Console.ReadLine());

            Console.Write($"Кількість {car3}: ");
            unit3 = Convert.ToDouble(Console.ReadLine());

            Console.Write($"Кількість {car4}: ");
            unit4 = Convert.ToDouble(Console.ReadLine());

            Console.Write($"Кількість {car5}: ");
            unit5 = Convert.ToDouble(Console.ReadLine());

            // 5. Обчислити вартість кожної позиції
            cost1 = p1 * unit1;
            cost2 = p2 * unit2;
            cost3 = p3 * unit3;
            cost4 = p4 * unit4;
            cost5 = p5 * unit5;

            // 6. Підсумувати загальну суму до знижки
            sum = cost1 + cost2 + cost3 + cost4 + cost5;

            // 7. Згенерувати випадкову знижку (від 0% до 20%)
            // new Random().NextDouble() повертає число від 0.0 до 1.0
            discount = new Random().NextDouble() * 0.20;

            // Переводимо знижку у відсотки для відображення
            discountT = Math.Round(discount * 100, 0);

            // 8. Обчислити кінцеву суму з урахуванням знижки та округлити
            double discountValue = sum * discount; // Сума знижки у грошах
            total = sum - discountValue;
            total = Math.Round(total, 2);

            // 9. Вивести повну деталізацію замовлення
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("============== ВАШ ЧЕК ==============");
            Console.ResetColor();

            // Виводимо тільки ті позиції, де кількість > 0
            if (unit1 > 0) Console.WriteLine($"{car1} (x{unit1}) \t: ${Math.Round(cost1, 2)}");
            if (unit2 > 0) Console.WriteLine($"{car2} (x{unit2}) \t\t: ${Math.Round(cost2, 2)}");
            if (unit3 > 0) Console.WriteLine($"{car3} (x{unit3}) \t\t: ${Math.Round(cost3, 2)}");
            if (unit4 > 0) Console.WriteLine($"{car4} (x{unit4}) \t: ${Math.Round(cost4, 2)}");
            if (unit5 > 0) Console.WriteLine($"{car5} (x{unit5}) \t: ${Math.Round(cost5, 2)}");

            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Сума без знижки: \t${Math.Round(sum, 2)}");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Ваша знижка ({discountT}%): \t-${Math.Round(discountValue, 2)}");
            Console.ResetColor();

            Console.WriteLine("-------------------------------------");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"ДО СПЛАТИ: \t\t${total}");
            Console.ResetColor();
            Console.WriteLine("=====================================");

            Console.WriteLine("\nЗамовлення сформовано для студента: Фурик Кирило (КН-21)");

            // 10. Кінець програми
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}