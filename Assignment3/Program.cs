namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 1: Create a prices array and print the second price (index 1).
            double[] firstPrices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(firstPrices[1]);

            // Question 2: Create a 2x2 shelfCopies array and print shelf 1, slot 0.
            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };
            Console.WriteLine(shelfCopies[1, 0]);

            // Question 3: Call a method that prints the welcome message.
            PrintWelcomeMessage();

            // Question 4: Call a method that prints the given book title.
            PrintBookTitle("Clean Code");

            // Question 5: Add 50 to pages by value, then print the original variable.
            int pagesByValue = 400;
            AddBonusPages(pagesByValue);
            Console.WriteLine(pagesByValue); // 400: the method changes its local copy.

            // Question 6: Subtract 5 from the first price and print it.
            double[] discountPrices = { 25.5, 40.0 };
            ApplyDiscount(discountPrices);
            Console.WriteLine(discountPrices[0]); // 20.5

            // Question 7: Add 50 to pages using ref, then print the changed variable.
            int pagesByRef = 400;
            AddBonusPagesByRef(ref pagesByRef);
            Console.WriteLine(pagesByRef); // 450

            // Question 8: Replace the prices array and print its new length.
            double[] replacePrices = { 25.5, 40.0, 33.75 };
            ReplaceArray(ref replacePrices);
            Console.WriteLine(replacePrices.Length); // 3

            // Question 9: Try to get the price and print it if the title is found.
            string searchedTitle = "Clean Code";

            if (TryGetPrice(searchedTitle, out double foundPrice))
            {
                Console.WriteLine(foundPrice);
            }

            // Question 10: Call PrintBookInfo once with the default page count
            // and once with a title and a specific page count.
            PrintBookInfo("Clean Code");
            PrintBookInfo("Refactoring", 464);

            // Question 11: Call PrintBookInfo with named arguments,
            // passing pages before title.
            PrintBookInfo(pages: 350, title: "The Pragmatic Programmer");

            // Question 12: Call PrintAllTitles with three book titles.
            PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
        }

        // Question 3: Write a method called PrintWelcomeMessage that takes no parameters
        // and prints "Welcome to the Library!". Call it from Main.
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        // Question 4: Write a method PrintBookTitle(string title) that prints
        // "Book title: " + title. Call it with "Clean Code".
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        // Question 5: Write AddBonusPages(int pages) to add 50 to pages.
        // Call it with pages = 400 and print pages afterward.
        public static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        // Question 6: Write ApplyDiscount(double[] prices) to subtract 5 from prices[0].
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        // Question 7: Rewrite Question 5 as AddBonusPagesByRef(ref int pages).
        public static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        // Question 8: Write ReplaceArray(ref double[] prices) to replace the array
        // with { 10.0, 12.5, 15.0 }.
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        // Question 9: Write TryGetPrice(string title, out double price).
        // Return true and 25.5 for "Clean Code"; otherwise return false and 0.
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        // Question 10: Write PrintBookInfo with an optional pages parameter defaulting to 300.
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"The title is: {title}, the number of pages is: {pages}");
        }

        // Question 12: Write PrintAllTitles(params string[] titles)
        // to print each title on its own line.
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string item in titles)
            {
                Console.WriteLine(item);
            }
        }
    }
}