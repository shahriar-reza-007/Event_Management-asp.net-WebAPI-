using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class EventRegistrationDTO
    {
        public int EventId { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; }
        public string EventName { get; set; }
        public decimal Fee { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; }
    }
}
