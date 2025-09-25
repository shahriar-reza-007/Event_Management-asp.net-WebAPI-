using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRegistrationRepo
    {
        Registration RegisterParticipant(int eventId, int participantId);
        bool CancelRegistration(int eventId, int participantId);
        List<Registration> GetRegistrationsByEvent(int eventId);
        bool CheckEventCapacity(int eventId);
        bool IsParticipantRegistered(int eventId, int participantId);
    }
}
