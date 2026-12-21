namespace EmberATMReconMobile.Services;

public class ApiBusinessException : Exception
{
    public ApiBusinessException(string message)
        : base(message)
    {
    }
}