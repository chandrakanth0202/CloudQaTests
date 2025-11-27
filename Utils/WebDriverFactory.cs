using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace CloudQaTests.Utils
{
    public static class WebDriverFactory
    {
        public static IWebDriver CreateChromeDriver(bool headless = false)
        {
            var options = new ChromeOptions();
            if (headless) options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1280,900");
            // options.AddArgument("--remote-debugging-port=9222");
            var driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
            return driver;
        }
    }
}
