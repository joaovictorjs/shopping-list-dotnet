using System;
using ShoppingList.Results;

namespace ShoppingList.Models;

public class User
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public DateTime CreatedAt = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    private User() { }

    private User(string name, string password)
    {
        Name = name;
        Password = password;
    }

    public static Result<User> Create(string name, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new Error(
                "O nome não pode ser vazio ou nulo.",
                StatusCodes.Status422UnprocessableEntity
            );
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return new Error(
                "A senha não pode ser vazia ou nula.",
                StatusCodes.Status422UnprocessableEntity
            );
        }

        var user = new User(name, password);
        return user;
    }
}
