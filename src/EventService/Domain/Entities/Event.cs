using Ticketmaster.BuildingBlocks.Domain;

namespace EventService.Domain.Entities
{
    public class Event : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public List<TicketCategory> Categories { get; set; } = [];
    }
}
