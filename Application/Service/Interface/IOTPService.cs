using Application.Service.Interface.Base;
using Domain.Models;

namespace Application.Service.Interface;

public interface IOTPService : IService
{
    Task<bool> AddAsync(UserOTP userOTP);
    Task<bool> UpdateAsync(UserOTP userOTP);
    Task<bool> GenerateAndSendOTPAsync(ApplicationUser user, OTPFor otpFor);
    Task<bool> VerifyOTPAsync(string userId, string code, OTPFor otpFor);
    Task<UserOTP?> GetLatestOTPAsync(string userId, OTPFor otpFor);
    Task<(bool canResend, string errorMessage, int minutesLeft)> CanResendOTPAsync(string userId, OTPFor otpFor);
    Task<string?> GenerateOTPAsync(string userId, OTPFor otpFor);
    Task<bool> VerifyRegisterOTPAsync(string userId, string code, OTPFor otpFor);
    Task<(bool canAttempt, string errorMessage, int minutesLeft)> CanAttemptOTPAsync(string userId, OTPFor otpFor);
}
