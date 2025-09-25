using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class RegistrationRepo : IRegistrationRepo
    {
        private readonly EMContext db;

        public RegistrationRepo()
        {
            db = new EMContext();
        }
        public bool CancelRegistration(int eventId, int participantId)
        {
            var registration = (from r in db.Registrations
                                where r.EventId == eventId && r.ParticipantId == participantId
                                select r).FirstOrDefault();

            if (registration == null)
                return false;

            registration.Status = "Cancelled";
            return db.SaveChanges() > 0;
        }

        public List<Registration> GetRegistrationsByEvent(int eventId)
        {
            return (from r in db.Registrations
                    where r.EventId == eventId
                    select r)
                    .Include("Event")
                    .Include("Participant")
                    .ToList();
        }

        public bool CheckEventCapacity(int eventId)
        {
            var eventObj = (from e in db.Events
                            where e.Id == eventId
                            select e).FirstOrDefault();

            if (eventObj == null || !eventObj.IsActive)
                return false;

            var currentParticipants = (from r in db.Registrations
                                       where r.EventId == eventId && r.Status == "Confirmed"
                                       select r).Count();

            return currentParticipants < eventObj.MaxParticipants;
        }


        public bool IsParticipantRegistered(int eventId, int participantId)
        {
            return (from r in db.Registrations
                    where r.EventId == eventId && r.ParticipantId == participantId
                    select r).Any();
        }

        public Registration RegisterParticipant(int eventId, int participantId)
        {
            if (!CheckEventCapacity(eventId))
                throw new Exception("Event is full");

            if (IsParticipantRegistered(eventId, participantId))
                throw new Exception("Participant already registered for this event");

            var registration = new Registration
            {
                EventId = eventId,
                ParticipantId = participantId,
                RegistrationDate = DateTime.Now,
                Status = "Confirmed"
            };

            db.Registrations.Add(registration);
            db.SaveChanges();

            registration.Event = (from e in db.Events
                                  where e.Id == eventId
                                  select e).FirstOrDefault();

            registration.Participant = (from p in db.Participants
                                        where p.Id == participantId
                                        select p).FirstOrDefault();

            return registration;

        }
    }
}
