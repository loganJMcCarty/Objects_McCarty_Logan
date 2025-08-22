using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects_McCarty_Logan
{
    // is the interface that finds the objecst for the classes.
    internal class Computer : IBootUp
    {
        public bool IsOn { get; set; }

        public string Brand { get; set; }

        public string Type { get; set; }

        public Computer(string brand, string type, bool isOn)
        {
            Brand = brand;
            Type = type;
            IsOn = isOn;
        }

        //Is the choixes the cosole choseses if it dertects if the computer is on or not. it will display a spisific messege for the corasonding role.
        public void PowerOnOff()
        {
           IsOn = !IsOn;

            if(IsOn == true)
            {
                Console.WriteLine("The computer is booting up!");
            }
            else
            {
                Console.WriteLine("The computer is booting down");
            }
        }

        //What will be writtin in the console with the corasopnding objects found placed in the passege
        public override string ToString()
        {
            return $"The computer is made by {Brand} and is a {Type} Computer, it is on {IsOn}!";
        }
    }
}
