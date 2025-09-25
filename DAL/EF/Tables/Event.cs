using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Event
    {
        public Event()
        {
           EventDate = DateTime.Now.AddDays(7);
              IsActive = true;
              CreatedAt = DateTime.Now;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public int MaxParticipants { get; set; }
        [ForeignKey("Organizer")]
        public int OrganizerId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Organizer Organizer { get; set; }
        public virtual ICollection<Registration> Registrations { get; set; }
    }
}
