using FluentValidation;

namespace UserDevice.Application.Features.UserDevices.Queries.GetUserDevices;

public sealed class GetUserDevicesQueryValidator : AbstractValidator<GetUserDevicesQuery>
{
    public GetUserDevicesQueryValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty();
    }
}
