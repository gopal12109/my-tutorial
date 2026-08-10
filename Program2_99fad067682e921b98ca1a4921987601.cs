using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace htel
{
    class Customer
    {
        public string Name;
        public int Nights;
        public string RoomService;
        public double Cost;
    }

    internal class Program
    {
        static double CalculateCost(int nights, string roomService)
        {
            double cost = 0;

            if (nights >= 1 && nights <= 3)
            {
                cost = nights * 100;
            }
            else if (nights >= 4 && nights <= 10)
            {
                cost = nights * 80.5;
            }
            else
            {
                cost = nights * 75.3;
            }

            if (roomService == "yes")
            {
                cost = cost + (cost * .10);
            }

            return cost;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\tWelcome to sydney hotel");

            List<Customer> customers = new List<Customer>();

            //lopp to repeat the step
            while (true)
            {

                //taking user inputs
                Console.WriteLine("Enter Customer Name:");
                string Name = Console.ReadLine();

                Console.WriteLine("Enter Number of night:");
                int NumberOfnight = 0;

                while (true)
                {
                    NumberOfnight = int.Parse(Console.ReadLine());
                    if (NumberOfnight >= 1 && NumberOfnight <= 20)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid number of nights. Must be between 1 - 20:");
                    }
                }

                Console.WriteLine("Enter yes/no to indicate whether you want room service:");
                string roomService = Console.ReadLine().Trim().ToLower();

                double cost = CalculateCost(NumberOfnight, roomService);

                Customer c = new Customer();
                c.Name = Name;
                c.Nights = NumberOfnight;
                c.RoomService = roomService;
                c.Cost = cost;
                customers.Add(c);

                //printing results
                Console.WriteLine("Total price for " + Name + " is $" + cost);

                //taking input to quit or continue
                Console.WriteLine("________________________________________");
                Console.WriteLine("Press q to exit Or press any other key to continue:");
                string choice = Console.ReadLine();
                if (choice == "q" || choice == "Q")
                {
                    break;
                }

                Console.WriteLine("________________________________________");

            }

            //displaying the data in form of table
            Console.WriteLine("\t\t\tSummery of room reservation");
            Console.WriteLine("Name\t\t\tNumber of room\t\tRoom service\t\tCharge");
            foreach (Customer c in customers)
            {
                Console.WriteLine(c.Name + "\t\t\t" + c.Nights + "\t\t\t" + c.RoomService + "\t\t" + c.Cost);
            }

            //check highest spending
            double largest = customers[0].Cost;
            int ind = 0;
            for (int j = 1; j < customers.Count; j++)
            {

                if (largest < customers[j].Cost)
                {
                    largest = customers[j].Cost;
                    ind = j;

                }

            }
            Console.WriteLine("Customer spending the most is " + customers[ind].Name + " $" + customers[ind].Cost);

            //checking least spending
            double min = customers[0].Cost;
            int ind2 = 0;
            for (int j = 1; j < customers.Count; j++)
            {

                if (min > customers[j].Cost)
                {
                    min = customers[j].Cost;
                    ind2 = j;
                }

            }

            Console.WriteLine("Customer spending the least is " + customers[ind2].Name + " $" + customers[ind2].Cost);

        }
    }
}