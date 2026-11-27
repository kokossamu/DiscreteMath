using System;
using System.Collections.Generic;

class ReeseTesting
{
    public static void Main()
    {
        string[] mains = { "Burger", "Pizza", "Pasta" };  // CARTESIAN PRODUCT: Set A (main dishes)
        string[] drinks = { "Coke", "Juice", "Water" };   // CARTESIAN PRODUCT: Set B (drinks)

        
        // FUNCTION: item -> price
        Dictionary<string, double> prices = new Dictionary<string, double>
        {
            { "Burger", 80 }, { "Pizza", 150 }, { "Pasta", 120 },
            { "Coke", 40 }, { "Juice", 50 }, { "Water", 20 }
        };

        string[] cash = { "Cash", "Coins" };
        string[] cards = { "Credit Card", "Debit Card" };
        string[] eWallet = { "GCash", "Maya", "Maribank" };
        
        Dictionary<string, List<string>> orders =        // FUNCTION: customer -> order (items they ordered)
            new Dictionary<string, List<string>>();      // DOMAIN = customer names, RANGE = lists of ordered items

        Console.WriteLine("==============================");
        Console.WriteLine("      WELCOME TO OUR CAFE");
        Console.WriteLine("==============================");
        Console.Write("Please enter your name: ");
        string customer = Console.ReadLine();

        // ----- MENU -----
        Console.WriteLine("\nHello, " + customer + "! Here is our menu.");
        Console.WriteLine("Type the NUMBER of the item you want to order.");
        Console.WriteLine("\n======= MENU =======");

        Console.WriteLine("--- Main Dishes ---");
        for (int i = 0; i < mains.Length; i++)
            Console.WriteLine($"  [{i + 1}] {mains[i],-8} P{prices[mains[i]]}");

        Console.WriteLine("--- Drinks ---");
        for (int i = 0; i < drinks.Length; i++)
            Console.WriteLine($"  [{i + 4}] {drinks[i],-8} P{prices[drinks[i]]}");

        Console.WriteLine("\n  [0] Finish ordering");

        // CARTESIAN PRODUCT
        Console.WriteLine("\n========== MEAL COMBOS (1 main dish + 1 drink) ==========");
        Console.WriteLine("For your reference, these are all possible combinations:");

        foreach (string m in mains)
            foreach (string d in drinks)
                Console.WriteLine($"  {m} + {d}  = P{prices[m] + prices[d]}");

        List<string> names = new List<string>();
        List<int> qtys = new List<int>();

        double total = 0;

        // ----- ORDER -----
        Console.WriteLine("\n================== PLACE YOUR ORDER ==================");
        Console.WriteLine("Steps: (1) Enter an item number  (2) Enter the quantity.");
        Console.WriteLine("Repeat for each item. Enter 0 when you are done.");

        while (true)
        {
            Console.Write("\n-> Item number (1-6, or 0 to finish): ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 0)
                break;

            string name = "";

            switch (choice)
            {
                case 1: name = "Burger"; break;
                case 2: name = "Pizza"; break;
                case 3: name = "Pasta"; break;
                case 4: name = "Coke"; break;
                case 5: name = "Juice"; break;
                case 6: name = "Water"; break;

                default:
                    Console.WriteLine("Invalid item. Please choose a number from 1 to 6, or 0 to finish.");
                    continue;
            }

            Console.Write("-> How many " + name + "(s) would you like? ");
            int qty = int.Parse(Console.ReadLine());
            if (qty <= 0)
            {
                Console.WriteLine("Invalid quantity. Please enter a number greater than 0.");
                continue;
            }

            int index = names.IndexOf(name);

            if (index >= 0)
                qtys[index] += qty;
            else
            {
                names.Add(name);
                qtys.Add(qty);
            }

            // Calculate item price multiplied by quantity
            double subtotal = prices[name] * qty;

            // Add subtotal to overall total
            total += subtotal;

            Console.WriteLine("\nAdded: " + qty + " x " + name);
            Console.WriteLine("Subtotal for this item: P" + subtotal);
            Console.WriteLine("Running total so far:   P" + total);
            Console.WriteLine("(Enter another item number to keep ordering, or 0 to finish.)");
        }

        orders[customer] = names;

        // ----- PAYMENT -----

        // SUM RULE: The total number of payment options 
        int ways = cash.Length + cards.Length + eWallet.Length;

        Console.WriteLine("\n============ PAYMENT ============");
        Console.WriteLine("Choose how you would like to pay:");
        Console.WriteLine("  [1] Cash      (" + string.Join(", ", cash) + ")");
        Console.WriteLine("  [2] Card      (" + string.Join(", ", cards) + ")");
        Console.WriteLine("  [3] E-wallet  (" + string.Join(", ", eWallet) + ")");

        Console.WriteLine("\nTotal payment options available: " + ways);

        // Display accumulated order total
        Console.WriteLine("\nAMOUNT TO PAY: P" + total);

        int pay = 0;

        while (pay < 1 || pay > 3)
        {
            Console.Write("-> Enter payment type (1, 2, or 3): ");

            if (!int.TryParse(Console.ReadLine(), out pay) || pay < 1 || pay > 3)
            {
                Console.WriteLine("Invalid payment type. Please enter 1, 2, or 3.");
                pay = 0;
            }
        }
            string method = "";
            double given = 0;

            switch (pay)
            {
                case 1:
                    method = "Cash";

                    do
                    {
                        Console.Write("-> Enter the amount you are paying: P");
                        given = double.Parse(Console.ReadLine());

                        if (given < total)
                            Console.WriteLine("Not enough. Your total is P" + total + ". Please enter a higher amount.");

                    } while (given < total);

                    break;

                case 2:
                    method = "Card";
                    break;

                case 3:
                    method = "E-wallet";
                    break;
            }
            
        // ----- RECEIPT -----
        Console.WriteLine("\n==============================");
        Console.WriteLine("           RECEIPT");
        Console.WriteLine("==============================");

        Console.WriteLine("Customer: " + customer);
        Console.WriteLine("------------------------------");
        Console.WriteLine("Item       Qty x Price = Amount");
        Console.WriteLine("------------------------------");

        List<string> items = orders[customer];

        for (int i = 0; i < items.Count; i++)
        {
            double price = prices[items[i]];

            Console.WriteLine(
                $"{items[i],-10} {qtys[i]} x {price} = {qtys[i] * price}"
            );
        }

        Console.WriteLine("------------------------------");
        Console.WriteLine("Total:   P" + total);
        Console.WriteLine("Payment: " + method);

        if (pay == 1)
        {
            Console.WriteLine("Given:   P" + given);
            Console.WriteLine("Change:  P" + (given - total));
        }

        Console.WriteLine("==============================");
        Console.WriteLine("   Thank you, come again!");
        Console.WriteLine("==============================");

        // ----- SERVING ORDER -----

        //PERMUTATION
        string[] queue = items.ToArray();

        Console.WriteLine("\n================= SERVING ORDER =================");
        Console.WriteLine("These are the different orders in which your items can be served:");

        if (queue.Length <= 4)
        {
            int count = 0;

            Arrange(queue, 0, ref count);

            Console.WriteLine("Total possible serving arrangements: " + count);
        }
        else
        {
            long f = 1;

            for (int i = 2; i <= queue.Length; i++)
                f *= i;

            Console.WriteLine("(Too many to list for " + queue.Length + " different items.)");
            Console.WriteLine("Total possible serving arrangements: " + f);
        }
    }

    // ----- ARRANGE SERVING ORDERS -----
    static void Arrange(string[] arr, int start, ref int count)
    {
        if (start == arr.Length)
        {
            count++;

            Console.WriteLine(
                $"  {count}. " + string.Join(" -> ", arr)
            );

            return;
        }

        for (int i = start; i < arr.Length; i++)
        {
            (arr[start], arr[i]) = (arr[i], arr[start]);

            Arrange(arr, start + 1, ref count);

            (arr[start], arr[i]) = (arr[i], arr[start]);
        }
    }
}
