// Custom exception
public class SessionExpiredException : Exception
{
    public SessionExpiredException() : base("Session expired. Please log in again.") { }
}