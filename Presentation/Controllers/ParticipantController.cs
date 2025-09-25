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
    [RoutePrefix("api/participants")]
    public class ParticipantController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var data = ParticipantService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ParticipantService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("")]
        public HttpResponseMessage Create(ParticipantDTO obj)
        {
            var data = ParticipantService.Create(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("")]
        public HttpResponseMessage Update(ParticipantDTO obj)
        {
            var data = ParticipantService.Update(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = ParticipantService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("email/{email}")]
        public HttpResponseMessage GetByEmail(string email)
        {
            var data = ParticipantService.GetByEmail(email);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("event/{eventId}")]
        public HttpResponseMessage GetByEvent(int eventId)
        {
            var data = ParticipantService.GetParticipantsByEvent(eventId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}