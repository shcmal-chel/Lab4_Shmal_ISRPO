//Задание 1.
// object[] mass = ["sword", "shield", "potion", "sword", "potion", "potion"];

//Задание 2.
// int[] points = [10, 20, 15, 30, 25];
// int result = 0;
// foreach (int point in points)
// {
//     result += point;
// }
// Console.WriteLine(result);

//Задание 3.
// int[] mass = [1, 2, 3, 4, 5];
// int max = mass[0];
// foreach (int i in mass)
// {
//     if (i > max)
//         max = i;
// }
// Console.WriteLine($"Максимальный элемент: {max}");

//Задание 4.
// int[] numbers = [1, 2, 3, 4, 5];
// int chet = 0;
// int nechet = 0;
// foreach (int n in numbers)
// {
//     if (n % 2 == 0) 
//         chet++;
//     else 
//         nechet++;
// }
// Console.WriteLine($"{chet} четных, {nechet} нечетных.");

//Задание 5.
// int[] mass =  [120, 95, 110, 105, 100];
// int min = mass[0];
// foreach (int i in mass)
// {
//     if (i < min)
//         min = i;
// }
// Console.WriteLine($"Самое быстрое время: {min} с.");

//Задание 6.
// object[] game = ["win", "loss", "win", "win", "loss"];
// int win = 0;
// int loss = 0;
// foreach (var gameItem in game)
// {
//     if (gameItem == "win")
//         win++;
//     else
//         loss++;
// }
// Console.WriteLine($"{win} победы и {loss} поражения.");

//Задание 7.
// int[] numbers = [15, 20, 25, 30, 10];
// int result = 0;
// foreach (int i in numbers)
// {
//     result += i;
// }
// Console.WriteLine($"Среднее кол-во очков: {result / numbers.Count()}");

//Задание 8.
// string[] inventory = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
// for (int i = 0; i < inventory.Length; i++)
// {
//     if (inventory[i] == "Ласточка")
//         inventory[i] = "Кошка";
// }
// foreach (string item in inventory)
//             Console.Write(item + " ");

//Задание 9.
// string[] heroes = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
// string[] roles = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
// for (int i = 0; i < heroes.Length; i++)
// {
//     Console.WriteLine($"{roles[i]}: {heroes[i]}");
// }
