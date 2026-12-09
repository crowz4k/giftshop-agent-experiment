using GiftShop.Domain;

namespace GiftShop.Api;

public static class ErrorExtensions
{
    public static IResult ToProblem(this Error error) =>
        TypedResults.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: error.Kind switch
            {
                ErrorKind.NotFound => StatusCodes.Status404NotFound,
                ErrorKind.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest,
            });
}
