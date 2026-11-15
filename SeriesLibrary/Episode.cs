namespace SeriesLibrary;
using System;

public class Episode
{

    private const int MinAllowedScore = 1;
    private const int MaxAllowedScore  = 10;
    private const int MinAllowedViewers = 0;

    private int viewers;
    private float scoreSum;
    private float maxScore;

    public Episode()
    {
        viewers = 0;
        scoreSum = 0;
        maxScore = 0;
    }

    public Episode(int viewers, float scoreSum, float maxScore)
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
}