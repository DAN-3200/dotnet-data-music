namespace DataMusic.Application.Dtos;

public record EditArtist(
    string? Name,
    string? Genrer,
    string? ViewUrl
);

public record QueryArtist(
    string? Name,
    string? Genrer
);

public record MapArtistJson(
    int ArtistId,
    string ArtistName,
    string ArtistLinkUrl,
    string PrimaryGenreName
);