namespace SeriesLibrary;
using System;

public class Episode
{

    private const int MaxAllowedScore  = 10;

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
        if(score > MaxAllowedScore  || score < 1)
        {
            throw new ArgumentOutOfRangeException("User score must be from 0 to 10");
        }
        this.scoreSum+=score;
        this.viewers++;
        if (score > this.maxScore)
        {
            this.maxScore = score;
        }
    }
}