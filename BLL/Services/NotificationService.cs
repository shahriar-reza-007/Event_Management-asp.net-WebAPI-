using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class NotificationService
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Notification, NotificationDTO>()
                    .ForMember(dest => dest.EventName,
                        opt => opt.MapFrom(src => src.Event.Name))
                    .ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<NotificationDTO> Get()
        {
            var data = DataAccessFactory.NotificationData().Get();
            return GetMapper().Map<List<NotificationDTO>>(data);
        }

        public static NotificationDTO Get(int id)
        {
            var data = DataAccessFactory.NotificationData().Get(id);
            return GetMapper().Map<NotificationDTO>(data);
        }

        public static bool Create(NotificationDTO obj)
        {
            var eventObj = EventService.Get(obj.EventId);
            if (eventObj == null)
            {
                return false;
            }

            var mapper = GetMapper();
            var notification = mapper.Map<Notification>(obj);

            return DataAccessFactory.NotificationData().Create(notification);
        }

        public static bool Update(NotificationDTO obj)
        {
            var mapper = GetMapper();
            var notification = mapper.Map<Notification>(obj);
            return DataAccessFactory.NotificationData().Update(notification);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.NotificationData().Delete(id);
        }

        public static List<NotificationDTO> GetUnsentNotifications()
        {
            var data = DataAccessFactory.NotificationData().GetUnsentNotifications();
            return GetMapper().Map<List<NotificationDTO>>(data);
        }

        public static List<NotificationDTO> GetNotificationsByEvent(int eventId)
        {
            var data = DataAccessFactory.NotificationData().GetNotificationsByEvent(eventId);
            return GetMapper().Map<List<NotificationDTO>>(data);
        }
    }
}