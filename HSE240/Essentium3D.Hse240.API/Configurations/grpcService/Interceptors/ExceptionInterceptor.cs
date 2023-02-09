using Essentium3D.Internal.Domain.Error;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace Essentium3D.Hse240.API.Configurations.grpcService.Interceptors
{
    public class ExceptionInterceptor : Interceptor
    {

        public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
       TRequest request,
       ServerCallContext context,
       UnaryServerMethod<TRequest, TResponse> continuation)
        {
            try
            {
                return await continuation(request, context);
            }
            catch (EssentiumException essentiumException)
            {
                var httpContext = context.GetHttpContext();
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                Metadata data = new Metadata();
                data.Add("EssentiumCode", essentiumException.ErrorCode.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, essentiumException.Message), data, essentiumException.Message);
            }
            catch (Exception exception)
            {
                throw new RpcException(new Status(StatusCode.Internal, exception.ToString()));
            }
        }
    }
}
