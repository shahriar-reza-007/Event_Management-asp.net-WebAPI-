using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class EventService
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Event, EventDTO>()
                    .ForMember(dest => dest.OrganizerName, 
                        opt => opt.MapFrom(src => src.Organizer.Name))
                    .ForMember(dest => dest.CurrentParticipants, 
                        opt => opt.MapFrom(src => src.Registrations.Count(r => r.Status == "Confirmed")))
                    .ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<EventDTO> Get()
        {
            var data = DataAccessFactory.EventData().Get();
            return GetMapper().Map<List<EventDTO>>(data);
        }

        public static EventDTO Get(int id)
        {
            var data = DataAccessFactory.EventData().Get(id);
            if (data == null) return null;
            return GetMapper().Map<EventDTO>(data);
        }

        public static bool Create(EventDTO obj)
        {
            var mapper = GetMapper();
            var eventObj = mapper.Map<Event>(obj);
            return DataAccessFactory.EventData().Create(eventObj);
        }

        public static bool Update(EventDTO obj)
        {
            var mapper = GetMapper();
            var eventObj = mapper.Map<Event>(obj);
            return DataAccessFactory.EventData().Update(eventObj);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.EventData().Delete(id);
        }

        public static List<EventDTO> GetUpcomingEvents()
        {
            var data = DataAccessFactory.EventData().GetUpcomingEvents();
            return GetMapper().Map<List<EventDTO>>(data);
        }

        public static List<EventDTO> SearchEvents(string searchTerm)
        {
            var data = DataAccessFactory.EventData().SearchEvents(searchTerm);
            return GetMapper().Map<List<EventDTO>>(data);
        }

        public static bool CheckEventCapacity(int eventId)
        {
            return DataAccessFactory.EventFeature().CheckEventCapacity(eventId);
        }

        public static decimal CalculateEventRevenue(int eventId)
        {
            return DataAccessFactory.EventFeature().CalculateEventRevenue(eventId);
        }

        public static string GenerateEventReport(int eventId)
        {
            return DataAccessFactory.EventFeature().GenerateEventReport(eventId);
        }
    }
}
