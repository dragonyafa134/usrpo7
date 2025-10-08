//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1
//{
//    internal class Car2DZ
//    {
//        public string Model;
//        public int Spped;
//        public int Maxspeed;

       

//        public Car2DZ(string model, int maxspeed) { this.Model = model; this.Spped = 0; this.Maxspeed = maxspeed;}
//        public void Accelerate(int delta)
//        {
//            if (Spped + delta > Maxspeed) { Spped += delta;}
//            Console.WriteLine($"Автомобиль {Model} разогнался до {Spped} км/ч.");
//        }
//        public void Break(int delta) {
//            Spped -= delta;
//            Console.WriteLine($"Автомобиль {Model} замедлился до {Spped} км/ч.");
//        }




//    }
//}
