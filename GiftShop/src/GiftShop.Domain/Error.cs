namespace GiftShop.Domain;

public enum ErrorKind
{
    Validation,
    NotFound,
    Conflict,
}

public sealed record Error(string Code, string Message, ErrorKind Kind = ErrorKind.Validation);
