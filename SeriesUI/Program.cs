using SeriesLibrary;

class Program
{ 
    private static readonly Random random = new Random();

    static void Main(){ 
        Description description = new Description(1, TimeSpan.FromMinutes(45), "Pilot");
		Console.WriteLine(description);
		Episode episode = new Episode(10, 88.64f, 9.78f, description);
		Console.WriteLine(episode);

		string fileName = "shows.tv";
		string[] episodesInputs = File.ReadAllLines(fileName);
		Episode[] episodes = new Episode[episodesInputs.Length];
		for (int i = 0; i < episodes.Length; i++)
		{
			episodes[i] = TvUtilities.Parse(episodesInputs[i]);
		}

		Console.WriteLine("Episodes:");
		Console.WriteLine(string.Join<Episode>(Environment.NewLine, episodes));
		TvUtilities.Sort(episodes);
		Console.WriteLine("Sorted episodes:");
    	string sortedEpisodesOutput = string.Join<Episode>(Environment.NewLine, episodes);
		Console.WriteLine(sortedEpisodesOutput);
		File.WriteAllText("sorted.tv", sortedEpisodesOutput);
    }

    static float GenerateRandomScore()
    {
        return (float) (1.0 + random.NextDouble() * 9.0);
    }
}