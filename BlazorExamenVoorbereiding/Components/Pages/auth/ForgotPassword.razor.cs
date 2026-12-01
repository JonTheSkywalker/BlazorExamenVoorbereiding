using BlazorExamenVoorbereiding.Models.Accounts;
using BlazorExamenVoorbereiding.Services;
using BlazorExamenVoorbereiding.Services.Authentications;
using BlazorExamenVoorbereiding.Utilities;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Org.BouncyCastle.Bcpg;
using System.ComponentModel.DataAnnotations;

namespace BlazorExamenVoorbereiding.Components.Pages.auth
{
    public partial class ForgotPassword
    {

        private ForgotPasswordModel model = new();

        private User User = new();
        private EmailAddressAttribute emailValidator = new();

        [Inject] HashingHelper _hashingUtil { get; set; } = default!;
        [Inject] IUserService UserService { get; set; } = default!;
        [Inject] IPasswordHistoryService PasswordHistoryService { get; set; } = default!;
        [Inject] ItwofactorService twofactorService { get; set; } = default!;

        public bool CanChangePassword { get; private set; }

        private bool _SendCode = false;

        private bool _isLoading = false;
        private bool _isVerifying = false;

        private string emailError = string.Empty;
        private string codeError = string.Empty;

        private bool _fadeOut = false;

        private bool _isPasswordValid = false;
        private bool _isChangingPassword = false;
        private bool _isPasswordVisible = false;
        private bool _isConfirmPasswordVisible = false;

        private bool PasswordsMatch() =>
            !string.IsNullOrEmpty(model.password) && model.password == model.confirmPassword;

        private void HandlePasswordValidationChanged(bool isValid)
        {
            _isPasswordValid = isValid;
            StateHasChanged();
        }

        private bool IsValidEmailFormat() =>
            !string.IsNullOrWhiteSpace(model.Email) && emailValidator.IsValid(model.Email);

        private bool IsValidCodeFormat() =>
            model.ResetCode?.Length == 6 && model.ResetCode.All(char.IsDigit);

        private bool IsCodeValid() => IsValidCodeFormat();


        private async Task SendMail()
        {
            if (!await ValidateEmail())
            {
                Snackbar.Add("Controleer uw e-mailadres en probeer opnieuw.", Severity.Error);
                return;
            }

            _isLoading = true;

            try
            {
                var userResponse = await UserService.GetUserByEmail(model.Email);

                if (userResponse == null || !userResponse.IsActive)
                {
                    Snackbar.Add("E-mailadres niet gevonden!", Severity.Error);
                    return;
                }

                
                User = userResponse;

                var twoFactorToken = await twofactorService.SendTwoFactorCode(User.Id, User.Email);

                if (!twoFactorToken)
                {
                    Snackbar.Add("Er is een fout opgetreden bij het aanmaken van de token.", Severity.Error);
                    return;
                }

                Snackbar.Add("Code verstuurd naar uw e-mail!", Severity.Success);
                _SendCode = true;
            }
            catch (Exception ex)
            {
                Snackbar.Add(ex.ToString(), Severity.Error);
                // Bij een exception ook de UI resetten
                Snackbar.Add("Er is een fout opgetreden. Probeer het opnieuw.", Severity.Error);
            }
            finally
            {
                _isLoading = false;

            }
        }

        private async Task EnterExistingCode()
        {
            if (!await ValidateEmail())
            {
                Snackbar.Add("Vul eerst uw e-mailadres in.", Severity.Error);
                return;
            }

            _isLoading = true;

            try
            {
                var userResponse = await UserService.GetUserByEmail(model.Email);

                if (userResponse == null || !userResponse.IsActive)
                {
                    Snackbar.Add("E-mailadres niet gevonden!", Severity.Error);
                    return;
                }

                User = userResponse;
                _SendCode = true;
            }
            catch (Exception)
            {
                Snackbar.Add("Er is een fout opgetreden. Probeer het opnieuw.", Severity.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task VerifyCode()
        {
            if (!IsValidCodeFormat())
            {
                Snackbar.Add("Controleer uw code en probeer opnieuw.", Severity.Error);
                return;
            }

            _isVerifying = true;
            StateHasChanged();

            try
            {
                var tokenResult = await twofactorService.VerifyTwoFactorCode(User.Id, model.ResetCode);

                if (!tokenResult)
                {
                    Snackbar.Add("Ongeldige herstelcode.", Severity.Error);
                    return;
                }

                CanChangePassword = true;
                return;
            }
            finally
            {
                _isVerifying = false;
            }
        }


        private async Task<bool> ValidateEmail()
        {

            emailError = string.Empty;

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                emailError = "E-mailadres is verplicht.";
                return false;
            }


            if (!emailValidator.IsValid(model.Email))
            {
                emailError = "Voer een geldig e-mailadres in.";
                return false;
            }
            return true;
        }

        private void ValidateCode()
        {
            codeError = string.Empty;

            if (string.IsNullOrWhiteSpace(model.ResetCode))
            {
                codeError = "Code is verplicht.";
                return;
            }

            if (!IsValidCodeFormat())
            {
                codeError = "Code moet precies 6 cijfers bevatten.";
                return;
            }

        }

        private async Task ChangePassword()
        {
            if (model.password.Length < 15)
            {
                Snackbar.Add("Wachtwoord moet minimaal 15 tekens bevatten.", Severity.Error);
                return;
            }

            if (model.password != model.confirmPassword)
            {
                Snackbar.Add("Wachtwoorden komen niet overeen.", Severity.Error);
                return;
            }

            if (!model.password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                Snackbar.Add("Wachtwoord moet een speciale karakter bevatten.", Severity.Error);
                return;
            }

            if (!CanChangePassword)
            {
                Snackbar.Add("Verifieer eerst uw herstelcode.", Severity.Error);
                return;
            }

            _isChangingPassword = true;
            try
            {

                var passwordHistory = await PasswordHistoryService.GetPasswordHistoryByUserId(User.Id);
                if (passwordHistory != null)
                {
                    if (passwordHistory.Password == _hashingUtil.Encrypt(model.password))
                    {
                        Snackbar.Add("U kunt dit wachtwoord niet gebruiken omdat het een eerder gebruikt wachtwoord is.", Severity.Error);
                        return;
                    }
                }
                var user = await UserService.ChangePassword(User.Id, model.password);

                PasswordHistory _newPasswordHistory = new PasswordHistory
                {
                    UserId = user.Id,
                    Password = user.Password,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await PasswordHistoryService.CreatePasswordHistory(_newPasswordHistory);
                Snackbar.Add("Wachtwoord succesvol gewijzigd!", Severity.Success);
                NavigationManager.NavigateTo("/login");
            }
            catch (Exception)
            {
                Snackbar.Add("Er is iets misgegaan. Probeer het later opnieuw.", Severity.Error);
            }
            finally
            {
                _isChangingPassword = false;
            }
        }





        private void OnReturnToLoginClick()
        {
            NavigationManager.NavigateTo("/login");
        }

        private class ForgotPasswordModel
        {
            [Required(ErrorMessage = "E-mailadres is verplicht")]
            [EmailAddress(ErrorMessage = "Voer een geldig e-mailadres in")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Code is verplicht")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "Code moet 6 cijfers bevatten")]
            public string ResetCode { get; set; } = string.Empty;

            public string password { get; set; } = string.Empty;

            public string confirmPassword { get; set; } = string.Empty;
        }
    }
}