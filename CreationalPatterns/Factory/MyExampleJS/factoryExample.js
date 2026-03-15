const readline = require("readline");

const MovieGenreType = {
  Horror: "Horror",
  Drama: "Drama",
  Comedy: "Comedy",
};

class Horror {
  showDetails() {
    return (
      "Horror films are designed to frighten and unsettle, often through " +
      "suspense, dread, and supernatural or monstrous threats. They play on primal fears and tension."
    );
  }
}

class Drama {
  showDetails() {
    return (
      "Drama focuses on serious, emotional stories and realistic characters " +
      "facing conflict or moral choices. It aims to move the audience through powerful storytelling."
    );
  }
}

class Comedy {
  showDetails() {
    return (
      "Comedy aims to entertain through humor, wit, and laughter. It can range " +
      "from light-hearted and silly to dark or satirical, often poking fun at life and human nature."
    );
  }
}


class MovieGenreFactory {
  createMovieGenre(movieGenreType) {
    switch (movieGenreType) {
      case MovieGenreType.Horror:
        return new Horror();
      case MovieGenreType.Drama:
        return new Drama();
      case MovieGenreType.Comedy:
        return new Comedy();
      default:
        throw new Error("Invalid genre type");
    }
  }
}

function getGenreFromKey(key) {
  switch (key.toUpperCase()) {
    case "D":
      return MovieGenreType.Drama;
    case "H":
      return MovieGenreType.Horror;
    case "C":
      return MovieGenreType.Comedy;
    default:
      return MovieGenreType.Drama;
  }
}

function main() {
  const movieGenreFactory = new MovieGenreFactory();
  const rl = readline.createInterface({ input: process.stdin, output: process.stdout });

  console.log("Press [D] Drama, [H] Horror, [C] Comedy. [E] to exit.\n");

  function prompt() {
    rl.question("Choice (D/H/C/E): ", (line) => {
      const input = (line || " ").trim().charAt(0);
      if (input.toUpperCase() === "E") {
        rl.close();
        return;
      }
      try {
        const genre = movieGenreFactory.createMovieGenre(getGenreFromKey(input));
        console.log(genre.showDetails());
        console.log("");
      } catch (err) {
        console.error(err.message);
      }
      prompt();
    });
  }

  prompt();
}

main();
