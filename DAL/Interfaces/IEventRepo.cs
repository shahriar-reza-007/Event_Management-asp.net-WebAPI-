using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IEventRepo:IRepo<Event,int,bool>
    {
        List<Event> GetUpcomingEvents();
        List<Event> SearchEvents(string searchTerm);
        int GetParticipantCount(int eventId);
    }
}
