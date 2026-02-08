using System;
using System.Collections.Generic;

namespace ParkingManagement_Req6
{
    public class Vehicle
    {
        private string registrationNo;
        private string name;
        private string type;
        private double weight;

        public string RegistrationNo { get { return registrationNo; } set { registrationNo = value; } }
        public string Name { get { return name; } set { name = value; } }
        public string Type { get { return type; } set { type = value; } }
        public double Weight { get { return weight; } set { weight = value; } }

        //[cite_start]// [cite: 364] Constructor (No ticket)
        public Vehicle(string _registrationNo, string _name, string _type, double _weight)
        {
            this.registrationNo = _registrationNo;
            this.name = _name;
            this.type = _type;
            this.weight = _weight;
        }

        //[cite_start]// [cite: 365] CreateVehicle specifically for Req 6 (Reg, Name, Type, Weight)
        public static Vehicle CreateVehicle(string detail)
        {
            string[] data = detail.Split(',');
            // Format: _registrationNo, _name, _type, _weight
            return new Vehicle(data[0].Trim(), data[1].Trim(), data[2].Trim(), double.Parse(data[3].Trim()));
        }

        //[cite_start]// [cite: 365] Method to return Sorted Dictionary of counts
        public static SortedDictionary<string, int> TypeWiseCount(List<Vehicle> vehicleList)
        {
            SortedDictionary<string, int> counts = new SortedDictionary<string, int>();

            foreach (var v in vehicleList)
            {
                if (counts.ContainsKey(v.Type))
                {
                    counts[v.Type]++;
                }
                else
                {
                    counts.Add(v.Type, 1);
                }
            }
            return counts;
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

            // Explicit Input Instructions
            Console.WriteLine("\n--- Enter Vehicle Details ---");
            Console.WriteLine("Please enter the details in the following format (comma separated):");
            Console.WriteLine("Format:  RegistrationNo, Name, Type, Weight");
            Console.WriteLine("Example: TN-01-AB-1234, Honda City, Sedan, 1500.5");
            Console.WriteLine("Note:    Type is case-sensitive (e.g., 'Sedan' and 'sedan' are treated differently).\n");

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
                    Console.WriteLine("Error: Invalid format. Please ensure 'Weight' is a number and fields are separated by commas.");
                    i--; // Decrement i to allow the user to retry this entry
                }
            }

            // Generate the Type-wise count
            SortedDictionary<string, int> result = Vehicle.TypeWiseCount(vehicles);

            Console.WriteLine("\n--- Vehicle Type Report ---");
            // Display Format
            Console.Write("{0,-15} {1}\n", "Type", "No. of Vehicles");
            foreach (var kvp in result)
            {
                Console.Write("{0,-15} {1}\n", kvp.Key, kvp.Value);
            }
        }
    }
}