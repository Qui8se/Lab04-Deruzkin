// Шаг 1

// int age = 21;
// if (age >= 21) {
//     Console.WriteLine("Доступ разрешён");
// }
// Console.WriteLine("Программа продолжает работу");


// Шаг 2

// int age = 15;
// if (age >= 18) {
//     Console.WriteLine("Доступ разрешён");
// }
// else
// {
//     Console.WriteLine("Доступ запрещен");
//     Console.WriteLine($"До совершеннолетия осталось: {18 - age} года");
// }




// Шаг 3

int age = 70;
if (age <13)
{
    Console.WriteLine("Ребенок");
}
else if(age < 18)
{
    Console.WriteLine("Подросток");
}else if (age >= 60)
{
    Console.WriteLine("Пенсионер");
}
else
{
    Console.WriteLine("Взрослый");
}



// Шаг 4

// int age = 16;
// double height = 1.4;
// bool adult = true;

// if ((age >= 14 && height >= 1.5) || (height < 1.5 && adult))
// {
//     Console.WriteLine("Можно кататься");
// }
// else
// {
//     Console.WriteLine("Пока нельзя");
// }




// Самочтоятельные задания

// Задача А

// Console.WriteLine("Введите число: ");
// int n = int.Parse(Console.ReadLine());

// if (n % 2 == 0)
// {
//     Console.WriteLine("Четное");
// }
// else
// {
//     Console.WriteLine("Нечетное");
// }




// Задача Б 

// Console.WriteLine("Введите число: ");
// int n = int.Parse(Console.ReadLine());

// if (n == 5)
// {
//     Console.WriteLine("Отлично");
// }
// else if(n == 4)
// {
//     Console.WriteLine("Хорошо");
// }
// else if(n == 3)
// {
//     Console.WriteLine("Удовлетворительно");
// }
// else if (n == 2)
// {
//     Console.WriteLine("Неудовлетьворительно");
// }
// else
// {
//     Console.WriteLine("Неверная оценка");
// }




// Индивидуальный вариант

// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname)) {
// Console.WriteLine("Фамилия не введена. Завершение работы.");
// return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
// .OrderBy(_ => rnd.Next())
// .Take(2)
// .OrderBy(x => x)
// .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");


// Вариант 9

// Console.WriteLine("Игрок 1: камень, ножницы или бумага?: ");
// char s = char.Parse(Console.ReadLine());

// Console.WriteLine("Игрок 2: камень, ножницы или бумага?: ");
// char a = char.Parse(Console.ReadLine());

// if ((s != 'К' && s != 'Н' && s != 'Б') || (a != 'К' && a != 'Н' && a != 'Б'))
// {
//     Console.WriteLine("Ошибка ввода");
// }
// else if (s == a)
// {
//     Console.WriteLine("Ничья");
// }
// else if ((s == 'К' && a == 'Н') || 
//          (s == 'Н' && a == 'Б') || 
//          (s == 'Б' && a == 'К'))
// {
//     Console.WriteLine("Победил первый игрок");
// }
// else
// {
//     Console.WriteLine("Победил второй игрок");
// }



// Вариант 10

// Console.Write("Введите возраст пассажира: ");
// int age = int.Parse(Console.ReadLine());

// Console.Write("Введите тип места (плацкарт, купе, св): ");
// string s = Console.ReadLine();

// double a = 0;

// if (s == "плацкарт")
// {
//     a = 1000;
// }
// else if (s == "купе")
// {
//     a = 2000;
// }
// else if (s == "св")
// {
//     a = 3000;
// }
// else
// {
//     Console.WriteLine("Ошибка: неверное место");
//     return;
// }
// if (age < 10)
// {
//     a = a / 2; // Скидка 50% (делим на 2)
// }
// else if (age >= 18 && age <= 25)
// {
//     a = a - (a * 0.3); // Скидка 30% (вычитаем 30% от цены)
// }
// else if (age >= 60)
// {
//     a = a - (a * 0.4); // Скидка 40% (вычитаем 40%)
// }

// Console.WriteLine($"Итоговая стоимость билета: {a} руб.");