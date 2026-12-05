using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace LoginAutomationWithBMAD.Framework;

public abstract class PlaywrightTestBase
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    protected virtual string LoginUrl =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("PTA_LOGIN_URL"))
            ? "https://practicetestautomation.com/practice-test-login/"
            : Environment.GetEnvironmentVariable("PTA_LOGIN_URL")!;

    [SetUp]
    public async Task BaseSetUpAsync()
    {
        var headless = !string.Equals(
            Environment.GetEnvironmentVariable("PLAYWRIGHT_HEADFUL"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = headless
        });
        Context = await Browser.NewContextAsync();
        Page = await Context.NewPageAsync();
        await NavigateToLoginAsync();
    }

    protected Task NavigateToLoginAsync()
    {
        return Page.GotoAsync(LoginUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 60000
        });
    }

    [TearDown]
    public async Task BaseTearDownAsync()
    {
        if (Context is not null)
        {
            await Context.CloseAsync();
        }

        if (Browser is not null)
        {
            await Browser.CloseAsync();
        }

        Playwright?.Dispose();
    }
}
