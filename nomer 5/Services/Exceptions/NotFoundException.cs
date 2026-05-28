namespace nomer_5.Services.Exceptions;

public sealed class NotFoundException(string message) : Exception(message);
