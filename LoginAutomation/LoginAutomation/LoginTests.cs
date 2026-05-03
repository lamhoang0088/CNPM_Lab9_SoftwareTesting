using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using CsvHelper;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Xunit;

namespace LoginAutomation
{
    public class LoginTests
    {
        public static IEnumerable<object[]> GetTestData()
        {
            using (var reader = new StreamReader("LoginTestData.csv"))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                foreach (var record in csv.GetRecords<TestData>())
                {
                    // Lưu ý: Đã sửa lại chữ U và P in hoa để khớp với class TestData ở dưới
                    yield return new object[] { record.Username, record.Password };
                }
            }
        }

        [Theory]
        [MemberData(nameof(GetTestData))]
        public void Login_WithValidCredentials_ShouldSucceed(string username, string password)
        {
            // Initialize the ChromeDriver
            using (IWebDriver driver = new ChromeDriver())
            {
                driver.Navigate().GoToUrl("file:///D:/hoc%20tap/nam2/hk2/cong%20nghe%20phan%20mem/thuc%20hanh/lab9/login.html");

                // Find the username and password fields and fill them
                driver.FindElement(By.Id("username")).SendKeys(username);
                driver.FindElement(By.Id("password")).SendKeys(password);

                // Click the login button
                driver.FindElement(By.Id("loginButton")).Click();

                // Dừng 2 giây để bạn kịp nhìn thấy trình duyệt tự động điền (tùy chọn)
                System.Threading.Thread.Sleep(2000);
            }
        }

        public class TestData
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }
    }
}