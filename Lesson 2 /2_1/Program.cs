// Напишите программу, которая принимает на вход трехзначное число
// и удаляет вторую цифру этого числа
Console.WriteLine("Enter a number");
int a = int.Parse(Console.ReadLine()!);
Console.WriteLine(a / 100 * 10 + a % 10);