using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LoginAutomationWithBMAD.Framework;
using LoginAutomationWithBMAD.Pages;
using Microsoft.Playwright;
using NUnit.Framework;

namespace LoginAutomationWithBMAD.Tests;

[TestFixture]
public class LoginTests : PlaywrightTestBase
{
    private const string ValidUsername = "student";
    private const string ValidPassword = "Password123";

    private LoginPage _loginPage = null!;
    private SecurePage _securePage = null!;
    private string ProtectedUrl => new Uri(new Uri(LoginUrl), "/logged-in-successfully/").ToString();
    private string LoginHost => new Uri(LoginUrl).Host;

    [SetUp]
    public void TestSetUp()
    {
        _loginPage = new LoginPage(Page);
        _securePage = new SecurePage(Page);
    }

    [Test]
    public async Task LGN_POS_001_LoginWithValidCredentials()
    {
        await _loginPage.LoginAsync(ValidUsername, ValidPassword);

        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
        Assert.That(await _securePage.GetHeaderTextAsync(), Is.EqualTo("Logged In Successfully"));
        Assert.That(await _securePage.IsLogoutVisibleAsync(), Is.True);
    }

    [Test]
    public async Task LGN_POS_002_LoginUsingEnterKeyAfterValidCredentials()
    {
        await _loginPage.LoginWithEnterKeyAsync(ValidUsername, ValidPassword);

        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
        Assert.That(await _securePage.IsLogoutVisibleAsync(), Is.True);
    }

    [Test]
    public async Task LGN_POS_003_LoginSucceedsAfterPriorFailedAttempt()
    {
        await _loginPage.LoginAsync(ValidUsername, "WrongPass");
        Assert.That(await _loginPage.HasGenericAuthErrorAsync(), Is.True);

        await _loginPage.LoginAsync(ValidUsername, ValidPassword);
        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
    }

    [Test]
    public async Task LGN_POS_004_LoginWorksAfterBrowserRefresh()
    {
        await Page.ReloadAsync();
        await _loginPage.LoginAsync(ValidUsername, ValidPassword);

        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
    }

    [Test]
    public async Task LGN_POS_005_LogoutAfterSuccessfulLogin()
    {
        await _loginPage.LoginAsync(ValidUsername, ValidPassword);
        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);

        await _securePage.LogoutAsync();
        await Page.GoBackAsync();

        Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);
        Assert.That(await _loginPage.IsOnLoginPageAsync(), Is.True);
    }

    // [Test]
    // public async Task LGN_NEG_001_ValidUsernameInvalidPassword()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "Password12");
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_NEG_002_InvalidUsernameValidPassword()
    // {
    //     await _loginPage.LoginAsync("students", ValidPassword);
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_NEG_003_BothUsernameAndPasswordInvalid()
    // {
    //     await _loginPage.LoginAsync("invalidUser", "invalidPass");
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_NEG_004_UsernameDifferentCaseBehaviorIsSafe()
    // {
    //     await _loginPage.LoginAsync("Student", ValidPassword);
    //     await AssertSuccessOrGracefulFailureAsync();
    // }

    // [Test]
    // public async Task LGN_NEG_005_PasswordDifferentCaseFails()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "password123");
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_NEG_006_BothFieldsEmpty()
    // {
    //     await _loginPage.LoginAsync(string.Empty, string.Empty);
    //     await AssertBlockedWithValidationOrErrorAsync(expectUsernameValidation: true, expectPasswordValidation: true);
    // }

    // [Test]
    // public async Task LGN_NEG_007_EmptyUsernameOnly()
    // {
    //     await _loginPage.LoginAsync(string.Empty, ValidPassword);
    //     await AssertBlockedWithValidationOrErrorAsync(expectUsernameValidation: true, expectPasswordValidation: false);
    // }

    // [Test]
    // public async Task LGN_NEG_008_EmptyPasswordOnly()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, string.Empty);
    //     await AssertBlockedWithValidationOrErrorAsync(expectUsernameValidation: false, expectPasswordValidation: true);
    // }

    // [Test]
    // public async Task LGN_FLD_001_UsernameFieldAcceptsValidCharacterSet()
    // {
    //     await _loginPage.LoginAsync("student123", ValidPassword);
    //     await AssertSuccessOrGracefulFailureAsync();
    // }

    // [Test]
    // public async Task LGN_FLD_002_PasswordFieldMasksInputCharacters()
    // {
    //     await _loginPage.FillPasswordAsync(ValidPassword);
    //     Assert.That(await _loginPage.GetPasswordFieldTypeAsync(), Is.EqualTo("password"));
    // }

    // [Test]
    // public async Task LGN_FLD_003_LeadingTrailingSpacesInUsernameHandledSafely()
    // {
    //     await _loginPage.LoginAsync("  student  ", ValidPassword);
    //     await AssertSuccessOrGracefulFailureAsync();
    // }

    // [Test]
    // public async Task LGN_FLD_004_LeadingTrailingSpacesInPasswordHandledPredictably()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "  Password123  ");
    //     await AssertSuccessOrGracefulFailureAsync();
    // }

    // [Test]
    // public async Task LGN_FLD_005_VeryLongUsernameInputHandling()
    // {
    //     await _loginPage.LoginAsync(new string('a', 300), ValidPassword);

    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);
    //     Assert.That(await _loginPage.IsOnLoginPageAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_FLD_006_VeryLongPasswordInputHandling()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, new string('A', 300));

    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);
    //     Assert.That(await _loginPage.IsOnLoginPageAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_FLD_007_SpecialCharactersInUsernameField()
    // {
    //     await _loginPage.LoginAsync("stud!ent@#", ValidPassword);
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_FLD_008_CopyPasteBehaviorInPasswordField()
    // {
    //     await _loginPage.FillUsernameAsync(ValidUsername);
    //     await _loginPage.PastePasswordAsync(ValidPassword);

    //     Assert.That(await _loginPage.GetPasswordValueAsync(), Is.EqualTo(ValidPassword));
    //     await _loginPage.ClickSubmitAsync();
    //     await AssertSuccessOrGracefulFailureAsync();
    // }

    // [Test]
    // public async Task LGN_SEC_001_SqlInjectionAttemptInUsername()
    // {
    //     await _loginPage.LoginAsync("' OR '1'='1", "anything");
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    //     Assert.That(await _loginPage.ErrorLooksNonTechnicalAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_SEC_002_SqlInjectionAttemptInPassword()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "' OR '1'='1");
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    //     Assert.That(await _loginPage.ErrorLooksNonTechnicalAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_SEC_003_XssPayloadInUsernameInput()
    // {
    //     var dialogShown = false;
    //     Page.Dialog += async (_, dialog) =>
    //     {
    //         dialogShown = true;
    //         await dialog.DismissAsync();
    //     };

    //     await _loginPage.LoginAsync("<script>alert(1)</script>", ValidPassword);

    //     Assert.That(dialogShown, Is.False);
    //     await AssertFailedAuthenticationWithGenericErrorAsync();
    // }

    // [Test]
    // public async Task LGN_SEC_004_BruteForceResistanceOrSafeFailureBehavior()
    // {
    //     var observedSignals = false;
    //     for (var attempt = 0; attempt < 10; attempt++)
    //     {
    //         var stopwatch = Stopwatch.StartNew();
    //         await _loginPage.LoginAsync(ValidUsername, "WrongPass");
    //         stopwatch.Stop();

    //         Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False, $"Unexpected auth bypass at attempt {attempt + 1}.");
    //         Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True, $"Expected error response at attempt {attempt + 1}.");

    //         var errorText = (await _loginPage.GetErrorTextAsync())?.ToLowerInvariant() ?? string.Empty;
    //         var throttlingHint =
    //             errorText.Contains("too many") ||
    //             errorText.Contains("try again later") ||
    //             errorText.Contains("locked") ||
    //             errorText.Contains("captcha");

    //         if (throttlingHint || stopwatch.ElapsedMilliseconds >= 1500)
    //         {
    //             observedSignals = true;
    //         }
    //     }

    //     if (!observedSignals)
    //     {
    //         Assert.Inconclusive(
    //             "No observable anti-bruteforce signal (lock/rate-limit message or response delay) was detected in UI-only checks.");
    //     }
    // }

    // [Test]
    // public async Task LGN_SEC_005_ErrorMessageDoesNotDiscloseUsernameExistence()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "WrongPass");
    //     var existingUserError = (await _loginPage.GetErrorTextAsync())?.Trim();
    //     Assert.That(existingUserError, Is.Not.Null.And.Not.Empty);

    //     await _loginPage.LoginAsync("nonexistent", "WrongPass");
    //     var nonExistingUserError = (await _loginPage.GetErrorTextAsync())?.Trim();
    //     Assert.That(nonExistingUserError, Is.Not.Null.And.Not.Empty);

    //     Assert.That(nonExistingUserError, Is.EqualTo(existingUserError));
    // }

    // [Test]
    // public async Task LGN_SEC_006_SessionCookieSecurityAttributesAfterLogin()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, ValidPassword);
    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);

    //     var cookies = await Context.CookiesAsync();
    //     if (cookies.Count == 0)
    //     {
    //         Assert.Inconclusive("No cookies were exposed by the application context to validate security attributes.");
    //     }

    //     var appCookies = cookies
    //         .Where(cookie => cookie.Domain.Contains(LoginHost, StringComparison.OrdinalIgnoreCase))
    //         .ToList();
    //     Assert.That(appCookies.Count, Is.GreaterThan(0));

    //     var sessionCookies = appCookies
    //         .Where(cookie =>
    //             cookie.Name.Contains("session", StringComparison.OrdinalIgnoreCase) ||
    //             cookie.Name.Contains("auth", StringComparison.OrdinalIgnoreCase) ||
    //             cookie.Name.Contains("wordpress_logged_in", StringComparison.OrdinalIgnoreCase))
    //         .ToList();

    //     if (sessionCookies.Count == 0)
    //     {
    //         Assert.Inconclusive("No explicit session/auth cookie was exposed to validate secure attributes.");
    //     }

    //     Assert.That(sessionCookies.All(cookie => cookie.HttpOnly), Is.True);
    //     Assert.That(sessionCookies.All(cookie => cookie.Secure), Is.True);
    //     Assert.That(
    //         sessionCookies.All(cookie => cookie.SameSite is SameSiteAttribute.Lax or SameSiteAttribute.Strict),
    //         Is.True,
    //         "Expected auth/session cookies to enforce a non-cross-site SameSite policy.");
    // }

    // [Test]
    // public async Task LGN_SEC_007_SessionInvalidationAfterLogout()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, ValidPassword);
    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);

    //     await _securePage.LogoutAsync();
    //     await _securePage.NavigateToUrlAsync(ProtectedUrl);

    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);
    //     Assert.That(await _loginPage.IsOnLoginPageAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_001_ClearReadableFieldLabelsAndPlaceholders()
    // {
    //     var usernameLabel = (await _loginPage.GetUsernameLabelTextAsync())?.Trim() ?? string.Empty;
    //     var passwordLabel = (await _loginPage.GetPasswordLabelTextAsync())?.Trim() ?? string.Empty;
    //     var usernamePlaceholder = (await _loginPage.GetUsernamePlaceholderAsync())?.Trim() ?? string.Empty;
    //     var passwordPlaceholder = (await _loginPage.GetPasswordPlaceholderAsync())?.Trim() ?? string.Empty;

    //     Assert.That(usernameLabel, Is.Not.Empty);
    //     Assert.That(passwordLabel, Is.Not.Empty);
    //     Assert.That(usernameLabel.ToLowerInvariant(), Does.Contain("username"));
    //     Assert.That(passwordLabel.ToLowerInvariant(), Does.Contain("password"));
    //     Assert.That(usernameLabel.Length > 0 || usernamePlaceholder.Length > 0, Is.True);
    //     Assert.That(passwordLabel.Length > 0 || passwordPlaceholder.Length > 0, Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_002_ErrorMessageClarityAndPlacement()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "WrongPass");

    //     Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
    //     var errorText = (await _loginPage.GetErrorTextAsync())?.Trim() ?? string.Empty;
    //     Assert.That(errorText, Is.Not.Empty);
    //     Assert.That(await _loginPage.ErrorLooksNonTechnicalAsync(), Is.True);
    //     Assert.That(await _loginPage.IsErrorNearLoginFormAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_003_KeyboardOnlyNavigationSupport()
    // {
    //     await _loginPage.FocusUsernameAsync();
    //     await _loginPage.FillUsernameAsync(ValidUsername);
    //     await _loginPage.PressTabAsync();
    //     Assert.That(await _loginPage.GetActiveElementIdAsync(), Is.EqualTo("password"));
    //     await _loginPage.FillPasswordAsync(ValidPassword);
    //     await _loginPage.PressEnterAsync();

    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_004_FocusIndicationVisibility()
    // {
    //     await _loginPage.FocusUsernameAsync();
    //     Assert.That(await _loginPage.HasVisibleFocusIndicatorAsync(), Is.True);

    //     await _loginPage.PressTabAsync();
    //     Assert.That(await _loginPage.HasVisibleFocusIndicatorAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_005_MobileViewportResponsivenessOfLoginForm()
    // {
    //     await Page.SetViewportSizeAsync(375, 667);
    //     await Page.ReloadAsync();

    //     Assert.That(await _loginPage.IsLoginFormUsableInViewportAsync(), Is.True);
    // }

    // [Test]
    // public async Task LGN_USA_006_RetryFlowAfterFailedLogin()
    // {
    //     await _loginPage.LoginAsync(ValidUsername, "WrongPass");
    //     Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);

    //     await _loginPage.FillPasswordAsync(ValidPassword);
    //     await _loginPage.ClickSubmitAsync();

    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.True);
    // }

    // private async Task AssertFailedAuthenticationWithGenericErrorAsync()
    // {
    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);
    //     Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
    //     Assert.That(await _loginPage.HasGenericAuthErrorAsync(), Is.True);
    // }

    // private async Task AssertBlockedWithValidationOrErrorAsync(bool expectUsernameValidation, bool expectPasswordValidation)
    // {
    //     Assert.That(await _securePage.IsAtSecurePageAsync(), Is.False);

    //     var usernameValidation = await _loginPage.GetUsernameValidationMessageAsync();
    //     var passwordValidation = await _loginPage.GetPasswordValidationMessageAsync();
    //     var hasUsernameValidation = !string.IsNullOrWhiteSpace(usernameValidation);
    //     var hasPasswordValidation = !string.IsNullOrWhiteSpace(passwordValidation);
    //     var hasError = await _loginPage.IsErrorVisibleAsync();

    //     if (expectUsernameValidation)
    //     {
    //         Assert.That(hasUsernameValidation || hasError, Is.True);
    //     }

    //     if (expectPasswordValidation)
    //     {
    //         Assert.That(hasPasswordValidation || hasError, Is.True);
    //     }
    // }

    // private async Task AssertSuccessOrGracefulFailureAsync()
    // {
    //     if (await _securePage.IsAtSecurePageAsync())
    //     {
    //         Assert.That(await _securePage.IsLogoutVisibleAsync(), Is.True);
    //         return;
    //     }

    //     Assert.That(await _loginPage.IsOnLoginPageAsync(), Is.True);
    //     Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
    // }
}
