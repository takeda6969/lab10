using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_kovalev_ISP_232
{
    internal class Dog: Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Гав!");
        }
    }
}
