namespace COMP003A.Assignment6;

class Program
{
    /* Prompt for integer */
    static int Prompt(string prompt)
    {
        Console.Write(prompt);
        return int.Parse(Console.ReadLine());
    }

    /* Tracks completion of three books, each identified by title and page count. */
    static void Main()
    {
        Book item1 = new Book("Atomic Habits", 320, false);
        Book item2 = new Book("Clean Code", 464, true);
        Book item3 = new Book("The Pragmatic Programmer", 352, false);

        Console.WriteLine("1. Display All");
        Console.WriteLine("2. Update One Item");
        Console.WriteLine("3. Exit");
        int choice;
        while ((choice = Prompt("Enter choice: ")) != 3)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine();
                    Console.WriteLine($"Item 1: {item1.Format()}");
                    Console.WriteLine($"Item 2: {item2.Format()}");
                    Console.WriteLine($"Item 3: {item3.Format()}");
                    Console.WriteLine();
                    break;
                case 2:
                    int item = Prompt("Select item (1-3): ");
                    switch (item)
                    {
                        case 1: item1.Update(); break;
                        case 2: item2.Update(); break;
                        case 3: item3.Update(); break;
                    }
                    Console.WriteLine($"Updated Item {item}.\n");
                    break;
            }
        }
        Console.WriteLine("Program ended.");
    }
}
