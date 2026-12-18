using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Tumakov13.Exercise13_1
{
    public class BankAccount
    {
        private static long _nextAccountNumber = 1;

        private string _accountNumber;
        private decimal _balance;
        private string _ownerName;
        private BankAccountType _accountType;
        private List<BankTransaction> _transactions;

        public string AccountNumber
        {
            get { return _accountNumber; }
        }

        public decimal Balance
        {
            get { return _balance; }
        }

        public BankAccountType AccountType
        {
            get { return _accountType; }
        }

        public int TransactionCount
        {
            get { return _transactions.Count; }
        }

        public string OwnerName
        {
            get { return _ownerName; }
            set
            {
                if (value == null || value.Trim().Length == 0)
                {
                    throw new ArgumentException("Имя владельца не может быть пустым.", "value");
                }

                _ownerName = value.Trim();
            }
        }

        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= _transactions.Count)
                {
                    throw new IndexOutOfRangeException("Операция с номером " + index + " не найдена.");
                }

                return _transactions[index];
            }
        }

        public BankAccount(string ownerName) : this(ownerName, 0m, BankAccountType.Debit)
        {
        }

        public BankAccount(string ownerName, decimal initialBalance) : this(ownerName, initialBalance, BankAccountType.Debit)
        {
        }

        public BankAccount(string ownerName, decimal initialBalance, BankAccountType accountType)
        {
            if (initialBalance < 0m)
            {
                throw new ArgumentOutOfRangeException("initialBalance", "Начальный баланс не может быть отрицательным.");
            }

            OwnerName = ownerName;
            _accountNumber = (_nextAccountNumber++).ToString();
            _balance = initialBalance;
            _accountType = accountType;
            _transactions = new List<BankTransaction>();
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Сумма пополнения должна быть положительной.");
            }

            _balance += amount;
            _transactions.Add(new BankTransaction(DateTime.Now, BankTransactionType.Deposit, amount, _balance));
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Сумма снятия должна быть положительной.");
            }

            if (_balance < amount)
            {
                return false;
            }

            _balance -= amount;
            _transactions.Add(new BankTransaction(DateTime.Now, BankTransactionType.Withdrawal, amount, _balance));
            return true;
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("DumpToScreen: счёт №" + _accountNumber + " | Владелец: " + _ownerName + " | Тип: " + _accountType + " | Баланс: " + _balance.ToString("N2") + " | Операций: " + _transactions.Count);
        }

        public override string ToString()
        {
            return "Счёт №" + _accountNumber + " | Владелец: " + _ownerName + " | Тип: " + _accountType + " | Баланс: " + _balance.ToString("N2");
        }
    }
}
