using MyExample.Abstraction;
using MyExample.Client;
using MyExample.ConcreteFactories;

namespace MyExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int carsCount = 1;

            Console.WriteLine($"Please select your car type number: {carsCount}");
            Console.WriteLine("[C]Coupe, [H]Hatchback, [S]Sedan");

            char carType = Console.ReadKey().KeyChar;

            Console.WriteLine();

            while (carType != 'E')
            {
                BrandObjectTypesFactory brandObjectTypesFactory = null;

                switch (carType)
                {
                    case 'C':
                        brandObjectTypesFactory = new CoupeFactory();
                        break;
                    case 'H':
                        brandObjectTypesFactory = new HatchbackFactory();
                        break;
                    case 'S':
                        brandObjectTypesFactory = new SedanFactory();
                        break;
                }

                Console.WriteLine("Enter brand name: ");
                Console.WriteLine("[M]Mercedes, [A]Audi, [V]Volkswagen");

                char brandCharacter = Console.ReadKey().KeyChar;

                Console.WriteLine();

                Brand brand = new Brand(brandObjectTypesFactory, brandCharacter);
                Console.Write($"Car Number #{carsCount} ");
                brand.Info();

                Console.WriteLine(new string('-', 50));

                Console.WriteLine($"Please select your car type: {++carsCount}");
                Console.WriteLine("[C]Coupe, [H]Hatchback, [S]Sedan");

                carType = Console.ReadKey().KeyChar;

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
