
using ConsoleApp1;
using System;
using System.Threading.Tasks.Dataflow;
namespace program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            //Console.WriteLine("Привет мир ");
            //            //Student denis = new Student();
            //            //Student2 denis2 = new Student2();
            //            //Console.WriteLine("Первый студент");
            //            //Console.WriteLine(denis);
            //            //denis.name = "name";
            //            //denis.age = 19;
            //            //denis.groop = "isp";
            //            //denis.Printinfo();

            //            ////мини задания 1
            //            //Console.WriteLine("Второй студент");
            //            //Console.WriteLine("Введите имя");
            //            //denis2.name = Console.ReadLine();
            //            //Console.WriteLine("Введите возраст");
            //            //denis2.age = int.Parse(Console.ReadLine());
            //            //Console.WriteLine("Введите группу");
            //            //denis2.groop = Console.ReadLine();
            //            //Console.WriteLine(denis2);
            //            //denis2.Printinfo2();

            //            //Console.WriteLine($"Студент {denis.name} совершеннолетний - {denis.Isad()}");

            //Car mycar = new Car();
            //mycar.model = "nissn";
            //Console.WriteLine($"Модель машины {mycar.model}");
            //mycar.a(10);

            //Player player = new Player();
            //player.TakeDamage(34);
            //Console.WriteLine(player.Gethel());


            //Television tw = new Television();
            //tw.Setvol(30);


            //BankAccount bankAccount = new BankAccount();
            //bankAccount.Des(50);
            //bankAccount.Wind(23);


            //шаг 9 
            //Studtnt ane = new Studtnt("Anron", 10, "ud");
            //ane.Printinfo();



            //Person bob = new(89);
            //bob.Ceqage();
            //Person tom = new(21);
            //tom.Ceqage();

            //Console.WriteLine("Введите кол во карт для выбора");
            //string l = Console.ReadLine();
            //if (int.TryParse(l, out var i)) {
            //    foreach (string item in CardPicker.PickSomeCards(i) {
            //        Console.WriteLine(item);
            //    }
            //}
            //else {
            //    Console.WriteLine("Введите корректное число");
            //}






            //Самостоятельные задания
            //1 задания
            //book book = new book();
            //book.PrintInfo();
            //book book1 = new book("Война и мир", "Толстой" , 1869, true);
            //book1.PrintInfo();

            //2 задания 
            //BankAccount2DZ micount = new BankAccount2DZ();
            //micount.CountBal("Ewe31232");
            //micount.Deposit(1000m);
            //micount.Withdraw(500m);
            //micount.PrintBalnce();


            //3 задания 
            //Car2DZ car = new Car2DZ("Nissan", 140);
            //car.Accelerate(120);
            //car.Break(120);

            //4 задания 
            //Dice s = new Dice(6);
            //Dice s2 = new Dice(12);

            //Console.Write("6-гранный кубик: ");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write(s.Roll());

            //    if (i < 2)
            //        Console.Write(", ");
            //}
            //Console.WriteLine();
            //Console.WriteLine("12-гранный кубик: ");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write(s2.Roll());

            //    if (i < 2)
            //        Console.Write(", ");
            //}

            //5 задания 
            //Character warrior = new Character(150, 30); 
            //Character mage = new Character(100, 100); 
            //Character archer = new Character(120, 50); 

            //warrior.Attack();
            //mage.Attack();
            //archer.Attack();

        }

        //    class Student
        //    {
        //        public string name;
        //        public int age;
        //        public string groop;
        //        public void Printinfo()
        //        {
        //            Console.WriteLine($"Имя {name},  Возраст {age},  Группа {groop}");
        //        }
        //        public bool Isad()
        //        {
        //            return age >= 18;
        //        }
        //    }
        //    class Student2
        //    {
        //        public string name;
        //        public int age;
        //        public string groop;
        //        public void Printinfo2()
        //        {
        //            Console.WriteLine($"Имя {name},  Возраст {age},  Группа {groop}");
        //        }
        //    }


        //шаг 9 
        //class Studtnt
        //{
        //    public string name;
        //    public int age;
        //    public string groop;

        //    //public Studtnt()
        //    //{
        //    //    Console.WriteLine("Создания объекта студента");
        //    //    name = "Не знаем";
        //    //    age = 19;
        //    //    groop = "Не знаем ";
        //    //}

        //    //1
        //    public Studtnt() { name = "Не известно"; age = 18; groop = " Неизвестно"; }
        ////2
        //public Studtnt(string name) { this.name = name; age = 18; groop = " Неизвестно"; }
        ////3
        //public Studtnt(string name, int age) { this.name = name; this.age = age; groop = " Неизвестно"; }
        ////4
        //public Studtnt(string name, int age, string groop) { this.name = name; this.age = age; this.groop = groop; }
        //    public void Printinfo()
        //    {
        //        Console.WriteLine($"Имя {name},  Возраст {age},  Группа {groop}");
        //    }
        //}
    }
}