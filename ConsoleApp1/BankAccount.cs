//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1
//{
//    internal class BankAccount
//    {
//        private decimal balan = 0m;
//        public void Des(decimal amoud)
//        {
//            if (amoud > 0)
//            {
//                balan += amoud;
//                Console.WriteLine($"Пополнения {amoud} Текущий баланс  {balan}");
//            }
//        }
//        public void Wind(decimal amoud)
//        {
//            if (amoud > 0 && amoud <= balan)
//            {
//                balan -= amoud;
//                Console.WriteLine($"Снятие {amoud}  остаток{balan}");
//            }
//            else
//            {
//                Console.WriteLine("Недостаточно средств");
//            }
//        }
//    }
//}
