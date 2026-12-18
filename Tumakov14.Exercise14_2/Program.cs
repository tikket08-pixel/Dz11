using System;
using System.Text;
using Tumakov14.Attributes;

namespace Tumakov14.Exercise14_2
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Упражнение 14.2. Пользовательский атрибут DeveloperInfoAttribute");
            Console.WriteLine("Описание: атрибут хранит имя разработчика и дату разработки, допускает многократное применение и применён к классу Rational из упражнения 12.2.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            Rational first = new Rational(1, 2);
            Rational second = new Rational(3, 4);
            Console.WriteLine("Проверка класса Rational: " + first + " + " + second + " = " + (first + second));
            Console.WriteLine();

            Type rationalType = typeof(Rational);
            object[] attributes = rationalType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
            Console.WriteLine("Атрибуты DeveloperInfoAttribute класса Rational (найдено: " + attributes.Length + "):");
            for (int i = 0; i < attributes.Length; i++)
            {
                DeveloperInfoAttribute attribute = (DeveloperInfoAttribute)attributes[i];
                Console.WriteLine("  [" + i + "] Разработчик: " + attribute.DeveloperName + " | Дата разработки: " + attribute.DevelopmentDate);
            }
        }
    }
}
