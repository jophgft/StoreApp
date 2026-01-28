namespace StoreApp.Domain.Exceptions;

public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string message) : base(message)
    {
    }

    public ReglaNegocioException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
