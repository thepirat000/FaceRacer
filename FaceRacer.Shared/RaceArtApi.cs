using FaceRacer.Shared.Dto.RaceArt;
using Period = FaceRacer.Shared.Dto.Period;

using System.Text;
using System.Text.Json;

namespace FaceRacer.Shared;

/// <summary>
/// Race Art "public" API client.
/// </summary>
public class RaceArtApi
{
    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public RaceArtApi(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<RankingByTimeResult?> GetRankingByTimeAsync(string trackSlug, string trackConfigurationId, string kartTypeId, Period period, CancellationToken cancellationToken)
    {
        var periodQueryString = period switch
        {
            Period.Day => "period=today",
            Period.Week => "period=this-week",
            Period.Month => $"period=month&period_configuration={DateTime.Today.Month:D2}-{DateTime.Today.Year}",
            Period.Year => $"period=year&period_configuration={DateTime.Today.Year}",
            Period.All => $"period=all-time",
            _ => throw new ArgumentOutOfRangeException(nameof(period), period, null)
        };

        var url = $"https://race.art/es/api/data/ranking-by-time-data?track_slug={trackSlug}&track_configuration_uuid={trackConfigurationId}&kart_type_uuid={kartTypeId}&{periodQueryString}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Add("X-Requested-With", "XMLHttpRequest");
        
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        var result = JsonSerializer.Deserialize<RankingByTimeResult>(json, SerializerOptions);

        return result;
    }

    public async Task<UserBestRankingResult?> GetUserBestRankingByTimeAsync(string userId, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"https://race.art/es/api/friends/{userId}/profile");

        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        var result = JsonSerializer.Deserialize<UserBestRankingResult>(json, SerializerOptions);

        return result;
    }

    public async Task<FaceRacer.Shared.Dto.SessionChartData?> GetSessionChartData(int userId, string sessionId)
    {
        /*
        using var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.racefacer.com/ajax/session/chart-data?user_id={userId}&session_id={sessionId}");

        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SessionChartDataResult>(json, SerializerOptions);
        
        return result?.data;
        */
        return null;
    }

    public async Task<FaceRacer.Shared.Dto.SessionBoxResponse> GetUserSessionsAsync(int kartId, int trackId, string? sessionUrlFormat, int userId, int maxSessions, bool includeLapDetails, CancellationToken cancellationToken)
    {
        var firstPage = await GetUserSessionsPageAsync(kartId, trackId, sessionUrlFormat, userId, 0, includeLapDetails, cancellationToken);

        if (firstPage.Error || !firstPage.Success)
        {
            return new FaceRacer.Shared.Dto.SessionBoxResponse
            {
                Success = firstPage.Success,
                Error = firstPage.Error,
                Total = firstPage.Total,
                Sessions = []
            };
        }

        var totalToFetch = Math.Min(Math.Max(0, maxSessions), firstPage.Total);
        var allSessions = firstPage.Sessions.ToList();

        if (allSessions.Count < totalToFetch)
        {
            var pageSize = firstPage.Sessions.Count;

            if (pageSize > 0)
            {
                var offsets = Enumerable
                    .Range(1, (int)Math.Ceiling((totalToFetch - pageSize) / (double)pageSize))
                    .Select(i => i * pageSize)
                    .Where(offset => offset < totalToFetch)
                    .ToArray();

                var tasks = offsets.Select(async startFrom =>
                {
                    var page = await GetUserSessionsPageAsync(kartId, trackId, sessionUrlFormat, userId, startFrom, includeLapDetails, cancellationToken);
                    return (StartFrom: startFrom, Page: page);
                });

                var results = await Task.WhenAll(tasks);

                foreach (var result in results.OrderBy(r => r.StartFrom))
                {
                    if (result.Page.Error || !result.Page.Success)
                    {
                        return new FaceRacer.Shared.Dto.SessionBoxResponse
                        {
                            Success = result.Page.Success,
                            Error = result.Page.Error,
                            Total = firstPage.Total,
                            Sessions = allSessions
                        };
                    }

                    allSessions.AddRange(result.Page.Sessions);

                    if (allSessions.Count >= totalToFetch)
                    {
                        break;
                    }
                }
            }
        }

        if (allSessions.Count > totalToFetch)
        {
            allSessions = allSessions.Take(totalToFetch).ToList();
        }

        return new FaceRacer.Shared.Dto.SessionBoxResponse
        {
            Success = true,
            Error = false,
            Total = firstPage.Total,
            Sessions = allSessions
        };
    }

    private async Task<FaceRacer.Shared.Dto.SessionBoxResponse> GetUserSessionsPageAsync(int kartId, int trackId, string? sessionUrlFormat, int userId, int startFrom, bool includeLapDetails, CancellationToken cancellationToken)
    {
        /*
        var url = $"https://www.racefacer.com/ajax/sessions-boxes?user_id={userId}&track_configuration_id={trackId}&period=all&start_from={startFrom}&only_victories=0&only_best_time_sessions=0&kart_id={kartId}";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

        var responseObject = JsonSerializer.Deserialize<SessionBoxResponse>(responseJson, SerializerOptions);

        responseObject!.Sessions = responseObject.Success ? SessionBoxesParser.Parse(responseObject.Html, sessionUrlFormat, includeLapDetails) : [];

        return responseObject;
        */
        return null;
    }
}
