using OOPRAKTIK;
using System;
namespace app
{
    class Program
    {
        public static void Main(string[] args)
        {
            ////////////////////////////////////////////
            Console.WriteLine("|Задание 1|");
            ////////////////////////////////////////////

            Person person1 = new Person("Маша", 18);
            person1.Meet();


            Person person2 = new Person("Маша", 666);
            person2.Meet();

            ////////////////////////////////////////////
            Console.WriteLine("|Задание 2|");
            ////////////////////////////////////////////



            Phone myPhone = new Phone("Samsung", 50);
            myPhone.UsePhone();

            Phone myPhone2 = new Phone("Tecno Pova Ultra Pro Super", 111);
            myPhone2.UsePhone();

            ////////////////////////////////////////////
            Console.WriteLine("|Задание 3|");
            ////////////////////////////////////////////


            BankAccount account = new BankAccount("Иван", 1000);

            account.Deposit(500);
            account.Withdraw(500);
            account.Withdraw(1500);
            Console.WriteLine($"{account.Owner}, баланс: {account.Balance}.");

            ////////////////////////////////////////////
            Console.WriteLine("|Задание 4|");
            ////////////////////////////////////////////


            Circle circle1 = new Circle(7);
            circle1.GetArea();

            Circle circle2 = new Circle(-5);
            circle2.GetArea();


            ////////////////////////////////////////////
            Console.WriteLine("|Задание 5|");
            ////////////////////////////////////////////




            Pet pet1 = new Pet("Кекс", 80);
                pet1.Play();
                pet1.Rest();

                Pet pet2 = new Pet("Флекс", 110);
                pet2.Play();

            

        }
    }
}