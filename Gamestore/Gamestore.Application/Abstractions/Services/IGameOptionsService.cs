namespace Gamestore.Application.Abstractions.Services;

public interface IGameOptionsService
{
    IReadOnlyList<string> GetPaginationOptions();

    IReadOnlyList<string> GetSortingOptions();

    IReadOnlyList<string> GetPublishDateOptions();
}