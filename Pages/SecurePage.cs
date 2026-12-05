using System.Threading.Tasks;
using Microsoft.Playwright;

namespace LoginAutomationWithBMAD.Pages;

public class SecurePage
{
    private readonly IPage _page;
    private readonly ILocator _pageHeader;
    private readonly ILocator _logoutLink;

    public SecurePage(IPage page)
    {
        _page = page;
        _pageHeader = _page.Locator("h1");
        _logoutLink = _page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Log out" });
    }

    public Task<bool> IsAtSecurePageAsync() =>
        _page.EvaluateAsync<bool>(
            "() => window.location.href.toLowerCase().includes('/logged-in-successfully')");

    public async Task<string> GetHeaderTextAsync()
    {
        var text = await _pageHeader.TextContentAsync();
        return text?.Trim() ?? string.Empty;
    }

    public Task<bool> IsLogoutVisibleAsync() => _logoutLink.IsVisibleAsync();

    public Task LogoutAsync() => _logoutLink.ClickAsync();

    public Task NavigateToUrlAsync(string url) => _page.GotoAsync(url);
}
