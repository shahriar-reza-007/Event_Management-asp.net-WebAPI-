using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ParticipantRepo : IParticipantRepo
    {

        private readonly EMContext db;

        public ParticipantRepo()
        {
            db = new EMContext();
        }
        public List<Participant> Get()
        {
            return db.Participants.ToList();
        }

        public Participant Get(int id)
        {
            return db.Participants.Find(id);
        }


        public bool Create(Participant obj)
        {
            obj.RegistrationDate = System.DateTime.Now;
            db.Participants.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;

            db.Participants.Remove(existing);
            return db.SaveChanges() > 0;
        }



        public Participant GetByEmail(string email)
        {
            var participant = (from p in db.Participants
                               where p.Email == email
                               select p).FirstOrDefault();

            return participant;

        }

        public List<Participant> GetParticipantsByEvent(int eventId)
        {
            var participants = (from r in db.Registrations
                                where r.EventId == eventId && r.Status == "Confirmed"
                                select r.Participant).ToList();

            return participants;

        }

        public bool Update(Participant obj)
        {
            var existing = Get(obj.Id);
            if (existing == null) return false;

            db.Entry(existing).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }
    }
}
