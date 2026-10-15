using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class Exam
    {
        public Exam(ExamTypes examType, IExamResults examResults)
        {
            ExamType = examType;
            ExamResults = examResults;
        }

        public ExamTypes ExamType { get; }
        public IExamResults ExamResults { get; private set; }
        public IExamResults ?PredictedExamResults { get; private set; }
        public DateTime ?Time { get; private set; }
        public int ?Duration { get; private set; }
        public string ?Location { get; private set; }

        public void AddExamInfo(DateTime time, int duration,string location)
        {
            Time = time;
            Duration = duration;
            Location = location;
        }

        public void AddResult(IExamResults res, bool prediction = false)
        {
            if (prediction)
            {
                PredictedExamResults = res;
            }
            else
            {
                ExamResults = res;
            }
        }

    }
}
