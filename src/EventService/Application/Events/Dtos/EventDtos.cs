using Ticketmaster.BuildingBlocks.Pagination;

namespace EventService.Application.Events.Dtos
{
    public class EventDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<TicketCategoryDto> Categories { get; set; } = [];
    }

    public class EventListItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public decimal? LowestPrice { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class TicketCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class EventListQueryDto : PagedRequestDto
    {
        public string? Search { get; set; }
        public bool IncludePast { get; set; }
    }

    public class CreateEventInputDto
    {
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public List<CreateTicketCategoryInputDto> Categories { get; set; } = [];
    }

    public class UpdateEventInputDto
    {
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
    }

    public class CreateTicketCategoryInputDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
    }
}
