using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleMediator.Domain;

public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public new static Result<T> Failure(string error) => new() { IsSuccess = false, ErrorMessage = error };
}
