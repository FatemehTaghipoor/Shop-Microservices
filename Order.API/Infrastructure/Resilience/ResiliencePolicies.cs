using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace Order.API.Infrastructure.Resilience;

public static class ResiliencePolicies
{
    public static AsyncRetryPolicy<HttpResponseMessage> RetryPolicy =>
        Policy<HttpResponseMessage>
            .Handle<Grpc.Core.RpcException>()
            .OrResult(r => !r.IsSuccessStatusCode)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (outcome, delay, attempt, _) =>
                {
                    Console.WriteLine($"[Retry] Attempt {attempt} after {delay.TotalSeconds}s");
                });

    public static AsyncCircuitBreakerPolicy<HttpResponseMessage> CircuitBreakerPolicy =>
        Policy<HttpResponseMessage>
            .Handle<Grpc.Core.RpcException>()
            .OrResult(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 3,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (_, delay) => Console.WriteLine($"[CircuitBreaker] OPEN for {delay.TotalSeconds}s"),
                onReset: () => Console.WriteLine("[CircuitBreaker] CLOSED"),
                onHalfOpen: () => Console.WriteLine("[CircuitBreaker] HALF-OPEN"));
}