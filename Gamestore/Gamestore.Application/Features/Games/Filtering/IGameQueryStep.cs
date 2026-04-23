namespace Gamestore.Application.Features.Games.Filtering;

public interface IGameQueryStep<T>
{
    IQueryable<T> Apply(IQueryable<T> query);
}