using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Abstraction
{
    public abstract class BrandObjectTypesFactory
    {
        public abstract CarObject CreateMercedes();
        public abstract CarObject CreateAudi();
        public abstract CarObject CreateVolkswagen();
    }
}
