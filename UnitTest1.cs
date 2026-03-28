using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;


using OpenQA.Selenium.Chrome;
using System.IO;

namespace AutomationFramework
{

    public class Tests      
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()     
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void LaunchWebsite()     
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            LoginPage login = new LoginPage(driver);
            login.OpenWebsite();
            login.Login("standard_user", "secret_sauce");
            Assert.IsTrue(driver.Url.Contains("inventory"), "Login failed");
        }

        [Test]
        public void InvalidLogin()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            LoginPage login = new LoginPage(driver);
            login.OpenWebsite();
            login.Login("standard_user", "wrong");

            Assert.IsTrue(driver.PageSource.Contains("Epic sadface"), "Error not shown");
        }

        [Test]
        public void AddToCartTest()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            LoginPage login = new LoginPage(driver);
            login.Login("standard_user", "secret_sauce");

            InventoryPage inventory = new InventoryPage(driver);
            inventory.AddItemToCart();
            inventory.OpenCart();

            Assert.IsTrue(driver.Url.Contains("cart"), "Item not added to cart");
        }

        [TearDown]
        public void TearDown()    
        {

            var status = TestContext.CurrentContext.Result.Outcome.Status;

            if (status == TestStatus.Failed)
            {
                try
                {
                    var screenshot = ((ITakesScreenshot)driver).GetScreenshot();

                    // create Screenshots folder
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // file name = TestName + timestamp
                    var fileName = TestContext.CurrentContext.Test.Name + "_" +
                                   System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

                    var filePath = Path.Combine(folder, fileName);

                    screenshot.SaveAsFile(filePath);
                }
                catch (System.Exception e)
                {
                    TestContext.WriteLine("Screenshot failed: " + e.Message);
                }
            }

            driver.Quit();

            
        }
    }
}
