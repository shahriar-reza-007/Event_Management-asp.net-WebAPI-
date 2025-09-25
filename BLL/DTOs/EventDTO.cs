using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class EventDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public int MaxParticipants { get; set; }
        public int OrganizerId { get; set; }
        public bool IsActive { get; set; }
        public string OrganizerName { get; set; }
        public int CurrentParticipants { get; set; }
    }
}
