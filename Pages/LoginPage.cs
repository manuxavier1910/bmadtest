using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using System.Linq;

namespace LoginAutomationWithBMAD.Pages;

public class LoginPage
{
    private readonly IPage _page;
    private readonly ILocator _usernameInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _submitButton;
    private readonly ILocator _errorMessage;
    private readonly ILocator _usernameLabel;
    private readonly ILocator _passwordLabel;
    private readonly ILocator _loginForm;

    public LoginPage(IPage page)
    {
        _page = page;
        _usernameInput = _page.Locator("#username");
        _passwordInput = _page.Locator("#password");
        _submitButton = _page.Locator("#submit");
        _errorMessage = _page.Locator("#error");
        _usernameLabel = _page.Locator("label[for='username']");
        _passwordLabel = _page.Locator("label[for='password']");
        _loginForm = _page.Locator("form").First;
    }

    public async Task FillCredentialsAsync(string username, string password)
    {
        await _usernameInput.FillAsync(username);
        await _passwordInput.FillAsync(password);
    }

    public Task FillUsernameAsync(string username) => _usernameInput.FillAsync(username);

    public Task FillPasswordAsync(string password) => _passwordInput.FillAsync(password);

    public Task ClickSubmitAsync() => _submitButton.ClickAsync();

    public Task PressEnterInPasswordAsync() => _passwordInput.PressAsync("Enter");

    public async Task LoginAsync(string username, string password)
    {
        await FillCredentialsAsync(username, password);
        await ClickSubmitAsync();
    }

    public async Task LoginWithEnterKeyAsync(string username, string password)
    {
        await FillCredentialsAsync(username, password);
        await PressEnterInPasswordAsync();
    }

    public Task<string?> GetErrorTextAsync() => _errorMessage.TextContentAsync();

    public Task<bool> IsErrorVisibleAsync() => _errorMessage.IsVisibleAsync();

    public async Task<bool> HasGenericAuthErrorAsync()
    {
        if (!await IsErrorVisibleAsync())
        {
            return false;
        }

        var text = (await GetErrorTextAsync())?.Trim().ToLowerInvariant() ?? string.Empty;
        return text.Contains("invalid") || text.Contains("your username is invalid") || text.Contains("password");
    }

    public async Task<bool> ErrorLooksNonTechnicalAsync()
    {
        var text = (await GetErrorTextAsync())?.ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var technicalSignals = new[] { "exception", "stack", "trace", "sql", "database", "syntax error" };
        return technicalSignals.All(signal => !text.Contains(signal));
    }

    public Task<string?> GetPasswordFieldTypeAsync() => _passwordInput.GetAttributeAsync("type");

    public Task<string?> GetUsernameValidationMessageAsync() =>
        _usernameInput.EvaluateAsync<string?>("el => el.validationMessage");

    public Task<string?> GetPasswordValidationMessageAsync() =>
        _passwordInput.EvaluateAsync<string?>("el => el.validationMessage");

    public Task<string?> GetUsernameValueAsync() =>
        _usernameInput.EvaluateAsync<string?>("el => el.value");

    public Task<string?> GetPasswordValueAsync() =>
        _passwordInput.EvaluateAsync<string?>("el => el.value");

    public Task<string?> GetUsernameLabelTextAsync() => _usernameLabel.TextContentAsync();

    public Task<string?> GetPasswordLabelTextAsync() => _passwordLabel.TextContentAsync();

    public Task<string?> GetUsernamePlaceholderAsync() => _usernameInput.GetAttributeAsync("placeholder");

    public Task<string?> GetPasswordPlaceholderAsync() => _passwordInput.GetAttributeAsync("placeholder");

    public Task FocusUsernameAsync() => _usernameInput.FocusAsync();

    public Task PressTabAsync() => _page.Keyboard.PressAsync("Tab");

    public Task PressShiftTabAsync() => _page.Keyboard.PressAsync("Shift+Tab");

    public Task PressEnterAsync() => _page.Keyboard.PressAsync("Enter");

    public Task<string?> GetActiveElementIdAsync() =>
        _page.EvaluateAsync<string?>("() => (document.activeElement as HTMLElement)?.id ?? null");

    public Task<bool> HasVisibleFocusIndicatorAsync() =>
        _page.EvaluateAsync<bool>(
            "() => {" +
            "const el = document.activeElement;" +
            "if (!el) return false;" +
            "const s = getComputedStyle(el);" +
            "const outlineVisible = s.outlineStyle !== 'none' && s.outlineWidth !== '0px';" +
            "const boxShadowVisible = s.boxShadow && s.boxShadow !== 'none';" +
            "const borderVisible = s.borderStyle !== 'none' && s.borderWidth !== '0px';" +
            "return Boolean(outlineVisible || boxShadowVisible || borderVisible);" +
            "}");

    public Task PastePasswordAsync(string password) =>
        _passwordInput.EvaluateAsync(
            "(el, value) => {" +
            "const input = el;" +
            "input.focus();" +
            "input.value = String(value);" +
            "input.dispatchEvent(new Event('input', { bubbles: true }));" +
            "input.dispatchEvent(new Event('change', { bubbles: true }));" +
            "}",
            password);

    public async Task<bool> IsErrorNearLoginFormAsync()
    {
        var formBox = await _loginForm.BoundingBoxAsync();
        var errorBox = await _errorMessage.BoundingBoxAsync();
        if (formBox is null || errorBox is null)
        {
            return false;
        }

        var horizontallyAligned =
            errorBox.X <= formBox.X + formBox.Width &&
            errorBox.X + errorBox.Width >= formBox.X;
        var verticalDistance = Math.Abs(errorBox.Y - (formBox.Y + formBox.Height));
        return horizontallyAligned && verticalDistance < 220;
    }

    public async Task<bool> IsLoginFormUsableInViewportAsync()
    {
        var viewportWidth = await _page.EvaluateAsync<int>("() => window.innerWidth");
        var viewportHeight = await _page.EvaluateAsync<int>("() => window.innerHeight");
        var scrollWidth = await _page.EvaluateAsync<int>("() => document.documentElement.scrollWidth");

        var formBox = await _loginForm.BoundingBoxAsync();
        var usernameBox = await _usernameInput.BoundingBoxAsync();
        var passwordBox = await _passwordInput.BoundingBoxAsync();
        var submitBox = await _submitButton.BoundingBoxAsync();

        if (formBox is null || usernameBox is null || passwordBox is null || submitBox is null)
        {
            return false;
        }

        static bool IsInsideViewport(LocatorBoundingBoxResult box, int width, int height) =>
            box.X >= 0 &&
            box.Y >= 0 &&
            box.X + box.Width <= width + 1 &&
            box.Y + box.Height <= height + 1;

        return scrollWidth <= viewportWidth + 1 &&
               IsInsideViewport(formBox, viewportWidth, viewportHeight) &&
               IsInsideViewport(usernameBox, viewportWidth, viewportHeight) &&
               IsInsideViewport(passwordBox, viewportWidth, viewportHeight) &&
               IsInsideViewport(submitBox, viewportWidth, viewportHeight);
    }

    public Task<bool> IsOnLoginPageAsync() =>
        _page.EvaluateAsync<bool>(
            "() => window.location.href.toLowerCase().includes('/practice-test-login')");
}
