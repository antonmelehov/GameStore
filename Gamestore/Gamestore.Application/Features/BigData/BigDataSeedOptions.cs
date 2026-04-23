namespace Gamestore.Application.Features.BigData;

public sealed record BigDataSeedOptions(
    int Count,
    int BatchSize,
    int DegreeOfParallelism);