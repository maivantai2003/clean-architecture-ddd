using FluentValidation;

namespace UserDevice.Application.Features.UserDevices.Queries.GetDeviceById;

public sealed class GetDeviceByIdQueryValidator : AbstractValidator<GetDeviceByIdQuery>
{
    public GetDeviceByIdQueryValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty();

        RuleFor(query => query.DeviceId)
            .NotEmpty();
    }
}
