using System;

namespace ConsoleApp1;

public class Animal
{
      public virtual void Speak()
      {
            System.Console.WriteLine("Animal speaks");
      }
}
public class Dog : Animal
{
      public override void Speak()
      {
            base.Speak();
            System.Console.WriteLine("Dog speaks");
      }
}

public class Cat : Animal
{
      public override void Speak()
      {
            System.Console.WriteLine("Cat speaks");
      }
}