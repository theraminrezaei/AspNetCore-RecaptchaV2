namespace GoogleReCaptcha.Services;

public interface IRecaptchaService
{
    Task<bool> VerifyAsync(string token);
}