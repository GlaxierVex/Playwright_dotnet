using Microsoft.Playwright;
using PlaywrightTests.Config;

namespace PlaywrightTests.Driver
{
    public class PlaywrightDriver
{
    private readonly TestSettings _testSettings;
    private readonly Task<IBrowser> _browser;
    private readonly Task<IBrowserContext> _browserContext;
    private readonly Task<IPage> _page;
    public IPage Page => _page.Result;
    public IBrowser Browser => _browser.Result;
    public IBrowserContext BrowserContext => _browserContext.Result;

    public PlaywrightDriver(TestSettings TestSettings)
        {
            _testSettings = TestSettings;
            _browser = Task.Run(InitializePlaywrightAsync);
            _browserContext = Task.Run(CreateBrowserContextAsync);
            _page = Task.Run(CreatePageAsync);
        }
    private async Task<IBrowser> InitializePlaywrightAsync()
        {
            return await GetBrowserAsync(_testSettings);
        }
    
    private async Task<IBrowserContext> CreateBrowserContextAsync()
        {
            return await (await _browser).NewContextAsync();
        }
    
    private async Task<IPage> CreatePageAsync()
        {
            return await (await _browserContext).NewPageAsync();
        }
    private async Task<IBrowser> GetBrowserAsync(TestSettings TestSettings)
        {
            IPlaywright PlaywrightDriver = await Playwright.CreateAsync();
            BrowserTypeLaunchOptions browserOptions = new()
            {
                Headless = TestSettings.Headless,
                SlowMo = TestSettings.SlowMo
            };
            return TestSettings.DriverType switch
            {
                DriverType.Chromium => await PlaywrightDriver.Chromium.LaunchAsync(browserOptions),
                DriverType.Webkit => await PlaywrightDriver.Webkit.LaunchAsync(browserOptions),
                _ => await PlaywrightDriver.Chromium.LaunchAsync(browserOptions)
            };
        }
    }
}
