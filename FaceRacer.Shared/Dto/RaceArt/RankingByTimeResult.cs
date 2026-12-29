using System.Text.Json.Serialization;

namespace FaceRacer.Shared.Dto.RaceArt;


public class RankingByTimeResult
{
    [JsonPropertyName("track_name")]
    public string TrackName { get; set; }

    [JsonPropertyName("driven_kart_uuids")]
    public List<string> DrivenKartUuids { get; set; }

    [JsonPropertyName("ranking")]
    public List<Ranking> Ranking { get; set; }
}


public class ProfilePhotoUrls
{
    [JsonPropertyName("webp")]
    public string Webp { get; set; }

    [JsonPropertyName("jpg")]
    public string Jpg { get; set; }
}

public class Ranking
{
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; }

    [JsonPropertyName("last_name")]
    public string LastName { get; set; }

    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; }

    [JsonPropertyName("best_time")]
    public string BestTime { get; set; }

    [JsonPropertyName("kart_type")]
    public string? KartType { get; set; }

    [JsonPropertyName("diff")]
    public string Diff { get; set; }

    [JsonPropertyName("gap")]
    public string Gap { get; set; }

    [JsonPropertyName("date")]
    public string Date { get; set; }

    [JsonPropertyName("rank")]
    public string Rank { get; set; }

    [JsonPropertyName("profile_photo_urls")]
    public ProfilePhotoUrls ProfilePhotoUrls { get; set; }

    [JsonPropertyName("uuid")]
    public string Uuid { get; set; }

    [JsonPropertyName("client_uuid")]
    public string ClientUuid { get; set; }

    [JsonPropertyName("heat_uuid")]
    public string HeatUuid { get; set; }

    [JsonPropertyName("profile_url")]
    public string ProfileUrl { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

