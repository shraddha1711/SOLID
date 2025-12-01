namespace SOLID.SRP
{
    public class Employee
    {
        //this is perfect for employee details for SRP becauseemployee can use name , and id
        public int ID {get;set;}
        public string Name {get;set;}

//calculate salary should not be responsiple for this one because here employee can not calculate there salary so it should be part off accounting
        public void CalculateSalary() { }
        public void SaveEmployee() { }
    }
}
