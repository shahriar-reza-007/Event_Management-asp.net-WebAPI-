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
    [RoutePrefix("api/events")]
    public class EventController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var data = EventService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = EventService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("")]
        public HttpResponseMessage Create(EventDTO obj)
        {
            var data = EventService.Create(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("")]
        public HttpResponseMessage Update(EventDTO obj)
        {
            var data = EventService.Update(obj);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = EventService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("upcoming")]
        public HttpResponseMessage GetUpcomingEvents()
        {
            var data = EventService.GetUpcomingEvents();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("search/{term}")]
        public HttpResponseMessage SearchEvents(string term)
        {
            var data = EventService.SearchEvents(term);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}/capacity")]
        public HttpResponseMessage CheckCapacity(int id)
        {
            var data = EventService.CheckEventCapacity(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}/revenue")]
        public HttpResponseMessage GetRevenue(int id)
        {
            var data = EventService.CalculateEventRevenue(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}/report")]
        public HttpResponseMessage GenerateReport(int id)
        {
            var data = EventService.GenerateEventReport(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}