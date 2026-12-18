using System;

namespace Tumakov13.Exercise13_1
{
    public enum BankTransactionType
    {
        Deposit,
        Withdrawal
    }

    public class BankTransaction
    {
        private DateTime _date;
        private BankTransactionType _type;
        private decimal _amount;
        private decimal _balanceAfter;

        public DateTime Date
        {
            get { return _date; }
        }

        public BankTransactionType Type
        {
            get { return _type; }
        }

        public decimal Amount
        {
            get { return _amount; }
        }

        public decimal BalanceAfter
        {
            get { return _balanceAfter; }
        }

        public BankTransaction(DateTime date, BankTransactionType type, decimal amount, decimal balanceAfter)
        {
            _date = date;
            _type = type;
            _amount = amount;
            _balanceAfter = balanceAfter;
        }

        public override string ToString()
        {
            string operation = "Пополнение";
            if (_type == BankTransactionType.Withdrawal)
            {
                operation = "Снятие";
            }

            return _date.ToString("dd.MM.yyyy HH:mm:ss") + " | " + operation + " | Сумма: " + _amount.ToString("N2") + " | Баланс после операции: " + _balanceAfter.ToString("N2");
        }
    }
}
