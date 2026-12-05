using System.Text.Json.Serialization;

namespace ShoppingList.Requests;

public record CreateUserRequest(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("password")] string Password
);
