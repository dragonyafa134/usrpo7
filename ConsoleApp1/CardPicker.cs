//namespace ConsoleApp1
//{
//    internal class CardPicker
//    {
//        static Random random = new Random();
//        public static string[] PickSomeCards(int num)
//        {
//            string[] cards = new string[num];
//            for (int i = 0; i < num; i++)
//            {
//                cards = RandomValue() + " " + RandomSuit();
//            }
//            return cards;

            
//        }
//        public static string RandomSuit()
//        {
//            throw new NotImplementedException();
//        }
//        public static string RandomValue()
//        {
//            throw new NotImplementedException();
//        }
//        private static string RandomValue()
//        {
//            int valur = random.Next(1,15);
//            if (valur == 1) return "Туз";
//            if (valur == 11) return "Валет";
//            if (valur == 12) return "Дама";
//            if (valur == 13) return "Король";
//            return valur.ToString();
//        }
//        private static string RandomSuit()
//        {
//            int valur = random.Next(1, 5);
//            if (valur == 1) return "пик";
//            if (valur == 2) return "черви";
//            if (valur == 3) return "трей";
//        }

//    }
//}
