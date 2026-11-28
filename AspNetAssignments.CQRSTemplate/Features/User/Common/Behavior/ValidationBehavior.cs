using FluentValidation;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.User.Common.Behavior
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);
            var result = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failusers = result
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if(failusers.Count() > 0)
            {
                throw new ValidationException(failusers);
            }
            return await next();
        }
    }
}
