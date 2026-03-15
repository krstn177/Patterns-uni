using MyExample.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Cars
{
    public class VolkswagenSedan : CarObject
    {
        public override void ShowDetails()
        {
            Console.WriteLine(string.Format(Constants.Constants.SedanMessage, "Volkswagen"));

        }
    }
}
