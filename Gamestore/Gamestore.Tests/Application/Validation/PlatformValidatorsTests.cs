using Gamestore.Application.Features.Platforms.Dto;
using Gamestore.Application.Features.Platforms.Validation;

namespace Gamestore.Tests.Application.Validation;

public class PlatformValidatorsTests
{
    [Fact]
    public void CreatePlatformInvalidTypeFails()
    {
        var validator = new CreatePlatformRequestValidator();
        var result = validator.Validate(new CreatePlatformRequest { Type = "a" });
        Assert.Contains(result.Errors, e => e.PropertyName == "Type");
    }

    [Fact]
    public void CreatePlatformValidTypePasses()
    {
        var validator = new CreatePlatformRequestValidator();
        var result = validator.Validate(new CreatePlatformRequest { Type = "PC" });
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdatePlatformEmptyIdFails()
    {
        var validator = new UpdatePlatformRequestValidator();
        var result = validator.Validate(new UpdatePlatformRequest { Id = Guid.Empty, Type = "PC" });
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }

    [Fact]
    public void UpdatePlatformInvalidTypeFails()
    {
        var validator = new UpdatePlatformRequestValidator();
        var result = validator.Validate(new UpdatePlatformRequest { Id = Guid.NewGuid(), Type = "a" });
        Assert.Contains(result.Errors, e => e.PropertyName == "Type");
    }

    [Fact]
    public void UpdatePlatformValidPasses()
    {
        var validator = new UpdatePlatformRequestValidator();
        var result = validator.Validate(new UpdatePlatformRequest { Id = Guid.NewGuid(), Type = "PlayStation" });
        Assert.Empty(result.Errors);
    }
}