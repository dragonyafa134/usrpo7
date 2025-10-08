//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1
//{
//    internal class BankAccount2DZ
//    {
//        string AccountNumber;
//        private decimal Balance;

//        public void CountBal(string accountNumber)
//        {
//            AccountNumber = accountNumber;
//            Console.WriteLine($"Вас счет {accountNumber}");
//        }
//        public void Deposit(decimal amount)
//        {
//            if (amount > 0)
//            {
//                this.Balance += amount;
//                Console.WriteLine($"Пополнения баланса {amount} Текущий баланс {this.Balance}");
//            }
//        }
//        public void Withdraw(decimal amount)
//        {
//            if (amount > 0 && amount <= this.Balance)
//            {
//                this.Balance -= amount;
//                Console.WriteLine($"Снятие {amount}  остаток{this.Balance}");
//            }
//            else
//            {
//                Console.WriteLine("Недостаточно средств");
//            }
//        }
//        public void PrintBalnce()
//        {
//            Console.WriteLine($"Ваш баланас {this.Balance}");
//        }
//    }
//}
