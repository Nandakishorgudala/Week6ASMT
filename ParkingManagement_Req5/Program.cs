using System;
using System.Collections.Generic;

namespace ParkingManagement_Req5
{
    public class Ticket
    {
        private string ticketNo;
        private DateTime parkedTime;
        private double cost;
        public string TicketNo { get { return ticketNo; } set { ticketNo = value; } }
        public DateTime ParkedTime { get { return parkedTime; } set { parkedTime = value; } }
        public double Cost { get { return cost; } set { cost = value; } }

        public Ticket(string _ticketNo, DateTime _parkedTime, double _cost)
        {
            this.ticketNo = _ticketNo;
            this.parkedTime = _parkedTime;
            this.cost = _cost;
        }
    }

    //[cite_start]// [cite: 313] Implement IComparable for default sorting by weight
    public class Vehicle : IComparable<Vehicle>
    {
        private string _registrationNo;
        private string _name;
        private string _type;
        private double _weight;
        private Ticket _ticket;

        public string RegistrationNo { get { return _registrationNo; } set { _registrationNo = value; } }
        public string Name { get { return _name; } set { _name = value; } }
        public string Type { get { return _type; } set { _type = value; } }
        public double Weight { get { return _weight; } set { _weight = value; } }
        public Ticket Ticket { get { return _ticket; } set { _ticket = value; } }

        public Vehicle(string registrationNo, string name, string type, double weight, Ticket ticket)
        {
            _registrationNo = registrationNo;
            _name = name;
            _type = type;
            _weight = weight;
            _ticket = ticket;
        }

        public static Vehicle CreateVehicle(string detail)
        {
            string[] data = detail.Split(',');
            Ticket t = new Ticket(
                data[4].Trim(),
                DateTime.ParseExact(data[5].Trim(), "dd-MM-yyyy HH:mm:ss", null),
                double.Parse(data[6].Trim())
            );
            return new Vehicle(data[0].Trim(), data[1].Trim(), data[2].Trim(), double.Parse(data[3].Trim()), t);
        }

        //[cite_start]// [cite: 313] CompareTo Implementation (Sort by Weight)
        public int CompareTo(Vehicle other)
        {
            return this._weight.CompareTo(other._weight);
        }
    }

    //[cite_start]// [cite: 315] Custom Comparer for ParkedTime
    public class ParkedTimeComparer : IComparer<Vehicle>
    {
        public int Compare(Vehicle x, Vehicle y)
        {
            return x.Ticket.ParkedTime.CompareTo(y.Ticket.ParkedTime);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of vehicles:");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Invalid number. Exiting.");
                return;
            }

            List<Vehicle> vehicles = new List<Vehicle>();

            // Clear Input Instructions
            Console.WriteLine("\n--- Enter Vehicle Details ---");
            Console.WriteLine("Please enter the details in the following format (comma separated):");
            Console.WriteLine("RegistrationNo, Name, Type, Weight, TicketNo, ParkedTime, Cost");
            Console.WriteLine("IMPORTANT: ParkedTime must be in 'dd-MM-yyyy HH:mm:ss' format.");
            Console.WriteLine("\nExample: TN-01-AB-1234, Honda City, Sedan, 1500.5, T-101, 25-12-2023 14:30:00, 50\n");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Enter details for Vehicle {i + 1}:");
                string input = Console.ReadLine();

                try
                {
                    vehicles.Add(Vehicle.CreateVehicle(input));
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid format. Please check your Date (dd-MM-yyyy HH:mm:ss) and Number fields.");
                    i--; // Decrement to retry this vehicle
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    i--; // Decrement to retry
                }
            }

            Console.WriteLine("\n--- Sort Menu ---");
            Console.WriteLine("1. Sort by Weight (Ascending)");
            Console.WriteLine("2. Sort by Parked Time (Oldest First)");
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                vehicles.Sort(); // Uses IComparable implementation in Vehicle class
                Console.WriteLine("\nSorted by Weight:");
            }
            else if (choice == "2")
            {
                vehicles.Sort(new ParkedTimeComparer()); // Uses custom IComparer
                Console.WriteLine("\nSorted by Parked Time:");
            }
            else
            {
                Console.WriteLine("Invalid Choice");
                return;
            }

            // Header and Output
            Console.WriteLine("{0,-15}{1,-10}{2,-12}{3,-7}{4}", "Registration No", "Name", "Type", "Weight", "Ticket No");
            foreach (var v in vehicles)
            {
                Console.WriteLine("{0,-15}{1,-10}{2,-12}{3,-7}{4}",
                    v.RegistrationNo, v.Name, v.Type, v.Weight.ToString("0.0"), v.Ticket.TicketNo);
            }
        }
    }
}