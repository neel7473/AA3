using System;
using System.IO;

namespace BillTipAndSplitCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Tip Calculation
            Console.Write("Enter the bill amount: ");
            string billInput = Console.ReadLine();

            double billAmount;
            if (!double.TryParse(billInput, out billAmount) || billAmount <= 0)
            {
                Console.WriteLine("Sorry, the entered value is invalid.");
                return;
            }

            Console.Write("Enter the tip percentage: ");
            string tipInput = Console.ReadLine();

            double tipPercentage;
            if (!double.TryParse(tipInput, out tipPercentage) || tipPercentage < 0)
            {
                Console.WriteLine("Sorry, the entered value is invalid.");
                return;
            }

            // Calculate tip and total
            double tipAmount = billAmount * (tipPercentage / 100);
            double totalAmount = billAmount + tipAmount;

            Console.WriteLine($"You should leave a tip of ${tipAmount:F2}");
            Console.WriteLine($"Total amount to pay: ${totalAmount:F2}");

            // Step 2: Split the Bill
            Console.Write("Enter the number of people: ");
            string peopleInput = Console.ReadLine();

            int numberOfPeople;
            if (!int.TryParse(peopleInput, out numberOfPeople) || numberOfPeople <= 0)
            {
                Console.WriteLine("Sorry, the entered value is invalid.");
                return;
            }

            double amountPerPerson = totalAmount / numberOfPeople;
            Console.WriteLine($"Each person’s share is ${amountPerPerson:F2}");

            // === NEW FEATURE: Create invoice files ===
            string[] names = new string[numberOfPeople];

            Console.WriteLine("\nEnter the names of all people:");

            for (int i = 0; i < numberOfPeople; i++)
            {
                Console.Write($"Person {i + 1} name: ");
                names[i] = Console.ReadLine().Trim();
                if (names[i] == "") names[i] = $"Person{i + 1}";
            }

            // Create files
            foreach (string name in names)
            {
                string fileName = name + ".txt";

                using (StreamWriter sw = new StreamWriter(fileName))
                {
                    sw.WriteLine(name);
                    sw.WriteLine($"Total: {totalAmount}");
                    sw.WriteLine($"split into {numberOfPeople} persons {amountPerPerson}");
                }
            }

            Console.WriteLine("\nInvoice files created successfully!");
        }
    }
}
