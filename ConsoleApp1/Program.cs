using System.Runtime.CompilerServices;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        #region RegionName
        // Animal animal = new Animal();
        // Animal dog = new Dog();
        // Dog dog2 = new Dog();
        // Cat cat = new Cat();
        // Animal cat2 = new Cat();

        // animal.Speak();
        // cat.Speak();
        // dog2.Speak();
        #endregion



        PaymentProcessor processor = new PaymentProcessor();
        CreditCardPayment cardPayment = new CreditCardPayment();
        PayPalPayment payPalPayment = new PayPalPayment();
        Payment cashPayment = new Payment();

        // processor.MakePaymet(cashPayment);
        processor.MakePaymet(payPalPayment);
        // processor.MakePaymet(cardPayment);


    }
}
