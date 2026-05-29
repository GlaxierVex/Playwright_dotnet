using PlaywrightTests.Driver;
using PlaywrightTests.Config;

namespace PlaywrightTests.tests
{
    public class Test01
    {
        private PlaywrightDriver _driver;
        [SetUp]
        public async Task SetupAsync()
        {
            TestSettings testSettings = new()
            {
                Headless = false,
                SlowMo = 500,
                DriverType = DriverType.Chromium
            };
            _driver = new(testSettings);
        }
        [Test]
        public async Task Test01Async()
        {
            await _driver.Page.GotoAsync("https://www.saucedemo.com/");
            await _driver.Page.FillAsync("//input[@data-test='username']", "standard_user");
            await _driver.Page.FillAsync("//input[@data-test='password']", "secret_sauce");
            await _driver.Page.ClickAsync("//input[@data-test='login-button']");
        }
        [TearDown]
        public async Task TearDownAsync()
        {
            await _driver.BrowserContext.CloseAsync();
            await _driver.BrowserContext.DisposeAsync();
            await _driver.Browser.CloseAsync();
            await _driver.Browser.DisposeAsync();
            await _driver.Page.CloseAsync();
            await _driver.Page.DisposeAsync();
        }
}
}