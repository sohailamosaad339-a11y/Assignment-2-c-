using System;

class Program
{
    static void Main(string[] args)
    {
        // Question 1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        // Question 2
        int[,] shelfCopies =
        {
            { 3, 5 },
            { 1, 4 }
        };

        Console.WriteLine(shelfCopies[1, 0]);
        // Question 3
        PrintWelcomeMessage();
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        // Question 4
        PrintBookTitle("Clean Code");
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        // Question 5
        int pages = 400;

        AddBonusPages(pages);

        Console.WriteLine(pages);
        static void AddBonusPages(int pages)
        {
            pages = pages + 50;
        }
        // Question 6
        double[] prices2 = { 25.5, 40.0 };

        ApplyDiscount(prices2);

        Console.WriteLine(prices2[0]);
        static void ApplyDiscount(double[] prices)
        {
            prices[0] = prices[0] - 5;
        }
        // Question 7
        int pagesRef = 400;

        AddBonusPagesByRef(ref pagesRef);

        Console.WriteLine(pagesRef);
        static void AddBonusPagesByRef(ref int pages)
        {
            pages = pages + 50;
        }
        // Question 8
        ReplaceArray(ref prices2);

        Console.WriteLine(prices2.Length);
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        // Question 9
        PrintBookInfo("Clean Code");
        PrintBookInfo("C# Basics", 450);
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book: " + title);
            Console.WriteLine("Pages: " + pages);
        }
        // Question 10
        PrintBookInfo(pages: 500, title: "C# Advanced");
    }
}