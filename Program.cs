namespace IceCity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Owner Name");
            string name = Console.ReadLine();
            Console.WriteLine("Month");
            string Month = Console.ReadLine();
            int days = 0;
            switch (Month)
            {
                case "january":
                case "March":
                case "July":
                case "August":
                case "May":
                case "October":
                case "December":

                    Console.WriteLine("Entre 31 value");
                    days = 31;
                    break;

                case "April":
                case "June":
                case "September":
                case "November":

                    Console.WriteLine("Entre 30 Value");
                    days = 30;
                    break;
                case "February":
                    Console.WriteLine("Entre 28 Value");
                    days = 28;
                    break;
            }
            Console.WriteLine("Heater Values");
            List<int> HeaterValue = new List<int>();
            for (int i = 0; i < days; i++)
            {
                HeaterValue.Add(Convert.ToInt32(Console.ReadLine()));
            }
            Console.WriteLine("Hours Per Day");
            List<int> HoursPerDay = new List<int>();
            for (int i = 0; i < days; i++)
            {
                HoursPerDay.Add(Convert.ToInt32(Console.ReadLine()));
            }
            double z = MedianHeaterValue(HeaterValue);
            double y= WorkingTime(HoursPerDay);
             double a= AverageCost(z,y);
            Console.WriteLine("Average Cost ="+" "+a);





        }
        static int WorkingTime(List<int> HoursPerDay)
        {
            int total = 0;
            foreach (int i in HoursPerDay)
            {
                total = total + i;
            }

            return total;
        }
        static double MedianHeaterValue(List<int> HeaterValue)
        {
            int swap = 0;
            for (int i = 0; i < HeaterValue.Count - 1; i++)
            {
                for (int j = 0; j < HeaterValue.Count - 1; j++)
                {
                    if (HeaterValue[j] > HeaterValue[j + 1])
                    {
                        swap = HeaterValue[j + 1];
                        HeaterValue[j + 1] = HeaterValue[j];
                        HeaterValue[j] = swap;
                    }
                }


            }
            double MiddleItem;
            if (HeaterValue.Count % 2 == 0)
            {
                int MiddeleItem1 = HeaterValue[(HeaterValue.Count / 2) - 1];
                int MiddleItem2 = HeaterValue[HeaterValue.Count / 2];
                MiddleItem = (MiddeleItem1 + MiddleItem2) / 2.0;
            }

            else
            {
                int MiddeleIndex = HeaterValue.Count / 2;
                MiddleItem = HeaterValue[MiddeleIndex];

            }
            return MiddleItem;
        }
        static double AverageCost(double a,double b)
        {
            double averagecost =a*(b/(24*30));
            return averagecost;
        }

    }
}
