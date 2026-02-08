using System;
using System.Collections.Generic;

namespace ParkingManagement_Req2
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

        public Vehicle() { }

        public Vehicle(string _registrationNo, string _name, string _type, double _weight, Ticket _ticket)
        {
            this.registrationNo = _registrationNo;
            this.name = _name;
            this.type = _type;
            this.weight = _weight;
            this.ticket = _ticket;
        }

        //[cite_start]// [cite: 104, 107] Static method to create vehicle from CSV string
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

    //[cite_start]// [cite: 91] ParkingLot Class
    public class ParkingLot
    {
        private string name;
        private List<Vehicle> vehicleList;

        public string Name { get { return name; } set { name = value; } }
        public List<Vehicle> VehicleList { get { return vehicleList; } set { vehicleList = value; } }

        //[cite_start]// [cite: 94] Constructor initializing empty list
        public ParkingLot(string _name, List<Vehicle> _vehicleList)
        {
            this.name = _name;
            this.vehicleList = _vehicleList ?? new List<Vehicle>();
        }

        //[cite_start]// [cite: 112] Add Vehicle
        public void AddVehicleToParkingLot(Vehicle vehicle)
        {
            vehicleList.Add(vehicle);
        }

        //[cite_start]// [cite: 112] Remove Vehicle
        public bool RemoveVehicleFromParkingLot(string registrationNo)
        {
            Vehicle vToRemove = vehicleList.Find(v => v.RegistrationNo == registrationNo);
            if (vToRemove != null)
            {
                vehicleList.Remove(vToRemove);
                return true;
            }
            return false;
        }

        //[cite_start]// [cite: 112] Display Vehicles
        public void DisplayVehicles()
        {
            if (vehicleList.Count == 0)
            {
                Console.WriteLine("No vehicles to show");
            }
            else
            {
                Console.WriteLine($"Vehicles in {this.name}");
                //[cite_start]// [cite: 116] Specific Header Format
                Console.Write("{0,-15} {1,-10} {2,-12} {3,-7} {4}\n", "Registration No", "Name", "Type", "Weight", "Ticket No");
                foreach (var v in vehicleList)
                {
                    Console.Write("{0,-15} {1,-10} {2,-12} {3,-7} {4}\n",
                        v.RegistrationNo, v.Name, v.Type, v.Weight.ToString("0.0"), v.Ticket.TicketNo);
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the name of the Parking Lot:");
            string lotName = Console.ReadLine();
            ParkingLot lot = new ParkingLot(lotName, new List<Vehicle>());

            while (true)
            {
                Console.WriteLine("\n1.Add Vehicle\n2.Delete Vehicle\n3.Display Vehicles\n4.Exit");
                Console.WriteLine("Enter your choice:");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // Added explicit format instructions here
                        Console.WriteLine("Enter vehicle details in the following format:");
                        Console.WriteLine("RegistrationNo, Name, Type, Weight, TicketNo, ParkedTime, Cost");
                        Console.WriteLine("Note: ParkedTime must be 'dd-MM-yyyy HH:mm:ss' and Weight/Cost must be numbers.");
                        Console.WriteLine("Example: TN-01-AB-1234, Honda City, Sedan, 1500.5, T-101, 25-12-2023 14:30:00, 50");

                        string details = Console.ReadLine();

                        // Basic error handling to prevent crash on invalid format
                        try
                        {
                            Vehicle v = Vehicle.CreateVehicle(details);
                            lot.AddVehicleToParkingLot(v);
                            Console.WriteLine("Vehicle successfully added");
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Error: Invalid format. Please ensure the date and numbers are correct.");
                        }
                        break;

                    case "2":
                        Console.WriteLine("Enter the registration number of the vehicle to be deleted:");
                        string regNo = Console.ReadLine();
                        if (lot.RemoveVehicleFromParkingLot(regNo))
                        {
                            Console.WriteLine("Vehicle successfully deleted");
                        }
                        else
                        {
                            Console.WriteLine("Vehicle not found in parkinglot");
                        }
                        break;

                    case "3":
                        lot.DisplayVehicles();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}