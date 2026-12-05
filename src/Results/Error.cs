namespace ShoppingList.Results;

public record class Error(string Message, int? StatusCode, Exception? Exception = null);
