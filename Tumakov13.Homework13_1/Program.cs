using System;
using System.Text;

namespace Tumakov13.Homework13_1
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Домашнее задание 13.1. Свойства класса Building (здание из домашнего задания 7.1)");
            Console.WriteLine("Описание: методы Get... и Set... класса Building заменены свойствами: Id доступно только для чтения, Height, Floors, Apartments и Entrances — для чтения и записи с проверкой значений.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            Building first = new Building(30, 10, 100, 4);
            Console.WriteLine("Здание, созданное конструктором:");
            first.Print();
            Console.WriteLine();

            Building second = new Building();
            second.Height = 15;
            second.Floors = 5;
            second.Apartments = 40;
            second.Entrances = 2;
            Console.WriteLine("Здание, заполненное через свойства:");
            second.Print();
            Console.WriteLine();

            Console.WriteLine("Чтение значений через свойства:");
            Console.WriteLine("  Id = " + second.Id);
            Console.WriteLine("  Height = " + second.Height);
            Console.WriteLine("  Floors = " + second.Floors);
            Console.WriteLine("  Apartments = " + second.Apartments);
            Console.WriteLine("  Entrances = " + second.Entrances);
            Console.WriteLine();

            Console.WriteLine("Изменение свойств:");
            second.Height = 18.5;
            second.Apartments = 50;
            Console.WriteLine("  Новое значение Height: " + second.Height);
            Console.WriteLine("  Новое значение Apartments: " + second.Apartments);
            Console.WriteLine();

            Console.WriteLine("Проверка защиты свойств (некорректные значения не записываются):");
            Building third = new Building();
            third.Height = -10;
            third.Floors = 0;
            third.Apartments = -5;
            third.Entrances = 0;
            Console.WriteLine("  После попытки записать некорректные значения:");
            Console.WriteLine("  Height = " + third.Height + ", Floors = " + third.Floors + ", Apartments = " + third.Apartments + ", Entrances = " + third.Entrances);

            third.Height = 10;
            third.Floors = 1;
            third.Apartments = 10;
            third.Entrances = 1;
            third.Print();
            Console.WriteLine();

            Building fourth = new Building(27.5, 9, 72, 3);
            Console.WriteLine("Ещё одно здание (Id генерируется автоматически):");
            fourth.Print();
        }
    }
}
