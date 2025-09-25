using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Registration
    {
        public Registration() {
            RegistrationDate = DateTime.Now;
            Status = "Pending";
        }
        public int Id { get; set; }
        [ForeignKey("Event")]
        public int EventId { get; set; }
        [ForeignKey("Participant")]
        public int ParticipantId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public decimal Fee { get; set; }
        public string Status { get; set; } // "Pending", "Confirmed", "Cancelled"

        public virtual Event Event { get; set; }
        public virtual Participant Participant { get; set; }
    }
}
