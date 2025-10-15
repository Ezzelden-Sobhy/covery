using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class OTPService : ServiceBase<UserOTP>, IOTPService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;
    private readonly IConfigurationService _configurationService;
    private readonly IBlockService _blockService;
    private readonly IEmailSender _emailSender;
    public OTPService(IMapper mapper, UnitOfWork uoW, IConfigurationService configurationService, IBlockService blockService, IEmailSender emailSender)
    {
        _mapper = mapper;
        _UoW = uoW;
        _configurationService = configurationService;
        _blockService = blockService;
        _emailSender = emailSender;
    }

    public async Task<bool> AddAsync(UserOTP userOTP)
    {
        try
        {
            await _UoW.UserOTPRepository.AddAsync(userOTP);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.CreationFailed));

        return false;

    }

    public async Task<bool> UpdateAsync(UserOTP userOTP)
    {
        try
        {
            _UoW.UserOTPRepository.Update(userOTP);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.UpdateFailed));

        return false;
    }
    public async Task<bool> GenerateAndSendOTPAsync(ApplicationUser user, OTPFor otpFor)
    {
        try
        {
            var existingOTP = await GetLatestOTPAsync(user.Id, otpFor);

            var otp = new Random().Next(100000, 999999).ToString();

            if (existingOTP != null)
            {
                existingOTP.Code = otp;
                existingOTP.OTPStatus = OTPStatus.Pending;
                existingOTP.UpdateDate = DateTime.UtcNow;
                existingOTP.TryCount = 0;

                var updateResult = await UpdateAsync(existingOTP);
                if (!updateResult)
                {
                    return false;
                }
            }
            else
            {
                // Create new OTP record
                var userOTP = new UserOTP
                {
                    ApplicationUserId = user.Id,
                    Code = otp,
                    OTPStatus = OTPStatus.Pending,
                    OTPFor = otpFor,
                    UpdateDate = DateTime.UtcNow,
                    ResendCount = 0,
                    TryCount = 0
                };

                var addResult = await AddAsync(userOTP);
                if (!addResult)
                {
                    return false;
                }
            }

            // Send OTP email
             await SendOTPEmail(user.Email, otp);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    public async Task<bool> VerifyOTPAsync(string userId, string code, OTPFor otpFor)
    {
        // Get the latest OTP record
        var otpRecord = await _UoW.UserOTPRepository.GetQuery()
            .Where(o => o.ApplicationUserId == userId &&
                       o.OTPFor == otpFor &&
                       o.OTPStatus == OTPStatus.Pending)
            .OrderByDescending(o => o.UpdateDate)
            .FirstOrDefaultAsync();

        if (otpRecord == null)
        {
            return false;
        }

        // Check if OTP has expired (10 minutes)
        if (otpRecord.UpdateDate.AddMinutes(10) < DateTime.UtcNow)
        {
            otpRecord.OTPStatus = OTPStatus.Expired;
            await UpdateAsync(otpRecord);
            return false;
        }

        // Check if maximum attempts reached (3 attempts)
        if (otpRecord.TryCount >= 3)
        {
            otpRecord.OTPStatus = OTPStatus.Expired;
            await UpdateAsync(otpRecord);
            return false;
        }

        // Increment try count
        otpRecord.TryCount++;

        // Verify the OTP code
        if (otpRecord.Code != code)
        {
            // Update try count and check if max attempts reached
            if (otpRecord.TryCount >= 3)
            {
                otpRecord.OTPStatus = OTPStatus.Expired;
            }
            await UpdateAsync(otpRecord);
            return false;
        }

        otpRecord.OTPStatus = OTPStatus.Approved;
        await UpdateAsync(otpRecord);
        return true;
    }
    public async Task<UserOTP?> GetLatestOTPAsync(string userId, OTPFor otpFor)
    {
        return await _UoW.UserOTPRepository.GetQuery()
            .Where(o => o.ApplicationUserId == userId && o.OTPFor == otpFor)
            .OrderByDescending(o => o.UpdateDate)
            .FirstOrDefaultAsync();
    }
    public async Task<(bool canResend, string errorMessage, int minutesLeft)> CanResendOTPAsync(string userId, OTPFor otpFor)
    {
        var latestOTP = await GetLatestOTPAsync(userId, otpFor);

        if (latestOTP == null)
        {
            return (true, "", 0);
        }

        // Check if resend limit reached (3 resends)
        if (latestOTP.ResendCount >= 3)
        {
            var lockoutTime = latestOTP.UpdateDate.AddMinutes(10);
            if (DateTime.UtcNow < lockoutTime)
            {
                var minutesLeft = (int)Math.Ceiling((lockoutTime - DateTime.UtcNow).TotalMinutes);
                return (false, $"Maximum resend attempts reached. Please try again after {minutesLeft} minutes.", minutesLeft);
            }
            // Reset resend count if lockout period has passed
            latestOTP.ResendCount = 0;
            await UpdateAsync(latestOTP);
        }

        return (true, "", 0);
    }
    public async Task<string?> GenerateOTPAsync(string userId, OTPFor otpFor)
    {
        try
        {
            var (canAttempt, errorMessage, _) = await CanAttemptOTPAsync(userId, otpFor);
            if (!canAttempt)
                return null;

            var existingOTP = await GetLatestOTPAsync(userId, otpFor);
            var otp = new Random().Next(100000, 999999).ToString();

            if (existingOTP != null)
            {
                existingOTP.Code = otp;
                existingOTP.OTPStatus = OTPStatus.Pending;
                existingOTP.UpdateDate = DateTime.UtcNow;
                existingOTP.ResendCount++; 

                var updateResult = await UpdateAsync(existingOTP);
                if (!updateResult)
                {
                    return null;
                }
            }
            else
            {
                // Create new OTP record
                var userOTP = new UserOTP
                {
                    ApplicationUserId = userId,
                    Code = otp,
                    OTPStatus = OTPStatus.Pending,
                    OTPFor = otpFor,
                    UpdateDate = DateTime.UtcNow,
                    ResendCount = 0,
                    TryCount = 0,
                    LockoutEndDate = null
                };

                var addResult = await AddAsync(userOTP);
                if (!addResult)
                {
                    return null;
                }
            }

            return otp;
        }
        catch (Exception)
        {
            return null;
        }
    }
    public async Task<(bool canAttempt, string errorMessage, int minutesLeft)> CanAttemptOTPAsync(string userId, OTPFor otpFor)
    {
        var config = await _configurationService.GetVerificationConfigurationAsync();
        if (config == null)
            return (false, "Configuration not found", 0);

        var latestOTP = await GetLatestOTPAsync(userId, otpFor);

        if (latestOTP == null)
            return (true, "", 0); 

        // Check if user is currently locked out
        if (latestOTP.LockoutEndDate.HasValue && DateTime.UtcNow < latestOTP.LockoutEndDate.Value)
        {
            var minutesLeft = (int)Math.Ceiling((latestOTP.LockoutEndDate.Value - DateTime.UtcNow).TotalMinutes);
            var errorMessage = $"Maximum attempts reached. Please try again after {minutesLeft} minutes.";
            return (false, errorMessage, minutesLeft);
        }

        // If lockout period has passed, reset attempts and lockout date
        if (latestOTP.LockoutEndDate.HasValue && DateTime.UtcNow >= latestOTP.LockoutEndDate.Value)
        {
            latestOTP.TryCount = 0;
            latestOTP.ResendCount = 0;
            latestOTP.LockoutEndDate = null;
            await UpdateAsync(latestOTP);
            return (true, "", 0); 
        }

        //  Check combined attempts (verification + resend) against limit
        var totalAttempts = latestOTP.TryCount + latestOTP.ResendCount;
        if (totalAttempts >= config.MaxVerificationAttempts)
        {
            // Set lockout
            latestOTP.LockoutEndDate = DateTime.UtcNow.AddHours(config.VerificationAttemptPeriodHours);
            await UpdateAsync(latestOTP);

            var minutesLeft = (int)Math.Ceiling((latestOTP.LockoutEndDate.Value - DateTime.UtcNow).TotalMinutes);
            var errorMessage = $"Maximum attempts reached. Please try again after {minutesLeft} minutes.";
            return (false, errorMessage, minutesLeft);
        }

        return (true, "", 0);
    }
    public async Task<bool> VerifyRegisterOTPAsync(string userId, string code, OTPFor otpFor)
    {
        var config = await _configurationService.GetVerificationConfigurationAsync();
        if (config == null)
            return false;

        var (canAttempt, _, _) = await CanAttemptOTPAsync(userId, otpFor);
        if (!canAttempt)
            return false;

        var otpRecord = await _UoW.UserOTPRepository.GetQuery()
            .Where(o => o.ApplicationUserId == userId && o.OTPFor == otpFor && o.OTPStatus == OTPStatus.Pending)
            .OrderByDescending(o => o.UpdateDate)
            .FirstOrDefaultAsync();

        if (otpRecord == null)
            return false;

        // Check if OTP expired (10 minutes from generation)
        if (otpRecord.UpdateDate.AddMinutes(config.OTPExpiryMinutes) < DateTime.UtcNow)
        {
            otpRecord.OTPStatus = OTPStatus.Expired;
            await UpdateAsync(otpRecord);
            return false;
        }

        // Increment verification attempts
        otpRecord.TryCount++;

        // Verify the code
        if (otpRecord.Code != code)
        {
            // FAILED VERIFICATION: Check if this attempt triggers lockout
            var totalAttempts = otpRecord.TryCount + otpRecord.ResendCount;
            if (totalAttempts >= config.MaxVerificationAttempts)
            {
                otpRecord.LockoutEndDate = DateTime.UtcNow.AddHours(config.VerificationAttemptPeriodHours);
            }
            await UpdateAsync(otpRecord);
            return false;
        }

        // SUCCESS: Reset all counters and approve
        otpRecord.OTPStatus = OTPStatus.Approved;
        otpRecord.TryCount = 0;
        otpRecord.ResendCount = 0;
        otpRecord.LockoutEndDate = null;
        await UpdateAsync(otpRecord);
        return true;
    }
    private async Task SendOTPEmail(string email, string otp)
    {
        var config = await _configurationService.GetFirstConfigurationAsync();
        if (config?.DefaultEmail != null && config.EmailSender != null)
        {
            var block = await _blockService.GetBlock(BlockType.SendOTP);
           
            var emailMessage = block.EnContent.Replace("%otp_code%", otp);

            await _emailSender.SendEmailAsync(
                host: config.Host,
                port: config.Port,
                ssl: config.UseSSL,
                emailSender: config.EmailSender,
                password: config.PasswordEmailSender,
                email: email,
                subject: block.EnName ?? "Your Login OTP",
                message: emailMessage ?? $"Your OTP for login is: {otp}. It is valid for 10 minutes.",
                fromName: block.EnName ?? "Your Login OTP",
                fromEmail: config.EmailSender
            );

        }
    }
}