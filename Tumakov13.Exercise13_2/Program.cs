using System;
using System.Text;
using Tumakov13.Exercise13_1;

namespace Tumakov13.Exercise13_2
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Упражнение 13.2. Индексатор класса BankAccount для доступа к операциям");
            Console.WriteLine("Описание: индексатор account[i] возвращает объект BankTransaction по номеру операции; неверный индекс приводит к исключению.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            BankAccount account = new BankAccount("Сидоров Сергей", 2000m, BankAccountType.Deposit);
            account.Deposit(700m);
            account.Withdraw(150m);
            account.Deposit(50m);

            Console.WriteLine("Счёт: " + account);
            Console.WriteLine("Количество операций: " + account.TransactionCount);
            Console.WriteLine();

            Console.WriteLine("Операции, полученные через индексатор account[i]:");
            for (int i = 0; i < account.TransactionCount; i++)
            {
                BankTransaction transaction = account[i];
                Console.WriteLine("  [" + i + "] " + transaction);
            }
            Console.WriteLine();

            int lastIndex = account.TransactionCount - 1;
            Console.WriteLine("Обращение к последней операции: account[" + lastIndex + "]");
            Console.WriteLine("  " + account[lastIndex]);
            Console.WriteLine();

            Console.WriteLine("Проверка неверных индексов:");
            try
            {
                BankTransaction transaction = account[account.TransactionCount];
                Console.WriteLine("  " + transaction);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("  account[" + account.TransactionCount + "]: " + ex.Message);
            }

            try
            {
                BankTransaction transaction = account[-1];
                Console.WriteLine("  " + transaction);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("  account[-1]: " + ex.Message);
            }
        }
    }
}
