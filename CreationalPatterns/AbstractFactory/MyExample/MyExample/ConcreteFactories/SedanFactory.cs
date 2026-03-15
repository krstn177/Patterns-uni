using MyExample.Abstraction;
using MyExample.Cars;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.ConcreteFactories
{
    public class SedanFactory : BrandObjectTypesFactory
    {
        public override CarObject CreateAudi()
        {
            return new AudiSedan();
        }

        public override CarObject CreateMercedes()
        {
            return new MercedesSedan();
        }

        public override CarObject CreateVolkswagen()
        {
            return new VolkswagenSedan();
        }
    }
}
