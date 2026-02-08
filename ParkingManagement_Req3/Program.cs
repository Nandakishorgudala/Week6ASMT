using System;
using System.Text.RegularExpressions;

namespace ParkingManagement_Req3
{
    class Program
    {
        // Validation Method
        static bool ValidateRegistrationNo(string registrationNo)
        {
            // Split by space "Each part is separated by space"
            string[] parts = registrationNo.Split(' ');

            // Check if parts count is valid 
            // 4 parts = With Series (e.g., TS 09 UA 1234)
            // 3 parts = Without Series (e.g., TS 09 1234)
            if (parts.Length != 4 && parts.Length != 3) return false;

            // Rule 1: First 2 UPPERCASE letters (State Code)
            if (!Regex.IsMatch(parts[0], "^[A-Z]{2}$")) return false;

            // Rule 2: 1-2 digit numbers (District Code)
            if (!Regex.IsMatch(parts[1], "^[0-9]{1,2}$")) return false;

            // Handle the middle part (Letters) and End part (Numbers)
            if (parts.Length == 4)
            {
                // Rule 3: 1-2 uppercase letters (Series)
                if (!Regex.IsMatch(parts[2], "^[A-Z]{1,2}$")) return false;

                // Rule 4: 1-4 digit unique number
                if (!Regex.IsMatch(parts[3], "^[0-9]{1,4}$")) return false;
            }
            else // Length is 3, meaning the letter part is empty
            {
                // Rule 4: 1-4 digit unique number (now at index 2)
                if (!Regex.IsMatch(parts[2], "^[0-9]{1,4}$")) return false;
            }

            return true;
        }

        static void Main(string[] args)
        {
            // Added explicit format rules for the user
            Console.WriteLine("--- Vehicle Registration Number Validation ---");
            Console.WriteLine("Please enter the registration number in the following format:");
            Console.WriteLine("[State Code] [District Code] [Series(Optional)] [Unique Number]");


            Console.WriteLine("\nFormat Rules:");
            Console.WriteLine("1. All letters must be UPPERCASE (e.g., 'TS', not 'ts').");
            Console.WriteLine("2. Each part must be separated by a single SPACE.");
            Console.WriteLine("3. State Code: Exactly 2 letters.");
            Console.WriteLine("4. District Code: 1 or 2 digits.");
            Console.WriteLine("5. Series: 1 or 2 letters (Optional).");
            Console.WriteLine("6. Unique Number: 1 to 4 digits.");

            Console.WriteLine("\nExamples:");
            Console.WriteLine("  VALID   : TS 09 UA 1234  (Standard)");
            Console.WriteLine("  VALID   : AP 02 789      (No Series)");
            Console.WriteLine("  INVALID : ts 09 ua 1234  (Lowercase errors)");
            Console.WriteLine("  INVALID : TS09UA1234     (Missing spaces)");

            Console.Write("\nEnter the registration no. to be validated: ");
            string input = Console.ReadLine();

            if (ValidateRegistrationNo(input))
            {
                Console.WriteLine("\nResult: Registration No. is VALID");
            }
            else
            {
                Console.WriteLine("\nResult: Registration No. is INVALID");
                Console.WriteLine("Tip: Ensure you used spaces and UPPERCASE letters.");
            }
        }
    }
}