using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IEventFeature
    {
        bool CheckEventCapacity(int eventId);
        decimal CalculateEventRevenue(int eventId);
        string GenerateEventReport(int eventId);
    }
}
