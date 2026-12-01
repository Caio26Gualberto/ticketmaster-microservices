using EventService.Application.Events.Dtos;
using EventService.Application.Events.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Ticketmaster.BuildingBlocks.Controllers;

namespace EventService.Controllers
{
    [Route("api/events")]
    public class EventsController : BaseController
    {
        private readonly IEventAppService _eventAppService;

        public EventsController(IEventAppService eventAppService)
        {
            _eventAppService = eventAppService;
        }

        [HttpGet]
        public async Task<ActionResult> List([FromQuery] EventListQueryDto query)
        {
            var result = await _eventAppService.List(query);
            return ToResponse(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> Get(Guid id)
        {
            var result = await _eventAppService.GetById(id);
            return ToResponse(result);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateEventInputDto input)
        {
            var result = await _eventAppService.Create(input);
            return ToResponse(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateEventInputDto input)
        {
            var result = await _eventAppService.Update(id, input);
            return ToResponse(result);
        }

        [HttpPost("{id:guid}/categories")]
        public async Task<ActionResult> AddCategory(Guid id, [FromBody] CreateTicketCategoryInputDto input)
        {
            var result = await _eventAppService.AddCategory(id, input);
            return ToResponse(result);
        }
    }
}
