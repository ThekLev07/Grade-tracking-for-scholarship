using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public enum ResultType
    {
        GRADE,
        SCORE
    }
    public class GradeResults: IRequirementResults
    {
        public GradeResults(UInt16 grade) { 
            Grade = grade;
        }
        public UInt16 Grade { get; }

        public (float, float, ResultType) GetResult()
        {
            return (Grade, 5, ResultType.GRADE);
        }
    }

    public class ScoreResults: IRequirementResults
    {
        public ScoreResults(UInt16 score, UInt16 maxScore)
        {
            Score = score;
            MaxScore = maxScore;
        }

        public UInt16 Score { get; }
        public UInt16 MaxScore { get; }


        public double GetPercentage()
        {
            return (Score / MaxScore);
        }

        public (float, float, ResultType) GetResult()
        {
            return (Score,MaxScore,ResultType.SCORE);
        }
    }
}
