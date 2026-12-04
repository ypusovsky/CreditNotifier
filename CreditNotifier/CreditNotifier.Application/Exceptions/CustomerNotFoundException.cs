namespace CreditNotifier.Application.Exceptions
{
    public class CustomerNotFoundException(string creditNumber)
        : Exception($"Customer {creditNumber} was not found.")
    {
    }
}
