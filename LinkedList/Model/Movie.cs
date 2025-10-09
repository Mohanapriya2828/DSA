namespace LinkedListApp.Model
{
    public class Movie
    {
        public string PosterLink { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Certificate { get; set; }
        public string Runtime { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }
        public string Overview { get; set; }
        public string MetaScore { get; set; }
        public string Director { get; set; }
        public string Star1 { get; set; }
        public string Star2 { get; set; }
        public string Star3 { get; set; }
        public string Star4 { get; set; }
        public string NoOfVotes { get; set; }
        public string Gross { get; set; }

        public override string ToString()
        {
            return $"Title: {Title}, Year: {Year}, Certificate: {Certificate}, Runtime: {Runtime}, " +
                   $"Genre: {Genre}, Rating: {Rating}, Overview: {Overview}, MetaScore: {MetaScore}, " +
                   $"Director: {Director}, Stars: {Star1}, {Star2}, {Star3}, {Star4}, " +
                   $"Votes: {NoOfVotes}, Gross: {Gross}";
        }
    }

    public class MovieNode
    {
        public Movie Data;
        public MovieNode Next;
        public MovieNode Prev; 
        public MovieNode(Movie data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }
}
