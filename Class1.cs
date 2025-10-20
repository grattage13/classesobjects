using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPRAKTIK
{
    public class Person
    {
        private string name;
        private int age;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                {

                    age = value;
                }
                else
                {
                    Console.WriteLine("Возраст должен быть от 0 до 120");
                    age = 0;
                }
            }

        }
        public Person(string personName, int personAge)
        {
        
            Name = personName;
            Age = personAge;
        }
        public void Meet()
        {
         
            Console.WriteLine($"Привет, я {Name}, мне {Age} лет!");
        }
    }
}
