using Gocebe.Application.Common;

namespace Gocebe.Application.Contracts;

public interface IEmailVerificationService
{
    Task<Result> SendVerificationEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Result> VerifyEmailAsync(string email, string token, CancellationToken cancellationToken = default);
}
