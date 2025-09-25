using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Presentation.Controllers
{

    [RoutePrefix("api/registrations")]
    public class RegistrationController : ApiController
    {
        [HttpPost]
        [Route("register")]
        public HttpResponseMessage RegisterParticipant(int eventId, int participantId)
        {
            try
            {
                var data = RegistrationService.RegisterParticipant(eventId, participantId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (System.Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [Route("cancel")]
        public HttpResponseMessage CancelRegistration(int eventId, int participantId)
        {
            var data = RegistrationService.CancelRegistration(eventId, participantId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("event/{eventId}")]
        public HttpResponseMessage GetEventRegistrations(int eventId)
        {
            var data = RegistrationService.GetEventRegistrations(eventId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("event/{eventId}/capacity")]
        public HttpResponseMessage CheckCapacity(int eventId)
        {
            var data = RegistrationService.CheckEventCapacity(eventId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("event/{eventId}/participant/{participantId}")]
        public HttpResponseMessage IsRegistered(int eventId, int participantId)
        {
            var data = RegistrationService.IsParticipantRegistered(eventId, participantId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
