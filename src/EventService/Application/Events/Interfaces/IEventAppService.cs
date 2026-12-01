using EventService.Application.Events.Dtos;
using Ticketmaster.BuildingBlocks.Pagination;
using Ticketmaster.BuildingBlocks.Response;

namespace EventService.Application.Events.Interfaces
{
    public interface IEventAppService
    {
        Task<Result<PagedResultDto<EventListItemDto>>> List(EventListQueryDto query);
        Task<Result<EventDto>> GetById(Guid id);
        Task<Result<EventDto>> Create(CreateEventInputDto input);
        Task<Result<EventDto>> Update(Guid id, UpdateEventInputDto input);
        Task<Result<TicketCategoryDto>> AddCategory(Guid eventId, CreateTicketCategoryInputDto input);
    }
}
