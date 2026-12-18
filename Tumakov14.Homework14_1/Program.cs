using System;
using System.Text;
using Tumakov13.Homework13_1;
using Tumakov14.Attributes;

namespace Tumakov14.Homework14_1
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Домашнее задание 14.1. Пользовательский атрибут DeveloperOrganizationAttribute");
            Console.WriteLine("Описание: атрибут хранит имя разработчика и название организации и применён к классу Building из домашнего задания 13.1.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            Building building = new Building(25, 8, 80, 3);
            Console.WriteLine("Проверка класса Building из домашнего задания 13.1:");
            building.Print();
            Console.WriteLine();

            Type buildingType = typeof(Building);
            object[] attributes = buildingType.GetCustomAttributes(typeof(DeveloperOrganizationAttribute), false);
            Console.WriteLine("Атрибуты DeveloperOrganizationAttribute класса Building (найдено: " + attributes.Length + "):");
            if (attributes.Length == 0)
            {
                Console.WriteLine("  Атрибут не найден.");
            }
            else
            {
                for (int i = 0; i < attributes.Length; i++)
                {
                    DeveloperOrganizationAttribute attribute = (DeveloperOrganizationAttribute)attributes[i];
                    Console.WriteLine("  [" + i + "] Разработчик: " + attribute.DeveloperName + " | Организация: " + attribute.OrganizationName);
                }
            }
        }
    }
}
