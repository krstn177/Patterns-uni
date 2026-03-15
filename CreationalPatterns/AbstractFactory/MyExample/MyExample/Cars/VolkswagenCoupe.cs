using MyExample.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Cars
{
    public class VolkswagenCoupe : CarObject
    {
        public override void ShowDetails()
        {
            Console.WriteLine(string.Format(Constants.Constants.CoupeMessage, "Volkswagen"));
        }
    }
}
