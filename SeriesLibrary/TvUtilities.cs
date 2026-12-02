namespace SeriesLibrary;

using System;
using System.Globalization;

public static class TvUtilities
{
    private static readonly Random random = new Random();

    public static double GenerateRandomScore()
    {
        return 1.0 + random.NextDouble() * 9.0;
    }

    public static Episode Parse(string line)
    {
        string[] parts = line.Split(',');

        int viewers = int.Parse(parts[0].Trim());
        float scoreSum = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
        float maxScore = float.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);

        int episodeNumber = int.Parse(parts[3].Trim());
        TimeSpan duration = TimeSpan.Parse(parts[4].Trim(), CultureInfo.InvariantCulture);        
        string title = parts[5].Trim();

        Description description = new Description(episodeNumber, duration, title);        
        return new Episode(viewers, scoreSum, maxScore, description);
    }

    public static void Sort(Episode[] episodes)
    {
        for (int i = 0; i < episodes.Length - 1; i++)
        {
            for (int j = i + 1; j < episodes.Length; j++)
            {
                if (episodes[i] < episodes[j])
                {
                    Episode temp = episodes[i];
                    episodes[i] = episodes[j];
                    episodes[j] = temp;
                }
            }
        }
    }
}