using MediatR;

namespace FixDesk.Application.Common.Abstractions
{

    // Marks a command as a write flow. SaveChangesBehavior detects it (directly or through
    // ICommand<TResponse>) and saves automatically after the handler finishes.
    public interface ICommand : IRequest;

    // Marks a command that additionally needs a database transaction around
    // handler + automatic save (multi-save / multi-entity flows).
    public interface ITransactionCommand : ICommand;

    // Command returning a result. Detected by the pipeline through the generic definition.
    public interface ICommand<TResponse> : IRequest<TResponse>;

    // Returning transaction command: mirrors ICommand<TResponse> by not inheriting
    // the void marker chain (MediatR resolves IRequest twice otherwise). The pipeline
    // detects it through the ITransactionCommand<> generic definition instead.
    public interface ITransactionCommand<TResponse> : IRequest<TResponse>;
}
