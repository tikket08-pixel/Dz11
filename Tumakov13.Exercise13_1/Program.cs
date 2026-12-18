using System;
using System.Text;

namespace Tumakov13.Exercise13_1
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Упражнение 13.1. Свойства класса банковского счёта и класса BankTransaction");
            Console.WriteLine("Описание: номер счёта, тип счёта, баланс и данные операций доступны через свойства только для чтения; держатель счёта доступен через свойство OwnerName для чтения и записи.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            BankAccount account = new BankAccount("Иванов Иван", 1000m, BankAccountType.Debit);
            Console.WriteLine("Создан банковский счёт:");
            Console.WriteLine("  " + account);
            Console.WriteLine();

            Console.WriteLine("Свойства только для чтения (AccountNumber, AccountType, Balance):");
            Console.WriteLine("  AccountNumber = " + account.AccountNumber);
            Console.WriteLine("  AccountType = " + account.AccountType);
            Console.WriteLine("  Balance = " + account.Balance.ToString("N2"));
            Console.WriteLine();

            Console.WriteLine("Свойство OwnerName доступно для чтения и записи:");
            Console.WriteLine("  До изменения: " + account.OwnerName);
            account.OwnerName = "  Петров Пётр  ";
            Console.WriteLine("  После изменения: " + account.OwnerName);
            Console.WriteLine();

            Console.WriteLine("Операции по счёту:");
            account.Deposit(500m);
            Console.WriteLine("  Пополнение на 500,00. Баланс: " + account.Balance.ToString("N2"));

            bool result = account.Withdraw(300m);
            if (result)
            {
                Console.WriteLine("  Снятие 300,00 выполнено. Баланс: " + account.Balance.ToString("N2"));
            }
            else
            {
                Console.WriteLine("  Снятие 300,00 отклонено. Баланс: " + account.Balance.ToString("N2"));
            }

            result = account.Withdraw(5000m);
            if (result)
            {
                Console.WriteLine("  Снятие 5000,00 выполнено. Баланс: " + account.Balance.ToString("N2"));
            }
            else
            {
                Console.WriteLine("  Снятие 5000,00 отклонено: недостаточно средств. Баланс: " + account.Balance.ToString("N2"));
            }

            Console.WriteLine("  Количество операций: " + account.TransactionCount);
            Console.WriteLine();

            Console.WriteLine("Финансовые операции (свойства BankTransaction только для чтения):");
            for (int i = 0; i < account.TransactionCount; i++)
            {
                BankTransaction transaction = account[i];
                Console.WriteLine("  [" + i + "] Дата: " + transaction.Date.ToString("dd.MM.yyyy HH:mm:ss") + " | Тип: " + transaction.Type + " | Сумма: " + transaction.Amount.ToString("N2") + " | Баланс после операции: " + transaction.BalanceAfter.ToString("N2"));
            }
        }
    }
}
