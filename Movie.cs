namespace MovieManagerV3
{
    public class Movie
    {
        public string Title { get; set; }
        public Genre Genre { get; set; }
        public Rating Rating { get; set; }

        public Movie(string title, Genre genre, Rating rating)
        {
            Title = title;
            Genre = genre;
            Rating = rating;
        }
    }
}
