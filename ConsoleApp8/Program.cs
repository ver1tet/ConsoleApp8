using System;

namespace ConsoleApp8
{
    //1

    class TemperatureArray
    {

        public double Monday { get; set; }
        public double Tuesday { get; set; }
        public double Wednesday { get; set; }
        public double Thursday { get; set; }
        public double Friday { get; set; }
        public double Saturday { get; set; }
        public double Sunday { get; set; }

        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => Monday,
                    1 => Tuesday,
                    2 => Wednesday,
                    3 => Thursday,
                    4 => Friday,
                    5 => Saturday,
                    6 => Sunday,
                    _ => throw new IndexOutOfRangeException()
                };
            }
            set
            {
                switch (index)
                {
                    case 0: Monday = value; break;
                    case 1: Tuesday = value; break;
                    case 2: Wednesday = value; break;
                    case 3: Thursday = value; break;
                    case 4: Friday = value; break;
                    case 5: Saturday = value; break;
                    case 6: Sunday = value; break;
                    default: throw new IndexOutOfRangeException();
                }
            }
        }


        public double GetAverageTemperature()
        {
            return (Monday + Tuesday + Wednesday + Thursday +
                    Friday + Saturday + Sunday) / 7;
        }
    }

    //2

    class Product
    {
        public string Name { get; set; }

        private int quantity;
        private double price;

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value < 0)
                    quantity = 0;
                else
                    quantity = value;
            }
        }

        public double Price
        {
            get => price;
            set => price = value;
        }

        public Product(string name, int quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }


        public static Product operator +(Product p, int value)
        {
            p.Quantity += value;
            return p;
        }


        public static Product operator -(Product p, int value)
        {
            p.Quantity -= value;
            return p;
        }


        public static bool operator ==(Product a, Product b)
        {
            return a.Price == b.Price;
        }

        public static bool operator !=(Product a, Product b)
        {
            return a.Price != b.Price;
        }

        public static bool operator >(Product a, Product b)
        {
            return a.Quantity > b.Quantity;
        }

        public static bool operator <(Product a, Product b)
        {
            return a.Quantity < b.Quantity;
        }

        public override bool Equals(object obj)
        {
            if (obj is Product p)
                return Price == p.Price;
            return false;
        }

        public override int GetHashCode()
        {
            return Price.GetHashCode();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            TemperatureArray temps = new TemperatureArray();
            temps[0] = 10;
            temps[1] = 12;
            temps[2] = 14;
            temps[3] = 13;
            temps[4] = 15;
            temps[5] = 16;
            temps[6] = 11;

            Console.WriteLine("Середня температура за тиждень: " +
                              temps.GetAverageTemperature());

            Console.WriteLine("\nНатисніть Enter для Завдання 2");
            Console.ReadLine();

            //2
            Product p1 = new Product("Phone", 10, 500);
            Product p2 = new Product("Tablet", 5, 500);

            p1 = p1 + 3;
            p2 = p2 - 2;

            Console.WriteLine(p1 > p2);
            Console.WriteLine(p1 == p2);

            Console.ReadLine();
        }
    }
}
