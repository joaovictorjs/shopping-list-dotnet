using System;

namespace ShoppingList.Results;

public union Result(Success, Error);

public union Result<T>(T, Error);
