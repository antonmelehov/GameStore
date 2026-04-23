using Gamestore.Application.Features.Genres.Dto;
using Gamestore.Application.Features.Genres.Validation;

namespace Gamestore.Tests.Application.Validation;

public class GenreValidatorsTests
{
    [Fact]
    public void CreateGenreInvalidNameFails()
    {
        var validator = new CreateGenreRequestValidator();
        var result = validator.Validate(new CreateGenreRequest { Name = "a", ParentGenreId = null });
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public void CreateGenreValidNamePasses()
    {
        var validator = new CreateGenreRequestValidator();
        var result = validator.Validate(new CreateGenreRequest { Name = "Action", ParentGenreId = null });
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateGenreEmptyIdFails()
    {
        var validator = new UpdateGenreRequestValidator();
        var result = validator.Validate(new UpdateGenreRequest { Id = Guid.Empty, Name = "Action", ParentGenreId = null });
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }

    [Fact]
    public void UpdateGenreInvalidNameFails()
    {
        var validator = new UpdateGenreRequestValidator();
        var result = validator.Validate(new UpdateGenreRequest { Id = Guid.NewGuid(), Name = "a", ParentGenreId = null });
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public void UpdateGenreValidPasses()
    {
        var validator = new UpdateGenreRequestValidator();
        var result = validator.Validate(new UpdateGenreRequest { Id = Guid.NewGuid(), Name = "Action", ParentGenreId = null });
        Assert.Empty(result.Errors);
    }
}