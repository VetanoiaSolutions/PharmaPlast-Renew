namespace Pharmaplast.Domain.Exceptions
{
    public class NotFoundException(string what) : Exception($"{what} not found");
}
