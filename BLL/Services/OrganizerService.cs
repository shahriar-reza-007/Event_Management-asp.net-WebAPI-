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
    public class OrganizerService
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Organizer, OrganizerDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<OrganizerDTO> Get()
        {
            var data = DataAccessFactory.OrganizerData().Get();
            return GetMapper().Map<List<OrganizerDTO>>(data);
        }

        public static OrganizerDTO Get(int id)
        {
            var data = DataAccessFactory.OrganizerData().Get(id);
            return GetMapper().Map<OrganizerDTO>(data);
        }

        public static bool Create(OrganizerDTO obj)
        {
            var mapper = GetMapper();
            var organizer = mapper.Map<Organizer>(obj);
            return DataAccessFactory.OrganizerData().Create(organizer);
        }

        public static bool Update(OrganizerDTO obj)
        {
            var mapper = GetMapper();
            var organizer = mapper.Map<Organizer>(obj);
            return DataAccessFactory.OrganizerData().Update(organizer);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.OrganizerData().Delete(id);
        }

        public static OrganizerDTO GetByEmail(string email)
        {
            var data = DataAccessFactory.OrganizerData().GetByEmail(email);
            return GetMapper().Map<OrganizerDTO>(data);
        }
    }
}
