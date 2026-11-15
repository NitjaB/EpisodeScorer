using SeriesLibrary;

class Program
{ 
    private static readonly Random random = new Random();

    static void Main(){ 
        Episode ep1, ep2;	
	    ep1 = new Episode();
	    ep2 = new Episode(10, 64.39f, 8.7f);
	    int viewers = 10;
	    for (int i = 0; i < viewers; i++) {
		    ep1.AddView(GenerateRandomScore());
		    Console.WriteLine (ep1.GetMaxScore());
	    }
	    if (ep1.GetAverageScore() > ep2.GetAverageScore()) {
		    Console.WriteLine($"Viewers: {ep1.GetViewerCount()}");
	    }
	    else {
		    Console.WriteLine($"Viewers: {ep2.GetViewerCount()}");
	    }
    }

    static float GenerateRandomScore()
    {
        return (float) (1.0 + random.NextDouble() * 9.0);
    }
}