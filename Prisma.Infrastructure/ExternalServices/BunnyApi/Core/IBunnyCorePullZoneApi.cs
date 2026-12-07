using Prisma.Infrastructure.ExternalServices.BunnyApi.Core.PullZoneApi.GetPullZone;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core.PullZoneApi.UpdatePullZone;
using Refit;

namespace Prisma.Infrastructure.ExternalServices.BunnyApi.Core;

public interface IBunnyCorePullZoneApi
{
    /// <summary>
    /// Retrieves the detailed configuration of a specific Pull Zone by its ID.
    /// </summary>
    /// <param name="id">The unique ID of the Pull Zone.</param>
    /// <param name="includeCertificate">Determines if the result hostnames should contain the SSL certificate.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The requested PullZoneModel.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if id is less than or equal to 0.</exception>
    /// <exception cref="ApiException">Thrown when the API returns an error status code (401, 404, 500).</exception>
    [Get("/pullzone/{id}")]
    Task<GetPullZoneResponse> GetPullZoneAsync(
        [AliasAs("id")] long id,
        [Query] bool? includeCertificate = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates the configuration of an existing Pull Zone.
    /// </summary>
    /// <remarks>
    /// Calls <c>POST /pullzone/{id}</c>. Only the properties set on <paramref name="request"/> are changed.
    /// When using a scoped API key, the <c>PullZone.Update</c> permission is required.
    /// </remarks>
    /// <param name="id">The ID of the Pull Zone to update.</param>
    /// <param name="request">The Pull Zone settings to apply.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The updated Pull Zone, as returned by the API.</returns>
    /// <exception cref="ApiException">
    /// Thrown when the API returns an error status code: 400 (model validation failed),
    /// 401 (authorization failed), 404 (Pull Zone not found), or 500 (internal server error).
    /// </exception>
    [Post("/pullzone/{id}")]
    Task<UpdatePullZoneRequestResponse> UpdatePullZoneAsync(
        [AliasAs("id")] long id,
        [Body] UpdatePullZoneRequest request,
        CancellationToken cancellationToken = default
    );
}
