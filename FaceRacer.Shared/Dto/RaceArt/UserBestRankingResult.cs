using System.Text.Json.Serialization;

namespace FaceRacer.Shared.Dto.RaceArt;

public class UserBestRankingResult
{
    [JsonPropertyName("uuid")]
    public string Uuid { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("image")]
    public string Image { get; set; }

    [JsonPropertyName("image_webp")]
    public string ImageWebp { get; set; }

    [JsonPropertyName("cover_url")]
    public string CoverUrl { get; set; }

    [JsonPropertyName("cover_url_webp")]
    public string CoverUrlWebp { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; }

    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; }

    [JsonPropertyName("age")]
    public string Age { get; set; }

    [JsonPropertyName("profile_url")]
    public string ProfileUrl { get; set; }

    [JsonPropertyName("friend_count")]
    public int FriendCount { get; set; }

    [JsonPropertyName("follower_count")]
    public int FollowerCount { get; set; }

    [JsonPropertyName("is_top_driver")]
    public bool IsTopDriver { get; set; }

    [JsonPropertyName("top_driver_reason")]
    public string? TopDriverReason { get; set; }

    [JsonPropertyName("top_driver_reason_text")]
    public string? TopDriverReasonText { get; set; }

    [JsonPropertyName("top_driver_reason_short_text")]
    public string? TopDriverReasonShortText { get; set; }

    [JsonPropertyName("top_driver_context_text")]
    public string? TopDriverContextText { get; set; }

    [JsonPropertyName("top_driver_modal_title")]
    public string? TopDriverModalTitle { get; set; }

    [JsonPropertyName("top_driver_modal_context_text")]
    public string? TopDriverModalContextText { get; set; }

    [JsonPropertyName("achievements")]
    public int Achievements { get; set; }

    [JsonPropertyName("mutual_friends")]
    public int MutualFriends { get; set; }

    [JsonPropertyName("heats_together")]
    public int HeatsTogether { get; set; }

    [JsonPropertyName("rank")]
    public string Rank { get; set; }

    [JsonPropertyName("combined_rank_slug")]
    public string CombinedRankSlug { get; set; }

    [JsonPropertyName("experience_rank")]
    public string ExperienceRank { get; set; }

    [JsonPropertyName("best_time_rank")]
    public string BestTimeRank { get; set; }

    [JsonPropertyName("favorite_track")]
    public string FavoriteTrack { get; set; }

    [JsonPropertyName("total_driven_km")]
    public double TotalDrivenKm { get; set; }

    [JsonPropertyName("action_state")]
    public ActionState ActionState { get; set; }

    [JsonPropertyName("best_result")]
    public BestResult BestResult { get; set; }

    [JsonPropertyName("ranking_percentiles")]
    public RankingPercentiles RankingPercentiles { get; set; }
}

public class ActionState
{
    [JsonPropertyName("is_friend")]
    public bool IsFriend { get; set; }

    [JsonPropertyName("request_sent")]
    public bool RequestSent { get; set; }

    [JsonPropertyName("request_received")]
    public bool RequestReceived { get; set; }

    [JsonPropertyName("is_self")]
    public bool IsSelf { get; set; }

    [JsonPropertyName("can_add_friend")]
    public bool CanAddFriend { get; set; }

    [JsonPropertyName("action_type")]
    public string ActionType { get; set; }
}

public class BestResult
{
    [JsonPropertyName("track_name")]
    public string TrackName { get; set; }

    [JsonPropertyName("track_location")]
    public string TrackLocation { get; set; }

    [JsonPropertyName("kart_type")]
    public string KartType { get; set; }

    [JsonPropertyName("best_lap_time")]
    public string BestLapTime { get; set; }

    [JsonPropertyName("best_lap_time_ms")]
    public int BestLapTimeMs { get; set; }

    [JsonPropertyName("achieved_at")]
    public string AchievedAt { get; set; }

    [JsonPropertyName("position")]
    public int Position { get; set; }

    [JsonPropertyName("track_slug")]
    public string TrackSlug { get; set; }

    [JsonPropertyName("heat_uuid")]
    public string HeatUuid { get; set; }
}

public class ExperienceRank
{
    [JsonPropertyName("top_percentage")]
    public int TopPercentage { get; set; }

    [JsonPropertyName("experience_rank_name")]
    public string ExperienceRankName { get; set; }

    [JsonPropertyName("age_group_name")]
    public string AgeGroupName { get; set; }

    [JsonPropertyName("age_category_name")]
    public string AgeCategoryName { get; set; }
}

public class BestTimeRank
{
    [JsonPropertyName("top_percentage")]
    public int TopPercentage { get; set; }

    [JsonPropertyName("best_time_rank_name")]
    public string BestTimeRankName { get; set; }

    [JsonPropertyName("age_group_name")]
    public string AgeGroupName { get; set; }

    [JsonPropertyName("age_category_name")]
    public string AgeCategoryName { get; set; }
}

public class RankingPercentiles
{
    [JsonPropertyName("experience_rank")]
    public ExperienceRank ExperienceRank { get; set; }

    [JsonPropertyName("best_time_rank")]
    public BestTimeRank BestTimeRank { get; set; }
}