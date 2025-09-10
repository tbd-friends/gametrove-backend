namespace integration.models;

public record Game(
    int Id,
    string Name,
    int PlatformId,
    int? PublisherId,
    DateTime UpdatedDate,
    Guid Identifier
);