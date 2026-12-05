using System;
using Microsoft.EntityFrameworkCore;
using ShoppingList.Contexts;
using ShoppingList.Models;
using ShoppingList.Requests;
using ShoppingList.Results;

namespace ShoppingList.UseCases;

public interface ICreateUserUseCase
{
    Task<Result> ExecuteAsync(CreateUserRequest request, CancellationToken ct);
}

public class CreateUserUseCase(AppDbContext context) : ICreateUserUseCase
{
    public async Task<Result> ExecuteAsync(CreateUserRequest request, CancellationToken ct)
    {
        var alreadyExists = await context.Users.Where(u => u.Name == request.Name).AnyAsync(ct);
        if (alreadyExists)
            return new Error("User already exists.", StatusCodes.Status409Conflict);

        var encryptedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var createUserResult = User.Create(request.Name, encryptedPassword);
        if (createUserResult is Error error)
            return error;

        context.Users.Add((User)createUserResult.Value);
        await context.SaveChangesAsync(ct);

        return new Success();
    }
}
