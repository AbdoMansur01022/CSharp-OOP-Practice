namespace operator_overloding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Money m1 = new Money(10);
            Money m2 = new Money(20);
           Money m3 = m1 + m2;     
            Console.WriteLine($"Money M1 : ${m1.Amount} , Money M2 : ${m2.Amount}");
            Console.WriteLine(m3.Amount);
            Console.ReadKey();
        }
        class Money
        {
            private decimal amount;
            public decimal Amount => amount;

            public Money(decimal value )
            {
                this.amount=Math.Round(value,2) ;
            }

            public static Money operator+(Money money1 ,Money money2)
            {
                var value = money1.Amount + money2.Amount;
                return new Money(value);
            }
        }
      
    } 
}
