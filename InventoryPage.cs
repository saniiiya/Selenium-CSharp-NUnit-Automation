using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework
{
    public class InventoryPage
    {
        IWebDriver driver;
        WaitHelper wait;

        public InventoryPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WaitHelper(driver);
        }


        public void AddItemToCart()
        {
            wait.WaitForElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
        }

        public void OpenCart()
        {
            wait.WaitForElement(By.ClassName("shopping_cart_link")).Click();
        }
    }
}