using MyExample.Abstraction;
using MyExample.Cars;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.ConcreteFactories
{
    internal class HatchbackFactory : BrandObjectTypesFactory
    {
        public override CarObject CreateAudi()
        {
            return new AudiHatchback();
        }

        public override CarObject CreateMercedes()
        {
            return new MercedesHatchback();
        }

        public override CarObject CreateVolkswagen()
        {
            return new VolkswagenHatchback();
        }
    }
}
