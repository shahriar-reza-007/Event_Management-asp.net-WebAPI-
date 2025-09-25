using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class RegistrationService
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Registration, EventRegistrationDTO>()
                    .ForMember(dest => dest.ParticipantName, 
                        opt => opt.MapFrom(src => src.Participant.Name))
                    .ForMember(dest => dest.EventName, 
                        opt => opt.MapFrom(src => src.Event.Name))
                    .ReverseMap();
            });
            return new Mapper(config);
        }
        public static EventRegistrationDTO RegisterParticipant(int eventId, int participantId)
        {
            try
            {
                var registration = DataAccessFactory.RegistrationData().RegisterParticipant(eventId, participantId);
                return GetMapper().Map<EventRegistrationDTO>(registration);
            }
            catch (Exception ex)
            {
                throw new Exception($"Registration failed: {ex.Message}");
            }
        }

        public static bool CancelRegistration(int eventId, int participantId)
        {
            return DataAccessFactory.RegistrationData().CancelRegistration(eventId, participantId);
        }

        public static List<EventRegistrationDTO> GetEventRegistrations(int eventId)
        {
            var data = DataAccessFactory.RegistrationData().GetRegistrationsByEvent(eventId);
            return GetMapper().Map<List<EventRegistrationDTO>>(data);
        }

        public static bool CheckEventCapacity(int eventId)
        {
            return DataAccessFactory.RegistrationData().CheckEventCapacity(eventId);
        }

        public static bool IsParticipantRegistered(int eventId, int participantId)
        {
            return DataAccessFactory.RegistrationData().IsParticipantRegistered(eventId, participantId);
        }
    }
}
