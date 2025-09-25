using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IEventRepo EventData()
        {
            return new EventRepo();
        }

        public static IParticipantRepo ParticipantData()
        {
            return new ParticipantRepo();
        }

        public static IOrganizerRepo OrganizerData()
        {
            return new OrganizerRepo();
        }

        public static INotificationRepo NotificationData()
        {
            return new NotificationRepo();
        }

        public static IEventFeature EventFeature()
        {
            return new EventRepo();
        }
        public static IRegistrationRepo RegistrationData()
        {
            return new RegistrationRepo();
        }
    }
}
