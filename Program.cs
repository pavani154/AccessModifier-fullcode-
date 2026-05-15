using AccessModifierOuterApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessModifierApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }

    // Non-Derived Class
    public class ClassFour
    {
        Class1 cl1 = new Class1();
        public void DisplayInfoFour()
        {
            
            Console.WriteLine("DisplayInfoFour USer info id is : " + cl1.userId);
        }
    }
    // Derived Class
    public class ClassFive : Class1
    {
        public void DisplayInfoFive()
        {
            ClassFive cl5 = new ClassFive();
            cl5.PrivateMethod1();
            Console.WriteLine("DisplayInfoFive USer info id is : " + userId);
        }
    }
}
