using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class GradeExamResults: IExamResults
    {
        public GradeExamResults(UInt16 grade) { 
            Grade = grade;
        }
        public UInt16 Grade { get; }
    }

    public class ScoreExamResults: IExamResults
    {
        public ScoreExamResults(UInt16 score, UInt16 maxScore)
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
    }
}
