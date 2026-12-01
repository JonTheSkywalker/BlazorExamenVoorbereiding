using BlazorExamenVoorbereiding.Models.Accounts;
using BlazorExamenVoorbereiding.Services.Authentication;
using BlazorExamenVoorbereiding.Services.Authentications;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace BlazorExamenVoorbereiding.Components.Pages.auth
{
    public partial class Login
    {
        private readonly LoginCommand _loginCommand = new();

        [Inject] private ItwofactorService twofactorService { get; set; } = default!;
        [Inject] private ILoginService LoginService { get; set; } = default!;

        [Inject] private ISnackbar Snackbar { get; set; } = default!;
        private string? _pendingToken;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;
        private bool _success = false;
        private string mode = "login";
        private bool _showLoginPassword = false;
        private bool _showRegisterPassword = false;

        [Inject]
        NavigationManager NavigationManager { get; set; } = default!;

        private void ToggleLoginPassword() => _showLoginPassword = !_showLoginPassword;

        private void ToggleRegisterPassword() => _showRegisterPassword = !_showRegisterPassword;

        private async Task HandleLogin()
        {
            _isLoading = true;
            _errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(_loginCommand.Email) || string.IsNullOrWhiteSpace(_loginCommand.Password))
            {
                Snackbar.Add("Vul je e-mailadres en wachtwoord in.", Severity.Error);
               
                return;
            }

          
            try
            {
                var result = await LoginService.Login(_loginCommand.Email, _loginCommand.Password);

                if (result.IsSuccesfull && !string.IsNullOrWhiteSpace(result.Model))
                {
                    _loginCommand.Id = result.UserId;

                    var hasTwoFactor = await twofactorService.CheckmodeTwoFactor(result.UserId, result.Email);
                    if (hasTwoFactor)
                    {
                        // keep the token until the 2FA code is verified
                        _pendingToken = result.Model;
                        mode = "f2a";
                        return;
                    }

                    // no 2FA: sign in directly
                    await SignIn(result.Model);
                    return;
                }

                _errorMessage = result.StatusCode == 401
                    ? "Ongeldig e-mail of wachtwoord."
                    : "Er is iets misgegaan. Probeer het later opnieuw.";
                Snackbar.Add(_errorMessage, Severity.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task Handle2FACode()
        {
            _errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(_loginCommand.TwoFactorCode))
            {
                _errorMessage = "Vul de 2FA-code in.";
                Snackbar.Add(_errorMessage, Severity.Error);
                return;
            }
            _isLoading = true;
            try
            {
                var isValid = await twofactorService.VerifyTwoFactorCode(_loginCommand.Id, _loginCommand.TwoFactorCode);
                if (isValid && !string.IsNullOrWhiteSpace(_pendingToken))
                {
                    await SignIn(_pendingToken);
                    _pendingToken = null;
                }
                else
                {
                    _errorMessage = "Ongeldige 2FA-code.";
                    Snackbar.Add(_errorMessage, Severity.Error);
                }
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task SignIn(string token)
        {
            var authProvider = (PersistingAuthenticationStateProvider)AuthStateProvider;
            var authResult = await authProvider.SignIn(token);

            if (authResult.IsAuthenticated)
            {
                Navigation.NavigateTo("/");
            }
            else
            {
                _errorMessage = "Er is iets misgegaan. Probeer het later opnieuw.";
                Snackbar.Add(_errorMessage, Severity.Error);
            }
        }

        private async Task HandleLoginKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                _isLoading = true;
                await HandleLogin();
            }
        }

        private void GoToRegister()
        {
            Navigation.NavigateTo("/register");
        }

        private void GoToForgotPassword()
        {
            Navigation.NavigateTo("/forgotPassword");
        }

        private void EnterLoginMode()
        {
            mode = "login";
            _errorMessage = string.Empty;
            Snackbar.Clear();
        }
    }

    public class LoginCommand
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string TwoFactorCode { get; set; } = string.Empty;
    }
}