namespace MovieManagerV3
{
    public class MovieManager
    {
        public List<Movie> Movies = new();

        public void AddMovie(Movie movie)
        {
            Movies.Add(movie);
        }

        public void RemoveMovie(Movie movie)
        {
            Movies.Remove(movie);
        }

        public void SearchMoviesByGenre(Genre genre)
        {
            Console.WriteLine("\n=== Search Results: ===");
            var filteredMovies = Movies.Where(m => m.Genre == genre).ToList();
            foreach (var movie in filteredMovies)
            {
                Console.WriteLine($"Title: {movie.Title}");
                Console.WriteLine($"Genre: {movie.Genre}");
                Console.WriteLine($"Rating {movie.Rating}");
            }
            if (!filteredMovies.Any())
            {
                Console.WriteLine("No movies found for the selected genre.");
            }
            Console.WriteLine("=== End of search results ===\n");
        }

        public void ListAllMovies()
        {
            Console.WriteLine("\n=== Listing all movies: ===");
            foreach (var movie in Movies)
            {
                Console.WriteLine($"\nTitle: {movie.Title}");
                Console.WriteLine($"Genre: {movie.Genre}");
                Console.WriteLine($"Rating: {movie.Rating}\n");
            }
            Console.WriteLine("=== End of movie list ===\n");
        }
    }
}
