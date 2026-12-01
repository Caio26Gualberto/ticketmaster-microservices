namespace Ticketmaster.BuildingBlocks.Response
{
    public class Error
    {
        public string Code { get; }
        public string Message { get; }
        public ErrorType Type { get; }

        public Error(string code, string message, ErrorType type)
        {
            Code = code;
            Message = message;
            Type = type;
        }
    }

    public enum ErrorType
    {
        Validation = 0,
        NotFound = 1,
        Unauthorized = 2,
        Forbidden = 3,
        Conflict = 4,
        Unexpected = 5
    }
}
