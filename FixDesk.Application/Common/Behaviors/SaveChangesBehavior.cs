using FixDesk.Application.Common.Abstractions;
using MediatR;

namespace FixDesk.Application.Common.Behaviors
{
    // Saves every ICommand automatically after its handler finishes.
    // ITransactionCommand handlers run inside one transaction: handler work + the automatic
    // save are committed together, and any error rolls the whole thing back.
    public sealed class SaveChangesBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!IsCommand(request))
                return await next();

            if (!IsTransactionCommand(request))
            {
                var response = await next();
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return response;
            }

            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var response = await next();
                await unitOfWork.SaveChangesAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                return response;
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        // Void commands carry the markers directly; result commands are detected by
        // the generic definitions (ICommand<> / ITransactionCommand<>) on their type.
        private static bool IsCommand(TRequest request)
            => request is ICommand
               || typeof(TRequest).GetInterfaces().Any(i =>
                   i.IsGenericType &&
                   (i.GetGenericTypeDefinition() == typeof(ICommand<>)
                    || i.GetGenericTypeDefinition() == typeof(ITransactionCommand<>)));

        private static bool IsTransactionCommand(TRequest request)
            => request is ITransactionCommand
               || typeof(TRequest).GetInterfaces().Any(i =>
                   i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ITransactionCommand<>));
    }
}
