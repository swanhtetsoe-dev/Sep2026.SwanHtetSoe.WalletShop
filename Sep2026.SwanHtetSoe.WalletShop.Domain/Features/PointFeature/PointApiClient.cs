using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class PointApiClient : IPointApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PointApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Result> ProcessEventAsync(ProcessEventRequest request)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("PointApi");
            var response = await client.PostAsJsonAsync("/api/v1/events/process", request);

            if (IsDisabledResponse(response)) return Result.Disabled();

            return response.IsSuccessStatusCode
                ? Result.Ok()
                : Result.Failure($"HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex) { return Result.Failure(ex.Message); }
    }

    public async Task<Result<AccountBalanceResponse>> GetBalanceAsync(string externalUserId)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("PointApi");
            var response = await client.GetAsync($"/api/v1/accounts/lookup/{externalUserId}");

            if (IsDisabledResponse(response)) return Result<AccountBalanceResponse>.Disabled();

            if (!response.IsSuccessStatusCode)
                return Result<AccountBalanceResponse>.Failure($"HTTP {(int)response.StatusCode}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = await JsonSerializer.DeserializeAsync<AccountBalanceResponse>(
                              await response.Content.ReadAsStreamAsync(), options);
            return data is null
                ? Result<AccountBalanceResponse>.Failure("Empty response")
                : Result<AccountBalanceResponse>.Ok(data);
        }
        catch (Exception ex) { return Result<AccountBalanceResponse>.Failure(ex.Message); }
    }

    public async Task<Result<List<RewardDto>>> GetActiveRewardsAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("PointApi");
            var response = await client.GetAsync("/api/v1/rewards/active");

            if (IsDisabledResponse(response)) return Result<List<RewardDto>>.Disabled();

            if (!response.IsSuccessStatusCode)
                return Result<List<RewardDto>>.Failure($"HTTP {(int)response.StatusCode}");

            var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = await System.Text.Json.JsonSerializer.DeserializeAsync<List<RewardDto>>(
                              await response.Content.ReadAsStreamAsync(), options);
            return data is null
                ? Result<List<RewardDto>>.Failure("Empty response")
                : Result<List<RewardDto>>.Ok(data);
        }
        catch (Exception ex) { return Result<List<RewardDto>>.Failure(ex.Message); }
    }

    public async Task<Result> ClaimRewardAsync(ClaimRewardRequest request)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("PointApi");
            var response = await client.PostAsJsonAsync("/api/v1/redemption/claim", request);

            if (IsDisabledResponse(response)) return Result.Disabled();

            return response.IsSuccessStatusCode
                ? Result.Ok()
                : Result.Failure($"HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex) { return Result.Failure(ex.Message); }
    }

    private static bool IsDisabledResponse(HttpResponseMessage response) =>
        response.StatusCode == HttpStatusCode.ServiceUnavailable &&
        response.ReasonPhrase == "PointApi is disabled in configuration";
}
