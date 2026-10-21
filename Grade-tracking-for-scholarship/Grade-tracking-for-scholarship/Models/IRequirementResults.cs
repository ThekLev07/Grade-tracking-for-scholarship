using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public interface IRequirementResults
    {
        (float, float, ResultType) GetResult();
    }
}
