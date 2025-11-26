using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._2
{
    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; protected set; }
        public string Owner { get; set; }

        public BankAccount(string accountNumber, string owner, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine($"{AccountNumber}: +{amount:C}. Баланс: {Balance:C}");
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount > Balance) return false;
            Balance -= amount;
            Console.WriteLine($"{AccountNumber}: -{amount:C}. Баланс: {Balance:C}");
            return true;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Счет: {AccountNumber}, Владелец: {Owner}, Баланс: {Balance:C}");
        }
    }

    public class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; set; }

        public CheckingAccount(string accountNumber, string owner, decimal overdraftLimit = 500)
            : base(accountNumber, owner)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount > Balance + OverdraftLimit) return false;
            Balance -= amount;
            Console.WriteLine($"{AccountNumber}: -{amount:C}. Баланс: {Balance:C}");
            return true;
        }
    }

    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string accountNumber, string owner, decimal interestRate = 0.05m)
            : base(accountNumber, owner)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            var interest = Balance * InterestRate / 12;
            Balance += interest;
            Console.WriteLine($"{AccountNumber}: начислены проценты {interest:C}");
        }
    }

    public class CreditAccount : BankAccount
    {
        public decimal CreditLimit { get; set; }
        public DateTime DueDate { get; set; }

        public CreditAccount(string accountNumber, string owner, decimal creditLimit, DateTime dueDate)
            : base(accountNumber, owner)
        {
            CreditLimit = creditLimit;
            DueDate = dueDate;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount > CreditLimit - Math.Abs(Balance)) return false;
            Balance -= amount;
            Console.WriteLine($"{AccountNumber}: -{amount:C}. Баланс: {Balance:C}");
            return true;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Кредитный лимит: {CreditLimit:C}, Срок: {DueDate:dd.MM.yyyy}");
        }
    }

    class Program
    {
        static void Main()
        {
            var checking = new CheckingAccount("CHK-001", "Дарья Елизарова");
            var savings = new SavingsAccount("SAV-001", "Донателло Ахматов", 0.06m);
            var credit = new CreditAccount("CRD-001", "Петр Первый", 10000, DateTime.Now.AddYears(1));

            checking.Deposit(1000);
            checking.Withdraw(1200);

            savings.Deposit(5000);
            savings.ApplyInterest();

            credit.Withdraw(5000);
            credit.Deposit(2000);

            checking.DisplayInfo();
            savings.DisplayInfo();
            credit.DisplayInfo();
        }
    }
}