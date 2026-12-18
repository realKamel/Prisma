using Prisma.Infrastructure.ExternalServices.Jev.DTOs;
using Refit;

namespace Prisma.Infrastructure.ExternalServices.Jev;

/// <summary>
/// Defines the HTTP client for interacting with the TypeSafe System One API.
/// </summary>
internal interface IDecisionModelClient
{
    /// <summary>
    /// Evaluates one or more decision model questions against the provided state.
    /// </summary>
    /// <param name="input">
    /// The request containing the model configuration, evaluation state,
    /// and questions to evaluate.
    /// </param>
    /// <param name="cancellationToken">
    /// A token used to cancel the HTTP request.
    /// </param>
    /// <returns>
    /// The decision model response containing the evaluation results.
    /// </returns>
    [Post("/v1/systemone")]
    Task<SystemOneResponse> EvaluateAsync(
        SystemOneRequest input,
        CancellationToken cancellationToken = default
    );
}
