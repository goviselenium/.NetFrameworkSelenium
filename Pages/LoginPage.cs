using OpenQA.Selenium;
using SeleniumAutomationFramework.Pages;

namespace SeleniumAutomationFramework.Pages
{
    public class LoginPage : BasePage
    {
        private By UsernameField => By.Id("username");
        private By PasswordField => By.Id("password");
        private By LoginButton => By.Id("login");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void EnterUsername(string username)
        {
            EnterText(UsernameField, username);
        }

        public void EnterPassword(string password)
        {
            EnterText(PasswordField, password);
        }

        public void ClickLogin()
        {
            ClickElement(LoginButton);
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }
    }
}