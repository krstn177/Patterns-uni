using MyExample.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyExample.Client
{
    public class Brand
    {
        private CarObject _carObject;

        public Brand(BrandObjectTypesFactory brandObjectTypesFactory, char brand)
        {
            switch (brand)
            {
                case 'M':
                    _carObject = brandObjectTypesFactory.CreateMercedes();
                    break;
                case 'A':
                    _carObject = brandObjectTypesFactory.CreateAudi();
                    break;
                case 'V':
                    _carObject = brandObjectTypesFactory.CreateVolkswagen();
                    break;
            }
        }

        public void Info()
        {
            _carObject.ShowDetails();
        }
    }
}
