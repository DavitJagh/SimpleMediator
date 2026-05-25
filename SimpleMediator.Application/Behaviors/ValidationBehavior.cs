using FluentValidation;
using Mediator;
using SimpleMediator.Domain;
using System.Reflection;

namespace SimpleMediator.Application.Behaviors;

public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators) 
    : IPipelineBehavior<TMessage, TResponse> 
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(message, cancellationToken);
        }

        var context = new ValidationContext<TMessage>(message);

        var failures = validators
            .Select(v => v.Validate(context))
            .SelectMany(result => result.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errors = string.Join("; ", failures.Select(e => e.ErrorMessage));
            return CreateFailureResult(errors);
        }

        return await next(message, cancellationToken);
    }

    private TResponse CreateFailureResult(string errors)
    {
        var responseType = typeof(TResponse);

        if (responseType == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(errors);
        }
        else if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var method = responseType.GetMethod(nameof(Result.Failure), BindingFlags.Public | BindingFlags.Static);
            
            if (method != null)
            {
                return (TResponse)method.Invoke(null, new object[] { errors })!;
            }
        }

        throw new ValidationException(errors);
    }
}
