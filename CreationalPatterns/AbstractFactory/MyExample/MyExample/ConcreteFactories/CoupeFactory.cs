using MyExample.Abstraction;
using MyExample.Cars;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.ConcreteFactories
{
    public class CoupeFactory : BrandObjectTypesFactory
    {
        public override CarObject CreateAudi()
        {
            return new AudiCoupe();
        }

        public override CarObject CreateMercedes()
        {
            return new MercedesCoupe();
        }

        public override CarObject CreateVolkswagen()
        {
            return new VolkswagenCoupe();
        }
    }
}
