using GOCEBEUIWEB.DTOs.Common;

namespace GOCEBEUIWEB.Services.GocebeApi;

public interface IGocebeApiClient
{
    Task<ApiResult<T>?> GetAsync<T>(string path, CancellationToken ct = default) where T : class;
    Task<ApiResult<T>?> PostAsync<T>(string path, object? body, CancellationToken ct = default) where T : class;
    Task<ApiResult<T>?> PutAsync<T>(string path, object body, CancellationToken ct = default) where T : class;
    Task<ApiResult<T>?> DeleteAsync<T>(string path, CancellationToken ct = default) where T : class;
    Task<T?> PostUnauthAsync<T>(string path, object body, CancellationToken ct = default) where T : class;
    Task<ApiResult<T>?> PostNoBodyAsync<T>(string path, CancellationToken ct = default) where T : class;
    Task<bool> PostNoContentAsync(string path, object? body, CancellationToken ct = default);
}
