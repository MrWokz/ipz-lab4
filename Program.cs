// Лабораторна робота №4. Масиви та колекції у C#: структура даних і обробка списків.
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- 1. Масив і статистика ----------
Console.WriteLine("=== Масив int[5] ===");
int[] numbers = new int[5];
numbers[0] = 10; numbers[1] = 20; numbers[2] = 5; numbers[3] = 40; numbers[4] = 25;
for (int i = 0; i < numbers.Length; i++)
    Console.WriteLine($"numbers[{i}] = {numbers[i]}");

int sum = 0;
int max = numbers[0];
int min = numbers[0];
for (int i = 0; i < numbers.Length; i++)
{
    sum += numbers[i];
    if (numbers[i] > max) max = numbers[i];
    if (numbers[i] < min) min = numbers[i];
}
Console.WriteLine($"Сума = {sum}, середнє = {(double)sum / numbers.Length}, максимум = {max}, мінімум = {min}");

// Вихід за межі масиву
try
{
    Console.WriteLine(numbers[5]);
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine("Помилка доступу за межі масиву: " + ex.GetType().Name);
}

// ---------- 2. Масив рядків і foreach ----------
Console.WriteLine();
Console.WriteLine("=== Масив рядків ===");
string[] names = { "Anna", "Bohdan", "Ira" };
foreach (string name in names)
    Console.WriteLine("Hello, " + name);

// ---------- 3. List<T> ----------
Console.WriteLine();
Console.WriteLine("=== List<int> ===");
List<int> prices = new List<int>();
prices.Add(30); prices.Add(20); prices.Add(8); prices.Add(15); prices.Add(50);
Console.WriteLine("Count = " + prices.Count);
prices.Remove(8);
Console.WriteLine("Після Remove(8): " + string.Join(", ", prices) + $" (Count = {prices.Count})");

// ---------- 4. Пошук і фільтрація ----------
if (prices.Contains(20)) Console.WriteLine("Value found");
List<int> results = new List<int>();
foreach (int p in prices)
    if (p > 10) results.Add(p);
Console.WriteLine("Елементи більші за 10: " + string.Join(", ", results));

// ---------- 5. Додаткове: оцінки студента ----------
Console.WriteLine();
Console.WriteLine("=== Оцінки студента ===");
List<double> grades = new List<double> { 90, 85, 88, 82, 92 };
double total = 0;
foreach (double g in grades) total += g;
double average = total / grades.Count;
string verdict = average >= 90 ? "Excellent" : average >= 75 ? "Good" : average >= 60 ? "Satisfactory" : "Fail";
Console.WriteLine($"Average = {average:F1} — Grade: {verdict}");

// ======================= Самостійна робота =======================
Console.WriteLine();
Console.WriteLine("=== Самостійна: найменше значення в масиві ===");
int[] data = { 14, 3, 27, 9, 41 };
int smallest = data[0];
foreach (int d in data) if (d < smallest) smallest = d;
Console.WriteLine($"Масив: {string.Join(", ", data)}; найменше = {smallest}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: 10 випадкових чисел і Sort() ===");
var rnd = new Random(42); // фіксоване зерно, щоб результат повторювався
List<int> randoms = new List<int>();
for (int i = 0; i < 10; i++) randoms.Add(rnd.Next(1, 100));
Console.WriteLine("До сортування:    " + string.Join(", ", randoms));
randoms.Sort();
Console.WriteLine("Після сортування: " + string.Join(", ", randoms));

Console.WriteLine();
Console.WriteLine("=== Самостійна: сума парних у масиві ===");
int evenSum = 0;
foreach (int d in data) if (d % 2 == 0) evenSum += d;
Console.WriteLine($"Парні елементи {string.Join(", ", Array.FindAll(data, v => v % 2 == 0))}, сума = {evenSum}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: об'єднання двох списків ===");
List<int> first = new List<int> { 1, 2, 3 };
List<int> second = new List<int> { 4, 5, 6 };
List<int> merged = new List<int>(first);
merged.AddRange(second);
Console.WriteLine($"[{string.Join(", ", first)}] + [{string.Join(", ", second)}] = [{string.Join(", ", merged)}]");
