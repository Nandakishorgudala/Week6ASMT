using System;

namespace ParkingManagement_Req1
{
    //[cite_start]// [cite: 10, 11] Ticket Class Definition
    public class Ticket
    {
        private string ticketNo;
        private DateTime parkedTime;
        private double cost;

        public string TicketNo { get { return ticketNo; } set { ticketNo = value; } }
        public DateTime ParkedTime { get { return parkedTime; } set { parkedTime = value; } }
        public double Cost { get { return cost; } set { cost = value; } }

        //[cite_start]// [cite: 15] Parameterized Constructor
        public Ticket(string _ticketNo, DateTime _parkedTime, double _cost)
        {
            this.ticketNo = _ticketNo;
            this.parkedTime = _parkedTime;
            this.cost = _cost;
        }
    }

    //[cite_start]// [cite: 8, 9] Vehicle Class Definition
    public class Vehicle
    {
        private string _registrationNo;
        private string _name;
        private string _type;
        private double _weight;
        private Ticket _ticket;

        //[cite_start]// [cite: 12] Properties
        public string RegistrationNo { get { return _registrationNo; } set { _registrationNo = value; } }
        public string Name { get { return _name; } set { _name = value; } }
        public string Type { get { return _type; } set { _type = value; } }
        public double Weight { get { return _weight; } set { _weight = value; } }
        public Ticket Ticket { get { return _ticket; } set { _ticket = value; } }

        //[cite_start]// [cite: 14] Parameterized Constructor
        public Vehicle(string registrationNo, string name, string type, double weight, Ticket ticket)
        {
            this._registrationNo = registrationNo;
            this._name = name;
            this._type = type;
            this._weight = weight;
            this._ticket = ticket;
        }

        //[cite_start]// [cite: 16, 17] Override ToString to display details
        public override string ToString()
        {
            // Note: Format matches source 18-21
            return $"Registration No:{_registrationNo}\nName:{_name}\nType:{_type}\nWeight:{_weight.ToString("0.0")}\nTicket No:{_ticket.TicketNo}";
        }

        //[cite_start]// [cite: 22, 29] Override Equals to compare Registration and Name (Case Insensitive)
        public override bool Equals(object obj)
        {
            Vehicle other = obj as Vehicle;
            if (other == null) return false;

            return this._registrationNo.Equals(other._registrationNo, StringComparison.OrdinalIgnoreCase) &&
                   this._name.Equals(other._name, StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Helper method to parse input and create vehicle
            Vehicle CreateVehicleFromInput(int vehicleNumber)
            {
                Console.WriteLine($"\n--- Enter Vehicle {vehicleNumber} Details ---");
                Console.WriteLine("Please enter the values separated by commas (,) in the specific order below:");

                // Detailed Format Specifications
                Console.WriteLine("1. RegistrationNo : String (e.g., TN-01-AB-1234)");
                Console.WriteLine("2. Name           : String (e.g., Honda City)");
                Console.WriteLine("3. Type           : String (e.g., Sedan)");
                Console.WriteLine("4. Weight         : Number (e.g., 1500.5)");
                Console.WriteLine("5. TicketNo       : String (e.g., T-101)");
                Console.WriteLine("6. ParkedTime     : Date   (Format: dd-MM-yyyy HH:mm:ss)");
                Console.WriteLine("7. Cost           : Number (e.g., 50.00)");

                Console.WriteLine("\nExample Input: TN-01-AB-1234,Honda City,Sedan,1500.5,T-101,25-12-2023 14:30:00,50");
                Console.Write("Input: "); // Prompt cursor

                string input = Console.ReadLine();
                string[] details = input.Split(',');

                // Create Ticket (Indices 4, 5, 6)
                Ticket t = new Ticket(
                    details[4].Trim(),
                    DateTime.ParseExact(details[5].Trim(), "dd-MM-yyyy HH:mm:ss", null),
                    double.Parse(details[6].Trim())
                );

                // Create Vehicle (Indices 0, 1, 2, 3)
                return new Vehicle(
                    details[0].Trim(),
                    details[1].Trim(),
                    details[2].Trim(),
                    double.Parse(details[3].Trim()),
                    t
                );
            }

            // Logic for Main Execution
            try
            {
                Vehicle v1 = CreateVehicleFromInput(1);
                Vehicle v2 = CreateVehicleFromInput(2);

                Console.WriteLine("\nVehicle 1");
                Console.WriteLine(v1.ToString());

                Console.WriteLine("\nVehicle 2");
                Console.WriteLine(v2.ToString());

                // Compare logic
                if (v1.Equals(v2))
                {
                    Console.WriteLine("Vehicle 1 and Vehicle 2 are same");
                }
                else
                {
                    Console.WriteLine("Vehicle 1 and Vehicle 2 are different");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine("\nError: The input format was incorrect. Please check the date and number formats.");
                Console.WriteLine($"Details: {ex.Message}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\nError: Missing fields. Please ensure all 7 fields are entered separated by commas.");
            }
        }
    }
}