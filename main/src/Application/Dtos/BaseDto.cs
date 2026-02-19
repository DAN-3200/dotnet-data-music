namespace DataMusic.Application.Dtos;

public record ItunesResponse<T>(
    int ResultCount,
    List<T> Results
);