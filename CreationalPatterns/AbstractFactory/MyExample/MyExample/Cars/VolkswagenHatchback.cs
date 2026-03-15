using MyExample.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Cars
{
    public class VolkswagenHatchback : CarObject
    {
        public override void ShowDetails()
        {
            Console.WriteLine(string.Format(Constants.Constants.HatchbackMessage, "Volkswagen"));
        }
    }
}
