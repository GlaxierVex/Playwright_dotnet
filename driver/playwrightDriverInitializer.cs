using Microsoft.Playwright;
using PlaywrightTests.Config;

namespace PlaywrightTests.Driver
{
    public class PlaywrightDriverInitializer
    {
        public async Task<IBrowser> GetChromeDriverAsync(TestSettings TestSettings)
        {
            BrowserTypeLaunchOptions options = GetParameters(TestSettings.Args, TestSettings.Timeout, TestSettings.Headless, TestSettings.SlowMo);
            return await GetBrowserAsync(DriverType.Chromium, options);
        }

        private async Task<IBrowser> GetBrowserAsync(DriverType DriverType, BrowserTypeLaunchOptions options)
        {
            IPlaywright PlaywrightDriver = await Playwright.CreateAsync();
            return await PlaywrightDriver[DriverType.ToString().ToLower()].LaunchAsync(options);
        }

        private BrowserTypeLaunchOptions GetParameters(string[]? args, float? timeout = 30f, bool headless = false, float slowMo = 500)
        {
            return new()
            {
                Args = args,
                Timeout = timeout,
                Headless = headless,
                SlowMo = slowMo
            };
        }
    }
}