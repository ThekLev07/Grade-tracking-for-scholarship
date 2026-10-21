using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public enum ExamTypes
    {
        ORAL,
        WRITTEN,
        MIXED,
        TEST
    }

    public class Exam : IRequirement
    {
        public Exam(ExamTypes examType, IRequirementResults examResults)
        {
            ExamType = examType;
            _results = examResults;
        }
        
        public ExamTypes ExamType { get; }
        private IRequirementResults _results { get; set; }
        private IRequirementResults? _predictedResults { get; set; }
        public DateTime ?Time { get; private set; }
        public int ?Duration { get; private set; }
        public string ?Location { get; private set; }

        public int Id => 0;

        public void AddExamInfo(DateTime time, int duration,string location)
        {
            Time = time;
            Duration = duration;
            Location = location;
        }

        public void AddResult(IRequirementResults res, bool prediction = false)
        {
            if (prediction)
            {
                _predictedResults = res;
            }
            else
            {
                _results = res;
            }
        }

        public (float,float, ResultType) GetPredictedResults()
        {
            return _predictedResults.GetResult();
        }

        public (float, float, ResultType) GetResults()
        {
            return _results.GetResult();
        }
    }
}
