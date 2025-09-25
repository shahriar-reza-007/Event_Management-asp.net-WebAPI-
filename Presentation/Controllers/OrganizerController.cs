using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Presentation.Controllers
{
    [RoutePrefix("api/organizers")]
    public class OrganizerController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var data = OrganizerService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = OrganizerService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("")]
        public HttpResponseMessage Create(OrganizerDTO obj)
        {
            var data = OrganizerService.Create(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("")]
        public HttpResponseMessage Update(OrganizerDTO obj)
        {
            var data = OrganizerService.Update(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = OrganizerService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("email/{email}")]
        public HttpResponseMessage GetByEmail(string email)
        {
            var data = OrganizerService.GetByEmail(email);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
