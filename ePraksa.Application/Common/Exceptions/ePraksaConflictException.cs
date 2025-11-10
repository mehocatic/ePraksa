namespace ePraksa.Application.Common.Exceptions;

public sealed class ePraksaConflictException : Exception
{
    public ePraksaConflictException(string message) : base(message) { }
}
