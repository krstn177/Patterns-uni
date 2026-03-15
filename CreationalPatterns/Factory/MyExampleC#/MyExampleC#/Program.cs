namespace MyExampleC_
{
    internal class Program
    {
        public interface IMovieGenre
        {
            string ShowDetails();
        }

        public class Horror : IMovieGenre
        {
            public string ShowDetails() => "Horror films are designed to frighten and unsettle, often through " +
                "suspense, dread, and supernatural or monstrous threats. They play on primal fears and tension.";
        }

        public class Drama : IMovieGenre
        {
            public string ShowDetails() => "Drama focuses on serious, emotional stories and realistic characters " +
                "facing conflict or moral choices. It aims to move the audience through powerful storytelling.";
        }

        public class Comedy : IMovieGenre
        {
            public string ShowDetails() => "Comedy aims to entertain through humor, wit, and laughter. It can range " +
                "from light-hearted and silly to dark or satirical, often poking fun at life and human nature.";
        }

        public enum MovieGenreType
        {
            Horror,
            Drama,
            Comedy
        }

        public interface IMovieGenreFactory
        {
            public IMovieGenre CreateMovieGenre(MovieGenreType movieGenreType);
        }

        public class MovieGenreFactory : IMovieGenreFactory
        {
            public IMovieGenre CreateMovieGenre(MovieGenreType movieGenreType)
            {
                return movieGenreType switch
                {
                    MovieGenreType.Horror => new Horror(),
                    MovieGenreType.Drama => new Drama(),
                    MovieGenreType.Comedy => new Comedy(),
                    _ => throw new ArgumentException("Invalid genre type")
                };
            }
        }
        static void Main(string[] args)
        {
            try
            {
                IMovieGenreFactory movieGenreFactory = new MovieGenreFactory();
                char input = ' ';
                while (input != 'E')
                {
                    input = Console.ReadKey().KeyChar;
                    IMovieGenre genre = input switch
                    {
                        'D' => movieGenreFactory.CreateMovieGenre(MovieGenreType.Drama),
                        'H' => movieGenreFactory.CreateMovieGenre(MovieGenreType.Horror),
                        'C' => movieGenreFactory.CreateMovieGenre(MovieGenreType.Comedy),
                        _ => movieGenreFactory.CreateMovieGenre(MovieGenreType.Drama),
                    };
                    Console.WriteLine(genre.ShowDetails());
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}
