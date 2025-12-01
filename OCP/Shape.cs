namespace SOLID.OCP
{
    public class Shape
    {
        public virtual double CalculateSalary1()
        {
            return 0;
        }
    }

    public class SalaryManagerCalculattion : Shape
    {
        public override double CalculateSalary1()
        {
            return 2000;
        }
    }
}
