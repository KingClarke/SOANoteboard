namespace SOANoteboard.Exceptions
{
    // Thrown when a requested record doesn't exist, or isn't visible to this user
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // Thrown when a request conflicts with existing data, e.g. a duplicate name
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }
}