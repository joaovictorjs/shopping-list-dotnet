using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingList.Requests;
using ShoppingList.Results;
using ShoppingList.UseCases;

namespace ShoppingList.Controllers
{
    [Route("users")]
    [ApiController]
    public class UsersController(ICreateUserUseCase createUserUseCase) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IResult> CreateUserAsync(
            [FromBody] CreateUserRequest request,
            CancellationToken ct
        )
        {
            var createResult = await createUserUseCase.ExecuteAsync(request, ct);
            if (createResult is Error error)
                return TypedResults.Problem(detail: error.Message, statusCode: error.StatusCode);

            return TypedResults.Created();
        }
    }
}
