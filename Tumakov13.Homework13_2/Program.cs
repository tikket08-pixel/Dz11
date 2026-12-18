using System;
using System.Text;
using Tumakov13.Homework13_1;

namespace Tumakov13.Homework13_2
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Домашнее задание 13.2. Класс Buildings: массив из 10 зданий и индексатор");
            Console.WriteLine("Описание: класс Buildings содержит массив из 10 объектов Building; индексатор buildings[i] возвращает здание по его номеру (от 0 до 9) и позволяет заменить его.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            Buildings buildings = new Buildings();
            Console.WriteLine("Всего мест в массиве: " + buildings.Count);

            for (int i = 0; i < buildings.Count; i++)
            {
                double height = 15 + i * 3.5;
                int floors = 5 + i;
                int apartments = 40 + i * 10;
                int entrances = 1 + i % 4;
                buildings[i] = new Building(height, floors, apartments, entrances);
            }
            Console.WriteLine();

            Console.WriteLine("Все здания, полученные через индексатор buildings[i]:");
            for (int i = 0; i < buildings.Count; i++)
            {
                Building building = buildings[i];
                Console.WriteLine("  [" + i + "] Здание #" + building.Id + ": высота " + building.Height + " м, этажей " + building.Floors + ", квартир " + building.Apartments + ", подъездов " + building.Entrances);
            }
            Console.WriteLine();

            Console.WriteLine("Обращение к отдельным зданиям по номеру:");
            Building third = buildings[2];
            Console.WriteLine("  buildings[2]: здание #" + third.Id + ", высота " + third.Height + " м, квартир " + third.Apartments);
            Building last = buildings[9];
            Console.WriteLine("  buildings[9]: здание #" + last.Id + ", высота " + last.Height + " м, квартир " + last.Apartments);
            Console.WriteLine();

            Console.WriteLine("Замена здания через индексатор:");
            buildings[0] = new Building(50, 16, 160, 4);
            Building replaced = buildings[0];
            Console.WriteLine("  Новое buildings[0]: здание #" + replaced.Id + ", высота " + replaced.Height + " м, этажей " + replaced.Floors);
            Console.WriteLine();

            Console.WriteLine("Проверка неверных номеров:");
            try
            {
                Building building = buildings[10];
                Console.WriteLine("  " + building.Id);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("  buildings[10]: " + ex.Message);
            }

            try
            {
                Building building = buildings[-1];
                Console.WriteLine("  " + building.Id);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("  buildings[-1]: " + ex.Message);
            }
        }
    }
}
