namespace Xtramile.Application.Common.Exceptions;

public sealed class UpstreamServiceException(string message, Exception? innerException = null)
    : Exception(message, innerException);
