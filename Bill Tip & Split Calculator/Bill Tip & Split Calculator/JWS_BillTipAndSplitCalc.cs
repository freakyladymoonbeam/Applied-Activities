using System;
using System.IO; // This is used to create the invoice files.

namespace BillTipandSplitCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Welcome to my script! It's going to help you calculate how much of a tip you're going to want to leave, and how much each person is going to pay if you're splitting the bill!

            // ~~~~~~~~~~~~~
            // TIP CALCUATOR
            // ~~~~~~~~~~~~~

            // I personally prefer declaring my variables at the top of the script. It helps me keep track of them better. :3
            double totalBill;
            double billAmount;
            double tipPercentage;
            double tipAmount;

            // This is the script to get the bill amount and tip percentage from the user, make sure the user entered positive numbers, calculate the tip amount, and then tell the user the tip amount and total bill amount.
            Console.WriteLine("Welcome to the Bill Tip & Split Calculator!");
            // I'm putting a while loop here to make sure the user enters a positive number and to have the program keep asking them until they do.
            while (true)
            {
                Console.Write("Please enter the amount of your bill: $");
                string billInput = Console.ReadLine();
                if (double.TryParse(billInput, out billAmount))
                {
                    if (billAmount >= 0.01)
                    {
                        break; // This will exit the while loop if the user entered a valid positive number.
                    }
                    else
                    {
                        Console.WriteLine("Please enter an amount over $0.01.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a numeric value.");
                }
            }
            // Now I'm putting a while loop HERE to make sure the user enters a positive number for the tip percentage and to have the program keep asking them until they do.
            while (true)
            {
                Console.Write("Please enter the tip percentage you'd like to leave (e.g., 15 for 15%): ");
                string tipInput = Console.ReadLine();
                if (double.TryParse(tipInput, out tipPercentage))
                {
                    if (tipPercentage >= 0)
                    {
                        tipPercentage /= 100; // This will convert the percentage to a decimal value.
                        break; // This will exit the while loop if the user entered a valid positive number.
                    }
                    else
                    {
                        Console.WriteLine("Please enter a non-negative number.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a numeric value.");
                }
            }
            // Now to calculate the tip amount and total bill, and then tell the user! I've formatted the output to show exactly two decimal places, since these amounts are supposed to be in dollars.
            tipAmount = billAmount * tipPercentage;
            totalBill = billAmount + tipAmount;
            Console.WriteLine($"Tip: ${tipAmount.ToString("0.00")}");
            Console.WriteLine($"Total: ${totalBill.ToString("0.00")}");

            // ~~~~~~~~~~~~~~~~~
            // SPLIT CALCULATOR
            // ~~~~~~~~~~~~~~~~~

            // Uh-oh! What's this?! There's more than one person paying and we can't figure out how much each person needs to pay?! That's what we're going to figure out now. :3
            int numberOfPeople = 1;
            double amountPerPerson;
            // I'm putting another while loop here to make sure the user enters a positive number and to have the program keep asking them until they do. 
            while (true)
            {
                Console.Write("Please enter the number of people splitting the bill: ");
                string peopleInput = Console.ReadLine();
                if (int.TryParse(peopleInput, out numberOfPeople))
                {
                    if (numberOfPeople >= 1)
                    {
                        break; // This will exit the while loop if the user entered a valid positive number.
                    }
                    else
                    {
                        Console.WriteLine("Please enter a number greater than 0.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a whole number.");
                }
            }
            // Time to calculate the amount each person needs to pay, and then tell the user! Once again, I've formatted the output to show exactly two decimal places.
            amountPerPerson = totalBill / numberOfPeople;
            Console.WriteLine($"Total per person: ${amountPerPerson.ToString("0.00")}");

            // ~~~~~~~~~~~~~~~~~~~~~~~~~
            // INVOICE FILE GENERATION
            // ~~~~~~~~~~~~~~~~~~~~~~~~~

            // This will ask for each person's name and create their invoice!
            string[] peopleNames = new string[numberOfPeople];

            for (int i = 0; i < numberOfPeople; i++)
            {
                Console.Write($"Enter the name of person #{i + 1}: ");
                string name = Console.ReadLine() ?? "";

                // This will remove any white spaces so that the file names are clean!
                name = name.Trim();

                // This will make sure that if the user didn't enter a name, it will default to "Person_1", "Person_2", etc.
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = "Person_" + (i + 1);
                }

                peopleNames[i] = name;

                // This will create the invoice file for each person with their name, total bill, and their share of the bill.
                string line1 = name;
                string line2 = "Bill Total: " + totalBill.ToString("0.00");
                string line3 = "Split between " + numberOfPeople + " persons: " + amountPerPerson.ToString("0.00");

                // This will use the person's name as the file name and make the invoice a .txt file
                string fileName = name + ".txt";

                // This will actually create the file and write the lines to it.
                File.WriteAllLines(fileName, new string[] { line1, line2, line3 });
            }

            Console.WriteLine("Invoice files created for all persons.");
        }
    }
}