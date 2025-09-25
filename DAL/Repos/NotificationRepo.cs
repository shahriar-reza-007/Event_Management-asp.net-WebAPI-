using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL.Repos
{
    internal class NotificationRepo : INotificationRepo
    {
        private readonly EMContext db;

        public NotificationRepo()
        {
            db = new EMContext();
        }

        public bool Create(Notification obj)
        {
                var eventExists = (from e in db.Events
                                   where e.Id == obj.EventId
                                   select e).Any();


                if (!eventExists)
                {
                    throw new Exception($"Event with ID {obj.EventId} does not exist");
                }

                db.Notifications.Add(obj);
                int result = db.SaveChanges();
                return result > 0;
            
        }

        public bool Delete(int id)
        {
            var existing = (from n in db.Notifications
                            where n.Id == id
                            select n).FirstOrDefault();
            if (existing == null)
                return false;

            db.Notifications.Remove(existing);
            return db.SaveChanges() > 0;
        }

        public List<Notification> Get()
        {
            return (from n in db.Notifications
                    select n)
         .Include(n => n.Event)
         .ToList();

        }

        public Notification Get(int id)
        {
            return db.Notifications
                    .Include(n => n.Event)
                    .FirstOrDefault(n => n.Id == id);
        }

        public List<Notification> GetNotificationsByEvent(int eventId)
        {
            return (from n in db.Notifications
                    where n.EventId == eventId
                    orderby n.SentDate descending
                    select n)
         .Include(n => n.Event)
         .ToList();

        }

        public List<Notification> GetUnsentNotifications()
        {
            return (from n in db.Notifications
                    where !n.IsSent
                    select n)
         .Include(n => n.Event)
         .ToList();

        }

        public bool Update(Notification obj)
        {
            var existing = (from n in db.Notifications
                            where n.Id == obj.Id
                            select n).FirstOrDefault();
            if (existing == null)
                return false;
            existing.Title = obj.Title;
            existing.Message = obj.Message;
            existing.RecipientEmail = obj.RecipientEmail;
            existing.IsSent = obj.IsSent;
            existing.EventId = obj.EventId;

            return db.SaveChanges() > 0;

        }
    }
}