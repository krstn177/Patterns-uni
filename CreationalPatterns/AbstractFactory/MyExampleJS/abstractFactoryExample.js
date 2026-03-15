// JavaScript version of the C# Abstract Factory example

// ----- Abstractions -----

class Car {
  showDetails() {
    throw new Error("showDetails() must be implemented");
  }
}

class BrandObjectTypesFactory {
  createMercedes() {
    throw new Error("createMercedes() must be implemented");
  }
  createAudi() {
    throw new Error("createAudi() must be implemented");
  }
  createVolkswagen() {
    throw new Error("createVolkswagen() must be implemented");
  }
}

// ----- Constants -----

const Messages = {
  Coupe: "This is a {0} coupe",
  Hatchback: "This is a {0} hatchback",
  Sedan: "This is a {0} sedan",
};

function format(template, value) {
  return template.replace("{0}", value);
}

// ----- Concrete Products -----

class AudiSedan extends Car {
  showDetails() {
    console.log(format(Messages.Sedan, "Audi"));
  }
}

class MercedesSedan extends Car {
  showDetails() {
    console.log(format(Messages.Sedan, "Mercedes"));
  }
}

class VolkswagenSedan extends Car {
  showDetails() {
    console.log(format(Messages.Sedan, "Volkswagen"));
  }
}

class AudiHatchback extends Car {
  showDetails() {
    console.log(format(Messages.Hatchback, "Audi"));
  }
}

class MercedesHatchback extends Car {
  showDetails() {
    console.log(format(Messages.Hatchback, "Mercedes"));
  }
}

class VolkswagenHatchback extends Car {
  showDetails() {
    console.log(format(Messages.Hatchback, "Volkswagen"));
  }
}

class AudiCoupe extends Car {
  showDetails() {
    console.log(format(Messages.Coupe, "Audi"));
  }
}

class MercedesCoupe extends Car {
  showDetails() {
    console.log(format(Messages.Coupe, "Mercedes"));
  }
}

class VolkswagenCoupe extends Car {
  showDetails() {
    console.log(format(Messages.Coupe, "Volkswagen"));
  }
}

// ----- Concrete Factories -----

class SedanFactory extends BrandObjectTypesFactory {
  createMercedes() {
    return new MercedesSedan();
  }
  createAudi() {
    return new AudiSedan();
  }
  createVolkswagen() {
    return new VolkswagenSedan();
  }
}

class HatchbackFactory extends BrandObjectTypesFactory {
  createMercedes() {
    return new MercedesHatchback();
  }
  createAudi() {
    return new AudiHatchback();
  }
  createVolkswagen() {
    return new VolkswagenHatchback();
  }
}

class CoupeFactory extends BrandObjectTypesFactory {
  createMercedes() {
    return new MercedesCoupe();
  }
  createAudi() {
    return new AudiCoupe();
  }
  createVolkswagen() {
    return new VolkswagenCoupe();
  }
}

// ----- Client -----

class Brand {
  constructor(factory, brandChar) {
    switch (brandChar) {
      case "M":
        this.car = factory.createMercedes();
        break;
      case "A":
        this.car = factory.createAudi();
        break;
      case "V":
        this.car = factory.createVolkswagen();
        break;
      default:
        throw new Error("Unknown brand");
    }
  }

  info() {
    this.car.showDetails();
  }
}

// ----- Demo (simple, non-interactive) -----
// This approximates the C# console interaction.
// You can run this file with Node: `node abstractFactoryExample.js`

function getFactoryByType(typeChar) {
  switch (typeChar) {
    case "C":
      return new CoupeFactory();
    case "H":
      return new HatchbackFactory();
    case "S":
      return new SedanFactory();
    default:
      throw new Error("Unknown car type");
  }
}

// Example usage:
// Create a hatchback Mercedes and show its details
const factory = getFactoryByType("H");
const brand = new Brand(factory, "M");
brand.info();

