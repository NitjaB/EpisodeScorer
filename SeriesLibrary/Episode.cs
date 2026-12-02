namespace SeriesLibrary;
using System;
using System.Globalization;

public class Episode
{

    private const int MinAllowedScore = 1;
    private const int MaxAllowedScore  = 10;
    private const int MinAllowedViewers = 0;

    private int viewers;
    private float scoreSum;
    private float maxScore;
    private Description description;

    public Episode()
    {
        viewers = 0;
        scoreSum = 0;
        maxScore = 0;
        description = new Description(0, TimeSpan.Zero, string.Empty);
    }

    public Episode(int viewers, float scoreSum, float maxScore, Description description)
    {
        if (viewers < MinAllowedViewers) {
            throw new ArgumentOutOfRangeException($"Viewers cant be less then: {MinAllowedViewers}");
        }
        if (scoreSum < 0) {
            throw new ArgumentOutOfRangeException($"Score sum cant be less then: {MinAllowedScore}");
        }
        if(maxScore > MaxAllowedScore  || maxScore < MinAllowedScore)
        {
            throw new ArgumentOutOfRangeException($"Max score must be from {MinAllowedScore} to {MaxAllowedScore}");
        }

        this.viewers = viewers;
        this.scoreSum = scoreSum;
        this.maxScore = maxScore;
        this.description = description;
    }

    public float GetMaxScore()
    {
        return maxScore;
    }

    public float GetAverageScore()
    {
        return scoreSum/viewers;
    }

    public int GetViewerCount()
    {
        return viewers;
    }

    public void AddView(float score)
    {
        if(score > MaxAllowedScore  || score < MinAllowedScore)
        {
            throw new ArgumentOutOfRangeException($"User score must be from {MinAllowedScore} to {MaxAllowedScore}");
        }
        this.scoreSum+=score;
        this.viewers++;
        if (score > this.maxScore)
        {
            this.maxScore = score;
        }
    }
    public static bool operator <(Episode a, Episode b)
    {
        return a.GetAverageScore() < b.GetAverageScore();
    }

    public static bool operator >(Episode a, Episode b)
    {
        return a.GetAverageScore() > b.GetAverageScore();
    }

    public override string ToString()
    {
        return $"{viewers},{scoreSum.ToString("0.##", CultureInfo.InvariantCulture)},{maxScore.ToString("0.##", CultureInfo.InvariantCulture)},{description}";
    }
}