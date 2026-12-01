namespace Nested_Types

{
    internal class Program
    {
        static void Main(string[] args)
        {
           Employee e1 = new Employee();
            Console.WriteLine(e1.EmpolyeeInsuranc.CompanyName);
            
            

            Console.ReadKey();
        }
    }
    class Employee 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Insurance EmpolyeeInsuranc {  get; set; }
        public Employee()=> EmpolyeeInsuranc = new Insurance { PolicyId = -1, CompanyName = "N/A" };

       
        
        public class Insurance //تأمين
        {
            public int PolicyId { get; set; }
            public string CompanyName { get; set; }
        }

    }
    
    class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
}
