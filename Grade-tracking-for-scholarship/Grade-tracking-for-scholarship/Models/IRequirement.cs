using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public interface IRequirement
    {
        int Id { get; }
        public (float,float, ResultType) GetResults();
        public (float, float, ResultType) GetPredictedResults();
    }
}
