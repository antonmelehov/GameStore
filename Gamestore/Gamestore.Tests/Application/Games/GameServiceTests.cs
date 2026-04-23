using AutoMapper;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Application.Abstractions.Storage;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Games;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Games.Images;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Gamestore.Tests.Application.Games;

public class GameServiceTests
{
    private readonly Mock<IGameRepository> _repo = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _uow = new(MockBehavior.Strict);
    private readonly Mock<IMapper> _mapper = new(MockBehavior.Strict);
    private readonly Mock<IGenreRepository> _genreRepo = new(MockBehavior.Loose);
    private readonly Mock<IPlatformRepository> _platformRepo = new(MockBehavior.Loose);
    private readonly Mock<IPublisherRepository> _publisherRepo = new(MockBehavior.Loose);
    private readonly Mock<IGameServiceValidator> _validator = new(MockBehavior.Strict);
    private readonly Mock<ICurrentUser> _currentUser = new(MockBehavior.Loose);
    private readonly GameService _svc;
    private static readonly IDataUriImageDecoder _decoder = new DataUriImageDecoder();
    private static readonly IGameImageStorage _imageStorage = Mock.Of<IGameImageStorage>();
    private static readonly ILogger<GameService> _logger = NullLogger<GameService>.Instance;

    public GameServiceTests()
    {
        _uow.SetupGet(x => x.Games).Returns(_repo.Object);
        _uow.SetupGet(x => x.Genres).Returns(_genreRepo.Object);
        _uow.SetupGet(x => x.Platforms).Returns(_platformRepo.Object);
        _uow.SetupGet(x => x.Publishers).Returns(_publisherRepo.Object);
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _genreRepo
            .Setup(r => r.AllExistAsync(
                It.IsAny<IReadOnlyList<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _platformRepo
            .Setup(r => r.AllExistAsync(
                It.IsAny<IReadOnlyList<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _publisherRepo
            .Setup(r => r.ExistsByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator
            .Setup(v => v.ValidateCreateGameRequestParametersAsync(
                It.IsAny<CreateGameRequest>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _validator
            .Setup(v => v.ValidateUpdateGameRequestParametersAsync(
                It.IsAny<UpdateGameRequest>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _validator
            .Setup(v => v.ValidateGameKeyIsUniqueAsync(
                It.IsAny<string>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mapper.Setup(m => m.Map<GameResponse>(It.IsAny<Game>()))
            .Returns((Game g) => new GameResponse
            {
                Id = g.Id,
                Name = g.Name,
                Key = g.Key,
                Description = g.Description,
            });

        _svc = new GameService(
            _uow.Object,
            _mapper.Object,
            _validator.Object,
            _currentUser.Object,
            _decoder,
            _imageStorage,
            _logger);
    }

    [Fact]
    public async Task CreateSuccessWhenKeyUnique()
    {
        _repo.Setup(r => r.ExistsByKeyAsync("test-game", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.AddAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new CreateGameRequest
        {
            Game = new CreateGameDto
            {
                Name = "Test Game",
                Key = string.Empty,
                Description = string.Empty,
                Price = 10,
                UnitInStock = 1,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        var value = await _svc.CreateAsync(request);

        Assert.NotNull(value);
        Assert.Equal("test-game", value.Key);
        _repo.Verify(r => r.AddAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateConflictWhenKeyDuplicate()
    {
        _validator.Setup(v => v.ValidateGameKeyIsUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Game key already exists."));

        var request = new CreateGameRequest
        {
            Game = new CreateGameDto
            {
                Name = "Test Game",
                Key = string.Empty,
                Description = string.Empty,
                Price = 10,
                UnitInStock = 5,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _svc.CreateAsync(request));

        _repo.Verify(r => r.AddAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateNotFoundWhenEntityMissing()
    {
        _validator.Setup(v => v.ValidateUpdateGameRequestParametersAsync(It.IsAny<UpdateGameRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Game not found"));

        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto
            {
                Id = Guid.NewGuid(),
                Name = "Any",
                Key = string.Empty,
                Description = string.Empty,
                Price = 10,
                UnitInStock = 5,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _svc.UpdateAsync(request));
    }

    [Fact]
    public async Task UpdateChangesKeyToCandidateWhenValidAndDifferentNoConflict()
    {
        var id = Guid.NewGuid();
        var entity = new Game { Id = id, Name = "Old", Key = "old", GameGenres = [], GamePlatforms = [] };

        _repo.Setup(r => r.GetAggregateForUpdateAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);

        _repo.Setup(r => r.ExistsByKeyOtherAsync(id, "new-key", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _repo.Setup(r => r.UpdateAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto
            {
                Id = id,
                Name = "Old",
                Key = "new-key",
                Description = string.Empty,
                Price = 10,
                UnitInStock = 1,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        var value = await _svc.UpdateAsync(request);

        Assert.NotNull(value);
        Assert.Equal("new-key", value.Key);
        Assert.Equal("new-key", entity.Key);
    }

    [Fact]
    public async Task UpdateConflictWhenNewKeyOwnedByOther()
    {
        var id = Guid.NewGuid();
        _validator
            .Setup(v => v.ValidateUpdateGameRequestParametersAsync(
                It.Is<UpdateGameRequest>(r =>
                    r.Game.Id == id &&
                    r.Game.Key == "busy"),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Game key already exists."));

        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto
            {
                Id = id,
                Name = "Old",
                Key = "busy",
                Description = string.Empty,
                Price = 10,
                UnitInStock = 5,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _svc.UpdateAsync(request));

        _repo.Verify(r => r.GetAggregateForUpdateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateRegeneratesKeyWhenNameChangedAndCandidateEmpty()
    {
        var id = Guid.NewGuid();
        var entity = new Game { Id = id, Name = "Old", Key = "old", GameGenres = [], GamePlatforms = [] };

        _repo.Setup(r => r.GetAggregateForUpdateAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _repo.Setup(r => r.ExistsByKeyOtherAsync(id, It.Is<string>(k => k.StartsWith("new", StringComparison.Ordinal)), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new UpdateGameRequest
        {
            Game = new UpdateGameDto
            {
                Id = id,
                Name = "New",
                Key = string.Empty,
                Description = string.Empty,
                Price = 10,
                UnitInStock = 1,
                Discount = 0,
            },
            Genres = [],
            Platforms = [],
            Publisher = Guid.NewGuid(),
        };

        var value = await _svc.UpdateAsync(request);

        Assert.NotNull(value);
        Assert.StartsWith("new", value.Key, StringComparison.Ordinal);
        Assert.StartsWith("new", entity.Key, StringComparison.Ordinal);
    }
}
