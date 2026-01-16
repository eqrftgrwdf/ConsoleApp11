namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var film1 = new Film("Inception", "Warner Bros", "Sci-Fi", new TimeSpan(2, 28, 0), 2010))
            {
                film1.PrintInfo();
            }

            var film2 = new Film("Avatar", "20th Century Fox", "Fantasy", new TimeSpan(2, 42, 0), 2009);
            film2.PrintInfo();
            film2.Dispose();

            var film3 = new Film("Tenet", "Warner Bros", "Action", new TimeSpan(2, 30, 0), 2020);
            film3.PrintInfo();
            film3 = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}