using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.Abstractions.Security;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.DeviceOtps.Commands.VerifyDeviceOtp
{
    public class VerifyDeviceOtpCommandHandler
    : IRequestHandler<VerifyDeviceOtpCommand, Result>
    {
        private readonly IUserDeviceRepository _deviceRepository;
        private readonly IDeviceOtpRepository _otpRepository;
        private readonly IOtpHasher _otpHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public VerifyDeviceOtpCommandHandler(
            IUserDeviceRepository deviceRepository,
            IDeviceOtpRepository otpRepository,
            IOtpHasher otpHasher,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _deviceRepository = deviceRepository;
            _otpRepository = otpRepository;
            _otpHasher = otpHasher;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            VerifyDeviceOtpCommand request,
            CancellationToken cancellationToken)
        {
            var device = await _deviceRepository.GetByIdAsync(
                request.UserDeviceId,
                cancellationToken);

            if (device is null)
                return Result.Failure("Device not found.");

            if (device.Status != Domain.Enums.DeviceStatus.PendingVerification)
                return Result.Failure("Device does not require verification.");

            var otp = await _otpRepository.GetLatestByDeviceIdAsync(
                device.Id,
                cancellationToken);

            if (otp is null)
                return Result.Failure("OTP not found.");

            var now = _timeProvider.GetUtcNow().UtcDateTime;

            try
            {
                otp.EnsureCanVerify(now);
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure(ex.Message);
            }

            if (!_otpHasher.Verify(request.Code, otp.OtpHash))
            {
                otp.RegisterFailedAttempt(now);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure("OTP is invalid.");
            }

            otp.MarkUsed(now);
            device.MarkTrusted(now);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
