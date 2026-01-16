namespace ConsoleApp11
{
    class Film : IDisposable
    {
        private string? _filmTitle;
        private string? _studioName;
        private string? _genre;
        private TimeSpan _duration;
        private int _yearRelease;
        private bool disposed = false;
        public string FilmTitle
        {
            get { return _filmTitle!; }
            set { _filmTitle = value; }
        }
        public string StudioName
        {
            get { return _studioName!; }
            set { _studioName = value; }
        }
        public string Genre
        {
            get { return _genre!; }
            set { _genre = value; }
        }
        public TimeSpan Duration
        {
            get { return _duration; }
            set { _duration = value; }
        }
        public int YearRelease
        {
            get { return _yearRelease; }
            set
            {
                if (value > DateTime.Now.Year)
                {
                    throw new ArgumentException("The release year is incorrect");
                }
                _yearRelease = value;
            }
        }
        public Film(string filmTitle, string studioName, string genre, TimeSpan duration, int yearRelease)
        {
            FilmTitle = filmTitle;
            StudioName = studioName;
            Genre = genre;
            Duration = duration;
            YearRelease = yearRelease;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Movie: {FilmTitle}");
            Console.WriteLine($"Studio: {StudioName}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Duration: {Duration}");
            Console.WriteLine($"Release Year: {YearRelease}\n");
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                Console.WriteLine($"Film {FilmTitle} disposed");
                disposed = true;
            }
        }
        ~Film()
        {
            Dispose(false);
            Console.WriteLine($"Destructor called for {FilmTitle}");
        }
    }
}