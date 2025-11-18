using Week_4;

class Program
{
    static void Main(string[] args)
    {
        /* Task 1 */

        // create a first object
        Student s1 = new Student();
        s1.name = "Alice";
        s1.age = 20;
        s1.address = "Damak";

        //cretae a second object 
        Student s2 = new Student();
        s2.name = "Bob";
        s2.age = 20;
        s2.address = "Biratnagar";

        // Display details of first object
        Console.WriteLine("Student 1:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        //Display details of second object
        Console.WriteLine("\nStudent 2:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine("School Name: " + Student.schoolName);



        /*Task 2 */

        Calculator calc = new Calculator();
        calc.PrintWelcome();

        int sum = calc.Add(10, 20);

        int multiply1 = calc.Multiply(5);
        int multiply2 = calc.Multiply(6, 7);

        Console.WriteLine("Addition:" + sum);
        Console.WriteLine("default:" + multiply1);
        Console.WriteLine("Multiply:" + multiply2);


        /* Task 3 */
        // Create object
        ParameterDemo demo = new ParameterDemo();

        //  1.Call Increase
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // 2. Call GetFullName
        demo.GetFullName(out string myFullName);
        Console.WriteLine("Full Name: " + myFullName);

        // 3. Call SumAll
        int total = demo.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum of all numbers: " + total);


        /* Task 4 */
        //Object using default constructor
        Player p1 = new Player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);
        Console.WriteLine();

        // Object using parameterized constructor
        Player p2 = new Player("Samir", 10, 100);
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);


        /* Task 5 */

        Console.Write("Enter a day: ");
        string day = Console.ReadLine();

        DaytimeEnum dayType;

        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            dayType = DaytimeEnum.Weekend;
        }
        else
        {
            dayType = DaytimeEnum.Weekday;
        }

        Console.WriteLine($"It is: {dayType}");
        Console.WriteLine();

        //First book object
        Book book1 = new Book("The Alchemist", "Paulo Coelho", 499.99);

        //Second book object using with-expression
        Book book2 = book1 with
        {
            title = "Rich Dad Poor Dad",
            price = 799.50
        };

        // Print first book
        Console.WriteLine("Book 1:");
        Console.WriteLine(book1);
        Console.WriteLine();

        // Deconstruct second book
        var (title, author, price) = book2;

        Console.WriteLine("Book 2 (Deconstructed):");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");


        /* Task 6 */

        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        //  TryParse to safely convert input to integers
        bool isMarksValid = int.TryParse(marksInput, out int marks);
        bool isTotalValid = int.TryParse(totalInput, out int total);

        if (!isMarksValid || !isTotalValid)
        {
            Console.WriteLine("Invalid input! Please enter integers only.");
            return;
        }

        // Calculate percentage
        double percentage = (double)marks / total * 100;

        // Print the percentage
        Console.WriteLine($"Percentage: {percentage}%");
    }

}