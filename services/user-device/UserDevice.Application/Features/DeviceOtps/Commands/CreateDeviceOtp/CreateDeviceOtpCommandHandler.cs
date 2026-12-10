using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.Abstractions.Security;
using UserDevice.Application.DTOs;
using UserDevice.Domain.Entities;

namespace UserDevice.Application.Features.DeviceOtps.Commands.CreateDeviceOpt
{
    public class CreateDeviceOtpCommandHandler
    : IRequestHandler<CreateDeviceOtpCommand, Result>
    {
        private readonly IUserDeviceRepository _deviceRepository;
        private readonly IDeviceOtpRepository _otpRepository;
        private readonly IOtpGenerator _otpGenerator;
        private readonly IOtpHasher _otpHasher;
        private readonly IDeviceOtpNotifier _notifier;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public CreateDeviceOtpCommandHandler(
            IUserDeviceRepository deviceRepository,
            IDeviceOtpRepository otpRepository,
            IOtpGenerator otpGenerator,
            IOtpHasher otpHasher,
            IDeviceOtpNotifier notifier,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _deviceRepository = deviceRepository;
            _otpRepository = otpRepository;
            _otpGenerator = otpGenerator;
            _otpHasher = otpHasher;
            _notifier = notifier;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            CreateDeviceOtpCommand request,
            CancellationToken cancellationToken)
        {
            var device = await _deviceRepository.GetByIdAsync(
                request.UserDeviceId,
                cancellationToken);

            if (device is null)
                return Result.Failure("Device not found.");

            if (device.Status != Domain.Enums.DeviceStatus.PendingVerification)
                return Result.Failure("Device does not require verification.");

            var now = _timeProvider.GetUtcNow().UtcDateTime;

            var code = _otpGenerator.Generate();
            var otpHash = _otpHasher.Hash(code);

            var otp = DeviceOtp.Create(
                device.Id,
                otpHash,
                now,
                expireMinutes: 5);

            await _otpRepository.AddAsync(otp, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Minh họa: nên phát sự kiện gửi email qua Outbox
            // thay vì gọi email trực tiếp trong transaction.
            await _notifier.SendAsync(
                device.UserId,
                code,
                cancellationToken);

            return Result.Success();
        }
    }
}