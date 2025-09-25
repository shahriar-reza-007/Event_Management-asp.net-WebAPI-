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
    public class ParticipantService
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Participant, ParticipantDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<ParticipantDTO> Get()
        {
            var data = DataAccessFactory.ParticipantData().Get();
            return GetMapper().Map<List<ParticipantDTO>>(data);
        }

        public static ParticipantDTO Get(int id)
        {
            var data = DataAccessFactory.ParticipantData().Get(id);
            return GetMapper().Map<ParticipantDTO>(data);
        }

        public static bool Create(ParticipantDTO obj)
        {
            var mapper = GetMapper();
            var participant = mapper.Map<Participant>(obj);
            return DataAccessFactory.ParticipantData().Create(participant);
        }

        public static bool Update(ParticipantDTO obj)
        {
            var mapper = GetMapper();
            var participant = mapper.Map<Participant>(obj);
            return DataAccessFactory.ParticipantData().Update(participant);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.ParticipantData().Delete(id);
        }

        public static ParticipantDTO GetByEmail(string email)
        {
            var data = DataAccessFactory.ParticipantData().GetByEmail(email);
            return GetMapper().Map<ParticipantDTO>(data);
        }

        public static List<ParticipantDTO> GetParticipantsByEvent(int eventId)
        {
            var data = DataAccessFactory.ParticipantData().GetParticipantsByEvent(eventId);
            return GetMapper().Map<List<ParticipantDTO>>(data);
        }
    }
}
