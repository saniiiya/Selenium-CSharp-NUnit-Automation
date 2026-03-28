using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework
{
    public class LoginPage
    {
        IWebDriver driver;
        WaitHelper wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WaitHelper(driver);
        }
        public void OpenWebsite()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        }
        public void Login(string user, string pass)
        {
            driver.FindElement(By.Id("user-name")).SendKeys(user);
            driver.FindElement(By.Id("password")).SendKeys(pass);
            driver.FindElement(By.Id("login-button")).Click();

        }
    }
}