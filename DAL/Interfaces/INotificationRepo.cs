using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface INotificationRepo:IRepo<Notification,int,bool>
    {
        List<Notification> GetUnsentNotifications();
        List<Notification> GetNotificationsByEvent(int eventId);
    }
}
