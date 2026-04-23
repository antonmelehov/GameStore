using FluentValidation;
using Gamestore.Application.Features.Roles.Dto;

namespace Gamestore.Application.Features.Roles.Validation;

public sealed class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        RuleFor(x => x.Role).NotNull();

        RuleFor(x => x.Role!.Id).NotEmpty();

        RuleFor(x => x.Role!.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(x => x.AccessRights)
            .NotNull();
    }
}