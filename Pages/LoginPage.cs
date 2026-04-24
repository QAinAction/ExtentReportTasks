using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Reqnroll;
using System.Threading.Tasks;

namespace CompetitionAutomationtest.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        public IWebDriver Driver => _driver;
        private readonly WebDriverWait _wait;
        private readonly By SignInLink = By.XPath("//*[@id=\"home\"]/div/div/div[1]/div/a");
        private readonly By EmailAddressTextBox = By.XPath("//input[@name='email']");
        private readonly By PasswordTextBox = By.XPath("//input[@name='password']");
        private readonly By LoginButton = By.XPath("/html/body/div[2]/div/div/div[1]/div/div[4]/button");



        // Initializes a new instance of the LanguagePage class with a WebDriver instance.
        // Sets up a 10-second wait ti
        public LoginPage(IWebDriver driver) // Inject IWebDriver directly
        {
            _driver = driver;
        }

        public void ClickSignInLink()
        {
            _driver.FindElement(SignInLink).Click();
        }

        public void EnterEmail(string emailid)
        {
            _driver.FindElement(EmailAddressTextBox).SendKeys(emailid);
        }

        public void EnterPassword(string password)
        {
            _driver.FindElement(PasswordTextBox).SendKeys(password);
        }
        public void EnterLoginButton()
        {
            _driver.FindElement(LoginButton).Click();

        }

        public void Login(string emailid, string password)
        {
            ClickSignInLink();
            EnterEmail(emailid);
            EnterPassword(password);
            EnterLoginButton();
        }

        }

}
