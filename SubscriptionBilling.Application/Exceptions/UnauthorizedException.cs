namespace SubscriptionBilling.Application.Exceptions;
public class UnauthorizedException : exception
{
    public UnauthorizedException(string message):base(message){}
}