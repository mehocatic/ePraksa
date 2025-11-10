namespace ePraksa.Application.Common.Exceptions;

public sealed class ePraksaNotFoundException : Exception
{
    public ePraksaNotFoundException(string message) : base(message) { }
}
