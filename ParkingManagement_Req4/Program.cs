using System;
using System.Collections.Generic;

namespace ParkingManagement_Req4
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

    public class Vehicle
    {
        private string registrationNo;
        private string name;
        private string type;
        private double weight;
        private Ticket ticket;

        public string RegistrationNo { get { return registrationNo; } set { registrationNo = value; } }
        public string Name { get { return name; } set { name = value; } }
        public string Type { get { return type; } set { type = value; } }
        public double Weight { get { return weight; } set { weight = value; } }
        public Ticket Ticket { get { return ticket; } set { ticket = value; } }

        public Vehicle(string _registrationNo, string _name, string _type, double _weight, Ticket _ticket)
        {
            this.registrationNo = _registrationNo;
            this.name = _name;
            this.type = _type;
            this.weight = _weight;
            this.ticket = _ticket;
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
    }

    //[cite_start]// [cite: 241] Vehicle Business Object
    public class VehicleBO
    {
        public List<Vehicle> FindVehicle(List<Vehicle> vehicleList, string type)
        {
            // Case insensitive search for type
            return vehicleList.FindAll(v => v.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }

        public List<Vehicle> FindVehicle(List<Vehicle> vehicleList, DateTime parkedTime)
        {
            // Exact match for parked time
            return vehicleList.FindAll(v => v.Ticket.ParkedTime == parkedTime);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of vehicles:");
            // Basic error handling for integer input
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Invalid number. Exiting.");
                return;
            }

            List<Vehicle> vehicles = new List<Vehicle>();

            // Clear instructions on data format
            Console.WriteLine("\n--- Enter Vehicle Details ---");
            Console.WriteLine("Please enter details for each vehicle in this specific order (comma-separated):");
            Console.WriteLine("Format: RegistrationNo, Name, Type, Weight, TicketNo, ParkedTime, Cost");
            Console.WriteLine("Rules:  ParkedTime must be 'dd-MM-yyyy HH:mm:ss'");
            Console.WriteLine("        Weight and Cost must be numbers.");
            Console.WriteLine("Example: TN-01-AB-1234, Honda City, Sedan, 1500.5, T-101, 25-12-2023 14:30:00, 50\n");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Enter details for Vehicle {i + 1}:");
                string input = Console.ReadLine();

                try
                {
                    vehicles.Add(Vehicle.CreateVehicle(input));
                }
                catch (Exception)
                {
                    Console.WriteLine("Error: Invalid format. Please make sure to follow the 'dd-MM-yyyy HH:mm:ss' date format. Try again.");
                    i--; // Decrement counter to retry this index
                }
            }

            Console.WriteLine("\n--- Search Menu ---");
            Console.WriteLine("1. By Type");
            Console.WriteLine("2. By Parked Time");
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();

            VehicleBO bo = new VehicleBO();
            List<Vehicle> result = new List<Vehicle>(); // Initialize to empty to avoid null issues

            if (choice == "1")
            {
                Console.WriteLine("Enter the vehicle type (e.g., Sedan, SUV):");
                string type = Console.ReadLine();
                result = bo.FindVehicle(vehicles, type);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Enter the parked time (Format: dd-MM-yyyy HH:mm:ss):");
                string dateStr = Console.ReadLine();
                try
                {
                    DateTime dt = DateTime.ParseExact(dateStr, "dd-MM-yyyy HH:mm:ss", null);
                    // Note: This matches exact second. In real-world apps, you might match just date or hour.
                    result = bo.FindVehicle(vehicles, dt);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format. Search aborted.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid Choice");
                return;
            }

            // Check if empty
            if (result == null || result.Count == 0)
            {
                Console.WriteLine("\nNo such vehicle is present");
            }
            else
            {
                Console.WriteLine("\nSearch Results:");
                // Header Format
                Console.Write("{0,-15} {1,-10} {2,-12} {3,-7} {4}\n", "Registration No", "Name", "Type", "Weight", "Ticket No");
                foreach (var v in result)
                {
                    Console.Write("{0,-15} {1,-10} {2,-12} {3,-7} {4}\n",
                        v.RegistrationNo, v.Name, v.Type, v.Weight.ToString("0.0"), v.Ticket.TicketNo);
                }
            }
        }
    }
}