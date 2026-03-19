using System;

namespace ConsoleApp1;

public class Payment
{
      public virtual void Pay()
      {
            System.Console.WriteLine("Cash payment complated succesfully");
      }
}

public class CreditCardPayment : Payment
{
      public override void Pay()
      {
            System.Console.WriteLine("Credit Card payment complated succesfully");
      }
}

public class PayPalPayment : Payment
{
      public override void Pay()
      {
            System.Console.WriteLine("PayPal payment complated succesfully");
      }
}

public class PaymentProcessor
{
      public void MakePaymet(Payment payment)
      {
            payment.Pay();
      }
}