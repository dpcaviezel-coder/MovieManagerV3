using System;

namespace MovieManagerV3
{
    class Program
    {
        static void Main()
        {
            // Create an instance of MovieManager
            MovieManager manager = new();

            // Add some movies to the manager
            manager.AddMovie(new Movie(
                "Inception",
                Genre.SciFi,
                Rating.FourStars
                ));

            manager.AddMovie(new Movie(
                "The Departed",
                Genre.Drama,
                Rating.FiveStars
                ));

            manager.AddMovie(new Movie(
                "Wedding Crashers",
                Genre.Comedy,
                Rating.ThreeStars
                ));

            Console.WriteLine("Welcome to Movie Manager V3!\n");
            // Additional code for managing movies would go here

            bool running = true;
            while (running)
            {
                // Display menu options
                Console.WriteLine("\nPlease choose an option:");
                Console.WriteLine("1. Add Movies");
                Console.WriteLine("2. Remove Movies");
                Console.WriteLine("3. Search Movies");
                Console.WriteLine("4. List Movies");
                Console.WriteLine("5. Exit\n");

                // Read user input
                string choice = Console.ReadLine() ?? "";

                // Handle user input
                switch (choice)
                {
                    case "1":

                        // Add a new movie
                        Console.Write("Enter movie title: ");
                        string title = Console.ReadLine() ?? string.Empty;

                        Console.WriteLine("Select genre:");
                        foreach (var genreValue in Enum.GetValues(typeof(Genre)))
                        {
                            Console.WriteLine($"{(int)genreValue}. {genreValue}");
                        }
                        Genre genre;
                        while (!Enum.TryParse(Console.ReadLine(), out genre) || !Enum.IsDefined(typeof(Genre), genre))
                        {
                            Console.WriteLine("Invalid genre. Please enter a valid number:");
                        }

                        Console.WriteLine("Select rating:");
                        foreach (var ratingValue in Enum.GetValues(typeof(Rating)))
                        {
                            Console.WriteLine($"{(int)ratingValue}. {ratingValue}");
                        }
                        Rating rating;
                        while (!Enum.TryParse(Console.ReadLine(), out rating) || !Enum.IsDefined(typeof(Rating), rating))
                        {
                            Console.WriteLine("Invalid rating. Please enter a valid number:");
                        }

                        var movie = new Movie(title, genre, rating);
                        manager.AddMovie(movie);
                        Console.WriteLine($"Added movie: {movie.Title}");
                        break;

                        case "2":

                        // Remove a movie
                        Console.Write("Enter movie title to remove: ");
                        string removeTitle = Console.ReadLine() ?? string.Empty;
                        Console.WriteLine($"Are you sure you want to remove '{removeTitle}'? (y/n)");
                        string confirmation = Console.ReadLine() ?? string.Empty;

                        if (confirmation.ToLower() == "y")
                        {
                            // Find the movie by title
                            var movieToRemove = manager.Movies.Find(m => m.Title.Equals(removeTitle, StringComparison.OrdinalIgnoreCase));
                            if (movieToRemove != null)
                            {
                                manager.RemoveMovie(movieToRemove);
                                Console.WriteLine($"{movieToRemove.Title} has been removed.");
                            }
                            else
                            {
                                Console.WriteLine($"Movie '{removeTitle}' not found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Removal canceled.");
                        }

                        break;

                        case "3":

                        // Search for movies by genre
                        Console.Write("Enter movie genre to search: () ");
                        foreach (var genreValue in Enum.GetValues(typeof(Genre)))
                        {
                            Console.WriteLine($"{(int)genreValue}. {genreValue}");
                        }
                        string searchGenre = Console.ReadLine() ?? string.Empty;

                        if (Enum.TryParse<Genre>(searchGenre, true, out Genre genreToSearch) && Enum.IsDefined(typeof(Genre), genreToSearch))
                        {
                            Console.WriteLine($"Searching for movies in genre: {genreToSearch}");
                            manager.SearchMoviesByGenre(genreToSearch);
                        }
                        else
                        {
                            Console.WriteLine("Invalid genre entered.");
                        }

                        break;

                        case "4":

                        // List all movies
                        Console.WriteLine("Listing all movies:");
                        manager.ListAllMovies();

                        break;

                        case "5":

                        // Exit the application
                        running = false;

                        Console.WriteLine("Exiting Movie Manager. Goodbye!");

                        break;

                        default:

                        // Handle invalid input
                        Console.WriteLine("Invalid choice. Please try again.");

                        break;
                }
            }
        }
                
    }
}
