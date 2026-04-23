using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Games.Images;
using Gamestore.Application.Features.Games.Validation;

namespace Gamestore.Tests.Application.Validation;

public class GameValidatorsTests
{
    private static readonly IDataUriImageDecoder Decoder = new DataUriImageDecoder();

    [Fact]
    public void CreateGameGameNullFails()
    {
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest { Game = null!, Genres = [], Platforms = [] };

        var res = validator.Validate(request);
        Assert.Contains(res.Errors, e => e.PropertyName == "Game");
    }

    [Fact]
    public void CreateGameInvalidNameFails()
    {
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = "a", Key = string.Empty, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game.Name");
    }

    [Theory]
    [InlineData("ok")]
    [InlineData("some proper name")]
    public void CreateGameValidNamePasses(string name)
    {
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = name, Key = string.Empty, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.DoesNotContain(result.Errors, e => e.PropertyName == "Game.Name");
    }

    [Theory]
    [InlineData("UPPER")]
    [InlineData("ab")]
    [InlineData("bad_key")]
    [InlineData(" space ")]
    public void CreateGameInvalidKeyFails(string key)
    {
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = "Ok", Key = key, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game.Key");
    }

    [Theory]
    [InlineData("doom-3")]
    [InlineData("quake2")]
    [InlineData("nice-slug-123")]
    public void CreateGameValidKeyPasses(string key)
    {
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = "Ok", Key = key, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.DoesNotContain(result.Errors, e => e.PropertyName == "Game.Key");
    }

    [Fact]
    public void CreateGameDuplicatedGenresFails()
    {
        var id = Guid.NewGuid();
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = "Ok", Key = string.Empty, Description = string.Empty },
            Genres = [id, id],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Genres");
    }

    [Fact]
    public void CreateGameDuplicatedPlatformsFails()
    {
        var id = Guid.NewGuid();
        var validator = new CreateGameRequestValidator(Decoder);
        var request = new CreateGameRequest
        {
            Game = new CreateGameDto { Name = "Ok", Key = string.Empty, Description = string.Empty },
            Genres = [],
            Platforms = [id, id],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Platforms");
    }

    [Fact]
    public void UpdateGameGameNullFails()
    {
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest { Game = null!, Genres = [], Platforms = [] };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game");
    }

    [Fact]
    public void UpdateGameEmptyIdFails()
    {
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto { Id = Guid.Empty, Name = "Ok", Key = string.Empty, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game.Id");
    }

    [Fact]
    public void UpdateGameInvalidNameFails()
    {
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto { Id = Guid.NewGuid(), Name = "a", Key = string.Empty, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game.Name");
    }

    [Theory]
    [InlineData("bad_key")]
    [InlineData("UPPER")]
    [InlineData("ab")]
    public void UpdateGameInvalidKeyFails(string key)
    {
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto { Id = Guid.NewGuid(), Name = "Ok", Key = key, Description = string.Empty },
            Genres = [],
            Platforms = [],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Game.Key");
    }

    [Fact]
    public void UpdateGameDuplicatesFail()
    {
        var same = Guid.NewGuid();
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto { Id = Guid.NewGuid(), Name = "Ok", Key = string.Empty, Description = string.Empty },
            Genres = [same, same],
            Platforms = [same, same],
        };

        var result = validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName == "Genres");
        Assert.Contains(result.Errors, e => e.PropertyName == "Platforms");
    }

    [Fact]
    public void UpdateGameValidMinimalPasses()
    {
        var validator = new UpdateGameRequestValidator(Decoder);
        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto
            {
                Id = Guid.NewGuid(),
                Name = "Ok",
                Key = string.Empty,
                Description = null,
                Price = 10,
                Discount = 0,
                UnitInStock = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        var result = validator.Validate(request);
        Assert.Empty(result.Errors);
    }
}
