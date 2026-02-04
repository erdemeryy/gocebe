using GOCEBEUIWEB.Helpers;
using System.Net;

namespace GOCEBEUIWEB.Services.GocebeApi;

public sealed class GocebeApiAuthHandler : DelegatingHandler
{
    private readonly ICookieHelper _cookieHelper;

    public GocebeApiAuthHandler(ICookieHelper cookieHelper)
    {
        _cookieHelper = cookieHelper;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _cookieHelper.GetAccessToken();
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}
