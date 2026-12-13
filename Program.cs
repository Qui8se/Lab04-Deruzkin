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

// int age = 70;
// if (age <13)
// {
//     Console.WriteLine("Ребенок");
// }
// else if(age < 18)
// {
//     Console.WriteLine("Подросток");
// }else if (age >= 60)
// {
//     Console.WriteLine("Пенсионер");
// }
// else
// {
//     Console.WriteLine("Взрослый");
// }



// Шаг 4

int age = 16;
double height = 1.4;
bool adult = true;

if ((age >= 14 && height >= 1.5) || (height < 1.5 && adult))
{
    Console.WriteLine("Можно кататься");
}
else
{
    Console.WriteLine("Пока нельзя");
}