using SOLID.OCP;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Lets Learn SOLID Principle");

        SalaryManagerCalculattion cm = new SalaryManagerCalculattion();
        Console.WriteLine(cm.CalculateSalary1());
    }
}
