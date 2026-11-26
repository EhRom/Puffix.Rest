namespace Puffix.Rest;

public class EmptyToken : IEmptyToken
{
    public static IEmptyToken CreateNew()
    {
        return new EmptyToken();
    }
}
