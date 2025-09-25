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
    internal class OrganizerRepo : IOrganizerRepo
    {
        private readonly EMContext db;
        public OrganizerRepo()
        {
            db = new EMContext();
        }

        public bool Create(Organizer obj)
        {
            db.Organizers.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;

            db.Organizers.Remove(existing);
            return db.SaveChanges() > 0;
        }

        public List<Organizer> Get()
        {
            return db.Organizers.ToList();
        }

        public Organizer Get(int id)
        {
            return db.Organizers.Find(id);
        }

        public Organizer GetByEmail(string email)
        {
            var organizer = (from o in db.Organizers
                             where o.Email == email
                             select o).FirstOrDefault();

            return organizer;

        }

        public bool Update(Organizer obj)
        {
            var existing = Get(obj.Id);
            if (existing == null) 
                return false;

            db.Entry(existing).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }
    }
}
