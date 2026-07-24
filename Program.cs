using System;

class Student
{
    public int Id;
    public string Name, Email, Gender, Branch, Payment;
    public double Score;

    public Student(int id, string name, string email, string gender,
                   string branch, string payment, double score)
    {
        Id = id;
        Name = name;
        Email = email;
        Gender = gender;
        Branch = branch;
        Payment = payment;
        Score = score;
    }

    public void Display()
    {
        double scholarship = 0;

        // Scholarship Logic
        if (Score >= 95)
            scholarship = 20000;
        else if (Score >= 80)
            scholarship = 10000;
        else
            scholarship = 0;

        double fee = 50000 - scholarship;

        Console.Write("Hostel (Y/N): ");
        string hostel = Console.ReadLine();

        if (hostel.ToUpper() == "Y")
            fee += 15000;

        Console.Write("Bus (Y/N): ");
        string bus = Console.ReadLine();

        if (bus.ToUpper() == "Y")
            fee += 5000;

        Console.WriteLine("\n========== STUDENT DETAILS ==========");
        Console.WriteLine("ID            : " + Id);
        Console.WriteLine("Name          : " + Name);
        Console.WriteLine("Email         : " + Email);
        Console.WriteLine("Gender        : " + Gender);
        Console.WriteLine("Branch        : " + Branch);
        Console.WriteLine("Payment       : " + Payment);
        Console.WriteLine("Score         : " + Score);
        Console.WriteLine("Scholarship   : Rs. " + scholarship);
        Console.WriteLine("Total Fee     : Rs. " + fee);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Gender: ");
        string gender = Console.ReadLine();

        Console.Write("Branch (CE/IT/ME/CIVIL): ");
        string branch = Console.ReadLine();

        Console.Write("Payment Method (Cash/UPI/Card): ");
        string payment = Console.ReadLine();

        Console.Write("Score: ");
        double score = Convert.ToDouble(Console.ReadLine());

        Student s = new Student(id, name, email, gender, branch, payment, score);

        s.Display();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}