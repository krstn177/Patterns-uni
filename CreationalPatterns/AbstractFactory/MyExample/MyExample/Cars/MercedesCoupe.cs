using MyExample.Abstraction;
using MyExample.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Cars
{
    public class MercedesCoupe : CarObject
    {
        public override void ShowDetails()
        {
            Console.WriteLine(string.Format(Constants.Constants.CoupeMessage, "Mercedes"));
        }
    }
}
