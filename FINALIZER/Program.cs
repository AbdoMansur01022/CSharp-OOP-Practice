namespace FINALIZER
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person b = new Person();
            b.Name = "Ali"; 
            Console.ReadKey();
        }

        

         class Person
        {
            public string Name  { get; set; }
            public Person()
            {
                Console.WriteLine($"This is person constrctor");
            }
            ~Person()
            {
                Console.WriteLine($"This is person desconstrctor");
            }
        } 
    }
}   
  

   
