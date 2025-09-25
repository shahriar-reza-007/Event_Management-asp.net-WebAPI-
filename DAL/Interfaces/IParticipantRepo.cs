using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IParticipantRepo:IRepo<Participant,int,bool>
    {
        Participant GetByEmail(string email);
        List<Participant> GetParticipantsByEvent(int eventId);
    }
}
