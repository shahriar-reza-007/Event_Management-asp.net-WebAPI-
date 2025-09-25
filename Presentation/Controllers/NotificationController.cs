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
    [RoutePrefix("api/notifications")]
    public class NotificationController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var data = NotificationService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = NotificationService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("")]
        public HttpResponseMessage Create(NotificationDTO obj)
        {
            var data = NotificationService.Create(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("")]
        public HttpResponseMessage Update(NotificationDTO obj)
        {
            var data = NotificationService.Update(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = NotificationService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("unsent")]
        public HttpResponseMessage GetUnsent()
        {
            var data = NotificationService.GetUnsentNotifications();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("event/{eventId}")]
        public HttpResponseMessage GetByEvent(int eventId)
        {
            var data = NotificationService.GetNotificationsByEvent(eventId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
