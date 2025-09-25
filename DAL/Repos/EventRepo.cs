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
    internal class EventRepo : IEventRepo,IEventFeature
    {
        private readonly EMContext db;

        public EventRepo()
        {
          db = new EMContext();
        }

        public List<Event> Get()
        {
            return db.Events.Include("Organizer").ToList();
        }

        public Event Get(int id)
        {
            return db.Events.Find(id);
        }

        public bool Create(Event obj)
        {
            obj.CreatedAt = DateTime.Now;
            db.Events.Add(obj);
            return db.SaveChanges() > 0;
        }
        public bool Update(Event obj)
        {
            var existing = (from e in db.Events
                            where e.Id == obj.Id
                            select e).FirstOrDefault();

            if (existing == null)
                return false;
            existing.Name = obj.Name;
            existing.Description = obj.Description;
            existing.Location = obj.Location;
            existing.MaxParticipants = obj.MaxParticipants;
            existing.OrganizerId = obj.OrganizerId;
            existing.IsActive = obj.IsActive;

            if (obj.EventDate > new DateTime(1753, 1, 1) && obj.EventDate < new DateTime(9999, 12, 31))
            {
                existing.EventDate = obj.EventDate;
            }
            else
            {
                existing.EventDate = DateTime.Now.AddDays(7);
            }

            return db.SaveChanges() > 0;

        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            db.Events.Remove(existing);
            return db.SaveChanges() > 0;
        }

        public List<Event> GetUpcomingEvents()
        {
            var events = (from e in db.Events.Include("Organizer")
                          where e.EventDate > DateTime.Now && e.IsActive
                          orderby e.EventDate
                          select e).ToList();

            return events;

        }
        public List<Event> SearchEvents(string searchTerm)
        {
            var events = (from e in db.Events.Include("Organizer")
                          where e.Name.Contains(searchTerm)
                             || e.Description.Contains(searchTerm)
                             || e.Location.Contains(searchTerm)
                          select e).ToList();

            return events;
        }

        public int GetParticipantCount(int eventId)
        {
            var count = (from r in db.Registrations
                         where r.EventId == eventId && r.Status == "Confirmed"
                         select r).Count();

            return count;

        }
        public decimal CalculateEventRevenue(int eventId)
        {
            var participantCount = GetParticipantCount(eventId);
            return participantCount * 500;
        }

        public bool CheckEventCapacity(int eventId)
        {
            var eventObj = Get(eventId);
            var participantCount = GetParticipantCount(eventId);
            return participantCount < eventObj.MaxParticipants;
        }



        public string GenerateEventReport(int eventId)
        {
            var report = (from e in db.Events
                          where e.Id == eventId
                          select new
                          {
                              Event = e,
                              ParticipantCount = (from r in db.Registrations
                                                  where r.EventId == e.Id && r.Status == "Confirmed"
                                                  select r).Count(),
                              Revenue = (from r in db.Registrations
                                         where r.EventId == e.Id && r.Status == "Confirmed"
                                         select r.Fee).Sum()
                          }).SingleOrDefault();

            if (report == null) return "Event not found.";

            return $"Event Report for {report.Event.Name}:   " +
                   $"Participants:  {report.ParticipantCount}/{report.Event.MaxParticipants}  " +
                   $"Date:  {report.Event.EventDate.ToShortDateString()}";

        }

    }
}
