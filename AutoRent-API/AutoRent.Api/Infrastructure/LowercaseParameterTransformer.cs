using Microsoft.AspNetCore.Routing;

namespace AutoRent.Api.Infrastructure
{
    /// <summary>
    /// Met en minuscules la valeur du jeton [controller] dans [Route("api/[controller]")] :
    /// les URL deviennent /api/categories et /api/voitures (Swagger, en-tête Location, Postman).
    /// </summary>
    public class LowercaseParameterTransformer : IOutboundParameterTransformer
    {
        public string? TransformOutbound(object? value)
        {
            return value?.ToString()?.ToLowerInvariant();
        }
    }
}
