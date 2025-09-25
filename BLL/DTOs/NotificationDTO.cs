using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class NotificationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public string RecipientEmail { get; set; }
        public bool IsSent { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
    }
}
