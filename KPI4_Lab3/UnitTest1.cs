using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace KPI4_Lab3
{
    public class Tests
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string BaseUrl = "https://the-internet.herokuapp.com";

        [SetUp]
        public void SetUp()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        [Test]
        public void AddRemoveElements()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");

            var addButton = driver.FindElement(By.XPath("//button[text()='Add Element']"));
            addButton.Click();
            addButton.Click();

            var deleteButtons = driver.FindElements(By.CssSelector("button.added-manually"));
            Assert.That(deleteButtons.Count, Is.EqualTo(2));

            deleteButtons[0].Click();

            var remainingButtons = driver.FindElements(By.CssSelector("button.added-manually"));
            Assert.That(remainingButtons.Count, Is.EqualTo(1));
        }

        [Test]
        public void Checkboxes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");

            var checkboxes = driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
            Assert.That(checkboxes.Count, Is.EqualTo(2));

            Assert.That(checkboxes[0].Selected, Is.False);
            Assert.That(checkboxes[1].Selected, Is.True);

            checkboxes[0].Click();
            checkboxes[1].Click();

            Assert.That(checkboxes[0].Selected, Is.True);
            Assert.That(checkboxes[1].Selected, Is.False);
        }

        [Test]
        public void Dropdown()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

            var dropdownElement = driver.FindElement(By.Id("dropdown"));
            var select = new SelectElement(dropdownElement);

            select.SelectByText("Option 1");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 1"));

            select.SelectByValue("2");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2"));
        }

        [Test]
        public void Inputs()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/inputs");

            var numberInput = driver.FindElement(By.CssSelector("input[type='number']"));

            numberInput.SendKeys("21");
            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("21"));

            numberInput.SendKeys(Keys.ArrowUp);
            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("22"));

            numberInput.Clear();
            numberInput.SendKeys("Code");
            Assert.That(numberInput.GetAttribute("value"), Is.Empty);
        }

        [Test]
        public void StatusCodes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");

            driver.FindElement(By.LinkText("200")).Click();
            string message200 = driver.FindElement(By.CssSelector("div.example p")).Text;
            Assert.That(message200, Does.Contain("This page returned a 200 status code."));

            driver.Navigate().Back();

            driver.FindElement(By.LinkText("301")).Click();
            string message301 = driver.FindElement(By.CssSelector("div.example p")).Text;
            Assert.That(message301, Does.Contain("This page returned a 301 status code."));

            driver.Navigate().Back();

            driver.FindElement(By.LinkText("404")).Click();
            string message404 = driver.FindElement(By.CssSelector("div.example p")).Text;
            Assert.That(message404, Does.Contain("This page returned a 404 status code."));

            driver.Navigate().Back();

            driver.FindElement(By.LinkText("500")).Click();
            string message500 = driver.FindElement(By.CssSelector("div.example p")).Text;
            Assert.That(message500, Does.Contain("This page returned a 500 status code."));
        }

        [Test]
        public void DynamicControls()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");
            var checkbox = driver.FindElement(By.CssSelector("#checkbox-example button"));
            checkbox.Click();

            var message = wait.Until(d => d.FindElement(By.Id("message")));
            Assert.That(message.Text, Is.EqualTo("It's gone!"));
            Assert.That(driver.FindElements(By.Id("checkbox")).Count, Is.EqualTo(0));

            var inputField = driver.FindElement(By.CssSelector("#input-example input"));
            Assert.That(inputField.Enabled, Is.False);

            var enableButton = driver.FindElement(By.CssSelector("#input-example button"));
            enableButton.Click();

            wait.Until(d => d.FindElement(By.CssSelector("#input-example input")).Enabled);
            Assert.That(inputField.Enabled, Is.True);
            Assert.That(driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's enabled!"));
        }

        [Test]
        public void FileUpload()
        {
            string fileName = "test_upload.txt";
            string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);
            File.WriteAllText(tempFilePath, "Тестовий файл");

            try
            {
                driver.Navigate().GoToUrl($"{BaseUrl}/upload");

                driver.FindElement(By.Id("file-upload")).SendKeys(tempFilePath);
                driver.FindElement(By.Id("file-submit")).Click();

                string headerText = driver.FindElement(By.TagName("h3")).Text;
                string uploadedFileText = driver.FindElement(By.Id("uploaded-files")).Text.Trim();

                Assert.That(headerText, Is.EqualTo("File Uploaded!"));
                Assert.That(uploadedFileText, Is.EqualTo(fileName));
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }

        [Test]
        public void JavaScriptAlerts()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

            driver.FindElement(By.CssSelector("button[onclick='jsAlert()']")).Click();
            IAlert alert = wait.Until(d => d.SwitchTo().Alert());
            Assert.That(alert.Text, Is.EqualTo("I am a JS Alert"));
            alert.Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You successfully clicked an alert"));

            driver.FindElement(By.CssSelector("button[onclick='jsConfirm()']")).Click();
            IAlert confirm = wait.Until(d => d.SwitchTo().Alert());
            confirm.Accept(); 
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You clicked: Ok"));

            driver.FindElement(By.CssSelector("button[onclick='jsPrompt()']")).Click();
            IAlert prompt = wait.Until(d => d.SwitchTo().Alert());
            prompt.SendKeys("Test");
            prompt.Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You entered: Test"));
        }

        [Test]
        public void MultipleWindows()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/windows");

            string mainWindow = driver.CurrentWindowHandle;
            driver.FindElement(By.LinkText("Click Here")).Click();

            wait.Until(d => d.WindowHandles.Count == 2);
            string newWindow = driver.WindowHandles.First(handle => handle != mainWindow);

            driver.SwitchTo().Window(newWindow);
            wait.Until(d => d.Title == "New Window");

            Assert.That(driver.Title, Is.EqualTo("New Window"));
            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));

            driver.Close();
            driver.SwitchTo().Window(mainWindow);
            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("Opening a new window"));

        }

        [Test]
        public void NotificationMessages()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/notification_message");
            var flashBanner = wait.Until(d => d.FindElement(By.Id("flash")));
            string text = flashBanner.Text;
            bool isValidMessage = text.Contains("Action unsuccesful, please try again");
            
            Assert.That(isValidMessage, Is.False);
            driver.FindElement(By.LinkText("Click here")).Click();

            isValidMessage = text.Contains("Action successful");

            Assert.That(isValidMessage, Is.True);

        }
    }
    
}
