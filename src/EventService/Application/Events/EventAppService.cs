using EventService.Application.Events.Dtos;
using EventService.Application.Events.Interfaces;
using EventService.Application.Tickets.Interfaces;
using EventService.Domain.Entities;
using Ticketmaster.BuildingBlocks.Pagination;
using Ticketmaster.BuildingBlocks.Repository;
using Ticketmaster.BuildingBlocks.Response;

namespace EventService.Application.Events
{
    public class EventAppService : IEventAppService
    {
        private const int NameMaxLength = 200;
        private const int VenueMaxLength = 200;
        private const int CategoryNameMaxLength = 100;
        private const int CategoryMaxQuantity = 50_000;

        private readonly IRepository<Event> _events;
        private readonly IRepository<TicketCategory> _categories;
        private readonly ITicketRepository _tickets;

        public EventAppService(IRepository<Event> events, IRepository<TicketCategory> categories, ITicketRepository tickets)
        {
            _events = events;
            _categories = categories;
            _tickets = tickets;
        }

        public async Task<Result<PagedResultDto<EventListItemDto>>> List(EventListQueryDto query)
        {
            query.Normalize();

            var now = DateTime.UtcNow;
            var search = query.Search?.Trim().ToLower();

            var options = new QueryOptions<Event>
            {
                Predicate = x =>
                    (query.IncludePast || x.StartsAt >= now) &&
                    (string.IsNullOrEmpty(search) || x.Name.ToLower().Contains(search) || x.Venue.ToLower().Contains(search)),
                Includes = [x => x.Categories],
                OrderBy = q => q.OrderBy(x => x.StartsAt).ThenBy(x => x.Id),
                AsNoTracking = true,
                Skip = query.Skip,
                Take = query.PageSize
            };

            var total = await _events.CountAsync(options);
            var events = await _events.ListAsync(options);

            var available = await _tickets.CountAvailableByCategoryAsync(
                events.SelectMany(e => e.Categories).Select(c => c.Id));

            var items = events.Select(e =>
            {
                var categories = e.Categories.Where(c => !c.IsDeleted).ToList();

                return new EventListItemDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Venue = e.Venue,
                    StartsAt = e.StartsAt,
                    LowestPrice = categories.Count == 0 ? null : categories.Min(c => c.Price),
                    AvailableQuantity = categories.Sum(c => available.GetValueOrDefault(c.Id))
                };
            }).ToList();

            return Result<PagedResultDto<EventListItemDto>>.Ok(
                PagedResultDto<EventListItemDto>.Create(items, query.Page, query.PageSize, total),
                "EVENTS_LISTED", "Events listed successfully");
        }

        public async Task<Result<EventDto>> GetById(Guid id)
        {
            var ev = await FindAsync(id, asNoTracking: true);

            if (ev == null)
                return Result<EventDto>.Fail(EventNotFound());

            var available = await _tickets.CountAvailableByCategoryAsync(ev.Categories.Select(c => c.Id));

            return Result<EventDto>.Ok(Map(ev, available), "EVENT_FOUND", "Event found successfully");
        }

        public async Task<Result<EventDto>> Create(CreateEventInputDto input)
        {
            var validation = ValidateEvent(input.Name, input.Venue, input.StartsAt);

            if (validation != null)
                return Result<EventDto>.Fail(validation);

            var duplicated = input.Categories
                .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Any(g => g.Count() > 1);

            if (duplicated)
                return Result<EventDto>.Fail(new Error(
                    "CATEGORY_NAME_DUPLICATED", "Category names must be unique within an event", ErrorType.Validation));

            foreach (var category in input.Categories)
            {
                var categoryValidation = ValidateCategory(category);

                if (categoryValidation != null)
                    return Result<EventDto>.Fail(categoryValidation);
            }

            var ev = new Event
            {
                Name = input.Name.Trim(),
                Venue = input.Venue.Trim(),
                StartsAt = ToUtc(input.StartsAt),
                Categories = input.Categories.Select(BuildCategory).ToList()
            };

            await _events.AddAsync(ev);

            return Result<EventDto>.Ok(Map(ev, AllAvailable(ev.Categories)), "EVENT_CREATED", "Event created successfully");
        }

        public async Task<Result<EventDto>> Update(Guid id, UpdateEventInputDto input)
        {
            var validation = ValidateEvent(input.Name, input.Venue, input.StartsAt);

            if (validation != null)
                return Result<EventDto>.Fail(validation);

            var ev = await FindAsync(id, asNoTracking: false);

            if (ev == null)
                return Result<EventDto>.Fail(EventNotFound());

            ev.Name = input.Name.Trim();
            ev.Venue = input.Venue.Trim();
            ev.StartsAt = ToUtc(input.StartsAt);

            await _events.UpdateAsync(ev);

            var available = await _tickets.CountAvailableByCategoryAsync(ev.Categories.Select(c => c.Id));

            return Result<EventDto>.Ok(Map(ev, available), "EVENT_UPDATED", "Event updated successfully");
        }

        public async Task<Result<TicketCategoryDto>> AddCategory(Guid eventId, CreateTicketCategoryInputDto input)
        {
            var validation = ValidateCategory(input);

            if (validation != null)
                return Result<TicketCategoryDto>.Fail(validation);

            var ev = await _events.FirstOrDefaultAsync(new QueryOptions<Event>
            {
                Predicate = x => x.Id == eventId,
                AsNoTracking = true
            });

            if (ev == null)
                return Result<TicketCategoryDto>.Fail(EventNotFound());

            var name = input.Name.Trim();

            var nameTaken = await _categories.CountAsync(new QueryOptions<TicketCategory>
            {
                Predicate = x => x.EventId == eventId && x.Name.ToLower() == name.ToLower()
            }) > 0;

            if (nameTaken)
                return Result<TicketCategoryDto>.Fail(new Error(
                    "CATEGORY_NAME_TAKEN", "A category with this name already exists for this event", ErrorType.Conflict));

            var category = BuildCategory(input);
            category.EventId = eventId;

            await _categories.AddAsync(category);

            return Result<TicketCategoryDto>.Ok(MapCategory(category, category.TotalQuantity), "CATEGORY_ADDED", "Category added successfully");
        }

        private Task<Event?> FindAsync(Guid id, bool asNoTracking) =>
            _events.FirstOrDefaultAsync(new QueryOptions<Event>
            {
                Predicate = x => x.Id == id,
                Includes = [x => x.Categories],
                AsNoTracking = asNoTracking
            });

        private static TicketCategory BuildCategory(CreateTicketCategoryInputDto input)
        {
            var category = new TicketCategory
            {
                Name = input.Name.Trim(),
                Price = input.Price,
                TotalQuantity = input.TotalQuantity
            };

            category.Tickets = Enumerable.Range(0, input.TotalQuantity)
                .Select(_ => new Ticket { TicketCategoryId = category.Id })
                .ToList();

            return category;
        }

        private static Error? ValidateEvent(string name, string venue, DateTime startsAt)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new Error("EVENT_NAME_REQUIRED", "Event name is required", ErrorType.Validation);

            if (name.Trim().Length > NameMaxLength)
                return new Error("EVENT_NAME_TOO_LONG", $"Event name must have at most {NameMaxLength} characters", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(venue))
                return new Error("EVENT_VENUE_REQUIRED", "Event venue is required", ErrorType.Validation);

            if (venue.Trim().Length > VenueMaxLength)
                return new Error("EVENT_VENUE_TOO_LONG", $"Event venue must have at most {VenueMaxLength} characters", ErrorType.Validation);

            if (ToUtc(startsAt) <= DateTime.UtcNow)
                return new Error("EVENT_DATE_IN_PAST", "Event date must be in the future", ErrorType.Validation);

            return null;
        }

        private static Error? ValidateCategory(CreateTicketCategoryInputDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
                return new Error("CATEGORY_NAME_REQUIRED", "Category name is required", ErrorType.Validation);

            if (input.Name.Trim().Length > CategoryNameMaxLength)
                return new Error("CATEGORY_NAME_TOO_LONG", $"Category name must have at most {CategoryNameMaxLength} characters", ErrorType.Validation);

            if (input.Price < 0)
                return new Error("CATEGORY_PRICE_INVALID", "Category price cannot be negative", ErrorType.Validation);

            if (input.TotalQuantity <= 0)
                return new Error("CATEGORY_QUANTITY_INVALID", "Category quantity must be greater than zero", ErrorType.Validation);

            if (input.TotalQuantity > CategoryMaxQuantity)
                return new Error("CATEGORY_QUANTITY_TOO_LARGE", $"Category quantity must be at most {CategoryMaxQuantity}", ErrorType.Validation);

            return null;
        }

        private static DateTime ToUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

        private static Error EventNotFound() =>
            new("EVENT_NOT_FOUND", "Event not found", ErrorType.NotFound);

        private static Dictionary<Guid, int> AllAvailable(IEnumerable<TicketCategory> categories) =>
            categories.ToDictionary(c => c.Id, c => c.TotalQuantity);

        private static EventDto Map(Event ev, Dictionary<Guid, int> available) => new()
        {
            Id = ev.Id,
            Name = ev.Name,
            Venue = ev.Venue,
            StartsAt = ev.StartsAt,
            CreatedAt = ev.CreatedAt,
            UpdatedAt = ev.UpdatedAt,
            Categories = ev.Categories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Price)
                .Select(c => MapCategory(c, available.GetValueOrDefault(c.Id)))
                .ToList()
        };

        private static TicketCategoryDto MapCategory(TicketCategory c, int available) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Price = c.Price,
            TotalQuantity = c.TotalQuantity,
            AvailableQuantity = available
        };
    }
}
