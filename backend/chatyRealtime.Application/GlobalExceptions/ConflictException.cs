using System;

namespace chatyRealtime.Application.GlobalExceptions;

public class ConflictException(string message) : Exception(message)
{

}
