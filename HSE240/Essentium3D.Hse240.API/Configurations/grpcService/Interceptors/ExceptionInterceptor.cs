using Essentium3D.Internal.Domain.Error;
using Grpc.Core;
using Grpc.Core.Interceptors;
using System;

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

        public override AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
            ClientInterceptorContext<TRequest, TResponse> context,
            AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation)
            where TRequest : class
            where TResponse : class
        {
            var continuated = continuation(context);

            return continuated;
        }

        public override AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
            ClientInterceptorContext<TRequest, TResponse> context,
            AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation)
            where TRequest : class
            where TResponse : class
        {
            var continuated = continuation(context);

            return continuated;
        }

        public async override Task ServerStreamingServerHandler<TRequest, TResponse>(TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context, ServerStreamingServerMethod<TRequest, TResponse> continuation)
        {
            try
            {
                var result = base.ServerStreamingServerHandler(request, responseStream, context, continuation);
                await result;
            }
            catch (EssentiumException essentiumException)
            {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", essentiumException.ErrorCode.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, essentiumException.Message), data, essentiumException.Message);
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.ToString()));

            }
         
        }

        public override  AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation)
        {
            try
            {
                return continuation(request, context);
            }
            catch (EssentiumException essentiumException)
            {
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
