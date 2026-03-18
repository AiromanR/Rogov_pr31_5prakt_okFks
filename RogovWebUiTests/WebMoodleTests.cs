using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace RogovWebUiTests
{
    public class WebMoodleTests : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();
        public void Dispose()
        {
            _webDriver.Dispose();
        }

        //Блок начального доступа к приложению
        [Fact]
        public void StartConditionTestCorrectTitle() //Тайтл
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string expectedTitle = "Сервис заметок";
            Assert.Equal(expectedTitle, _webDriver.Title);
            _webDriver.Close();
        }
        [Fact]
        public void TestAuthSubmitIsAccesable() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));
            Assert.True(element.Displayed);
            Assert.True(element.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void TestAuthUsernameIsAccesable() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            Assert.True(element.Displayed);
            Assert.True(element.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void TestAuthPasswordIsAccesable() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            Assert.True(element.Displayed);
            Assert.True(element.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void TestLoginTabIsAccesable() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"loginTab\"]"));
            Assert.True(element.Displayed);
            Assert.True(element.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void TestRegisterTabIsAccesable() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"registerTab\"]"));
            Assert.True(element.Displayed);
            Assert.True(element.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void TestLoginTabModeChange() //Переходы
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string expectedClassName = "tab active";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"loginTab\"]"));
            element.Click();
            string actualClassName = element.GetDomAttribute("class");
            Assert.Equal(expectedClassName, actualClassName);
            _webDriver.Close();
        }
        [Fact]
        public void TestRegisterTabModeChange() //Переходы
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string expectedClassName = "tab active";
            IWebElement element = _webDriver.FindElement(By.XPath("//*[@id=\"registerTab\"]"));
            element.Click();
            string actualClassName = element.GetDomAttribute("class");
            Assert.Equal(expectedClassName, actualClassName);
            _webDriver.Close();
        }
        [Fact]
        public void CorrectActionsTest() //Корректные
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string messageBoxXpath = "//*[@id=\"message\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            Assert.False(messageBox.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void NotCorrectActionsTest() //Некорректные
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string messageBoxXpath = "//*[@id=\"message\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "wrongpass";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            Assert.True(messageBox.Displayed);
            _webDriver.Close();
        }

        //Блок работы с учетной записью пользователя
        [Fact]
        public void LoginTest() //Вход
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string welcomeTextXpath = "//*[@id=\"welcomeText\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement welcomeText = _webDriver.FindElement(By.XPath(welcomeTextXpath));
            Assert.True(welcomeText.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void LoginWithWrongPasswordTest() //Ошибочный вход
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string welcomeTextXpath = "//*[@id=\"welcomeText\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "wrongpass";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement welcomeText = _webDriver.FindElement(By.XPath(welcomeTextXpath));
            Assert.False(welcomeText.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void ConditionAfterLoginTest() //Состояние
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string authSection = "//*[@id=\"authSection\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            IWebElement section = _webDriver.FindElement(By.XPath(authSection));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            Assert.False(section.Displayed);
            _webDriver.Close();
        }

        //Блок основной рабочей области приложения
        [Fact]
        public void MainInterfaceDisplayedTest() //Отображение
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string sectionXPath = "//*[@id=\"notesSection\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement mainSection = _webDriver.FindElement(By.XPath(sectionXPath));
            Assert.True(mainSection.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void BasicElementsAccessTest() //Доступность
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string newNoteButtonXpath = "//*[@id=\"newNoteBtn\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            IWebElement newNoteButton = _webDriver.FindElement(By.XPath(newNoteButtonXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            Assert.True(newNoteButton.Enabled);
            Assert.True(saveNoteButton.Enabled);
            _webDriver.Close();
        }
        [Fact]
        public void WorkStateTest() //Переходы
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string mainSectionXPath = "//*[@id=\"notesSection\"]";
            string authSectionXpath = "//*[@id=\"authSection\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string logoutXpath = "//*[@id=\"logoutBtn\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement mainSection = _webDriver.FindElement(By.XPath(mainSectionXPath));
            IWebElement authSection = _webDriver.FindElement(By.XPath(authSectionXpath));
            Assert.True(mainSection.Displayed);
            Assert.False(authSection.Displayed);
            IWebElement logout = _webDriver.FindElement(By.XPath(logoutXpath));
            logout.Click();
            Thread.Sleep(2000);
            Assert.True(authSection.Displayed);
            Assert.False(mainSection.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void PageContentChangeTest() //Изменение
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string accessBlockXpath = "//*[@id=\"shareBlock\"]";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "тейст";
            string inputContent = "тейстовый контент";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            Thread.Sleep(2000);
            IWebElement accessBlock = _webDriver.FindElement(By.XPath(accessBlockXpath));
            Assert.True(accessBlock.Displayed);
            _webDriver.Close();
        }

        //Блок операций с пользовательскими данными
        [Fact]
        public void NewNoteTest() //Создание
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string messageBoxXpath = "//*[@id=\"message\"]/span";
            string expectedMessage = "Заметка создана.";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "НотеТест1";
            string inputContent = "НотеКонтент";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            Assert.Equal(expectedMessage, messageBox.Text);
            _webDriver.Close();
        }
        [Fact]
        public void NewNoteBadActionsTest() //Негативное
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string messageBoxXpath = "//*[@id=\"message\"]";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "";
            string inputContent = "контент";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            Assert.Contains("hidden", messageBox.GetDomAttribute("class"));
            _webDriver.Close();
        }
        [Fact]
        public void RemoveNoteTest() //Удаление
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string messageBoxXpath = "//*[@id=\"message\"]/span";
            string expectedMessage = "Заметка удалена.";
            string removeItemXpath = "//*[@id=\"notesList\"]/li[1]";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string removeNoteButtonXpath = "//*[@id=\"deleteBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "НотеТест1";
            string inputContent = "ТестовыйКонтент";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            _webDriver.FindElement(By.XPath(removeItemXpath)).Click();
            Thread.Sleep(2000);
            _webDriver.FindElement(By.XPath(removeNoteButtonXpath)).Click();
            _webDriver.SwitchTo().Alert().Accept();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            string actualMessage = messageBox.Text;
            Assert.Equal(expectedMessage, actualMessage);
            _webDriver.Close();
        }
        
        //Блок пользовательских ограничений и доступов
        [Fact]
        public void OwnerDeleteShareAvailable() //Доступность владельца данных
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string firstItemXpath = "//*[@id=\"notesList\"]/li[1]";
            string deleteBtnXpath = "//*[@id=\"deleteBtn\"]";
            string shareBlockXpath = "//*[@id=\"shareBlock\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "dd";
            string inputContent = "контент";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            Thread.Sleep(2000);
            _webDriver.FindElement(By.XPath(firstItemXpath)).Click();
            Thread.Sleep(2000);
            IWebElement deleteBtn = _webDriver.FindElement(By.XPath(deleteBtnXpath));
            IWebElement shareBlock = _webDriver.FindElement(By.XPath(shareBlockXpath));
            Assert.True(deleteBtn.Enabled);
            Assert.True(shareBlock.Displayed);
            _webDriver.Close();
        }
        [Fact]
        public void DeleteBtnRestrictedInitially() //Ограничения владельца данных
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string deleteBtnXpath = "//*[@id=\"deleteBtn\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement deleteBtn = _webDriver.FindElement(By.XPath(deleteBtnXpath));
            Assert.False(deleteBtn.Enabled);
            _webDriver.Close();
        }

        //Блок сообщений интерфейса и обратной связи 
        [Fact]
        public void SuccessMessageDisplayed() //Успех
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string messageBoxXpath = "//*[@id=\"message\"]/span";
            string expectedMessage = "Заметка создана.";
            string titleBoxXpath = "//*[@id=\"noteTitle\"]";
            string contentBoxXpath = "//*[@id=\"noteContent\"]";
            string saveNoteButtonXpath = "//*[@id=\"saveBtn\"]";
            string passBoxXpath = "//*[@id=\"authPassword\"]";
            string loginBoxXpath = "//*[@id=\"authUsername\"]";
            string buttonXpath = "//*[@id=\"authSubmit\"]";
            string inputLogin = "qwerty123";
            string inputPassword = "qwerty123";
            string inputTitle = "ТестНаСообщение";
            string inputContent = "ААААААААА";
            IWebElement loginBox = _webDriver.FindElement(By.XPath(loginBoxXpath));
            IWebElement passBox = _webDriver.FindElement(By.XPath(passBoxXpath));
            IWebElement button = _webDriver.FindElement(By.XPath(buttonXpath));
            IWebElement saveNoteButton = _webDriver.FindElement(By.XPath(saveNoteButtonXpath));
            loginBox.SendKeys(inputLogin);
            passBox.SendKeys(inputPassword);
            button.Click();
            Thread.Sleep(2000);
            IWebElement titleBox = _webDriver.FindElement(By.XPath(titleBoxXpath));
            IWebElement contentBox = _webDriver.FindElement(By.XPath(contentBoxXpath));
            titleBox.SendKeys(inputTitle);
            contentBox.SendKeys(inputContent);
            saveNoteButton.Click();
            Thread.Sleep(2000);
            IWebElement messageBox = _webDriver.FindElement(By.XPath(messageBoxXpath));
            Assert.Equal(expectedMessage, messageBox.Text);
            _webDriver.Close();
        }
    }
}