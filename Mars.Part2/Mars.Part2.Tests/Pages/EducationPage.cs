using Mars.Part2.Tests.Model;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars.Part2.Tests.Pages;

public class EducationPage
{
    private readonly WebDriverWait _wait;
    

    private static readonly By EducationTable = By.XPath(
        "//table[thead/tr/th[normalize-space()='University']" +
        " and thead/tr/th[normalize-space()='Graduation Year']]");

    private readonly By UniversityField = By.XPath("//input[@placeholder='College/University Name']");

    private readonly By CountryDropdown = By.XPath("//select[@name='country']");

    private readonly By TitleDropdown = By.XPath("//select[@name='title']");

    private readonly By DegreeField = By.XPath("//input[@placeholder='Degree']");

    private readonly By GraduationYearDropdown = By.XPath("//select[@name='yearOfGraduation']");

    private readonly By AddButton = By.XPath("//input[@value='Add']");

    private readonly By CancelButton = By.XPath("//input[@value='Cancel']");



    public EducationPage(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
    }

    public int GetRecordCount()
    {
        var table = _wait.Until(driver =>
        {
            var element = driver.FindElement(EducationTable);
            return element.Displayed ? element : null;
        });

        return table!.FindElements(By.XPath("./tbody/tr[td]")).Count;
    }

    public void ClickAddNew()
    {
        var addNew = By.XPath(
            "//table[thead//th[normalize-space()='Graduation Year']]" +
            "//thead//div[normalize-space()='Add New']");

        _wait.Until(driver => driver.FindElement(addNew)).Click();
    }

    public void ClickCancel()
    {
        var cancelButton = By.CssSelector("input[type='button'][value='Cancel']");

        var button = _wait.Until(driver =>
            driver.FindElements(cancelButton)
                  .FirstOrDefault(element => element.Displayed && element.Enabled));

        button!.Click();
    }

    public void WaitForFormToClose()
    {
        var cancelButton = By.CssSelector("input[type='button'][value='Cancel']");

        _wait.Until(driver =>
            !driver.FindElements(cancelButton).Any(button => button.Displayed));
    }

    public int CountMatchingRecords(EducationData expected)
    {
        int matches = 0;

        _wait.Until(driver =>
        {
            try
            {
                var table = driver.FindElements(EducationTable)
                    .FirstOrDefault(element => element.Displayed);

                if (table is null)
                    return false;

                int currentMatches = 0;

                foreach (var row in table.FindElements(By.XPath(".//tbody/tr[td]")))
                {
                    var cells = row.FindElements(By.XPath("./td"));

                    if (cells.Count >= 5
                        && cells[0].Text.Trim() == expected.Country
                        && cells[1].Text.Trim() == expected.University
                        && cells[2].Text.Trim() == expected.Title
                        && cells[3].Text.Trim() == expected.Degree
                        && cells[4].Text.Trim() == expected.GraduationYear)
                    {
                        currentMatches++;
                    }
                }

                matches = currentMatches;
                return true;
            }
            catch (StaleElementReferenceException)
            {
                return false; // Retry with a fresh table and fresh rows.
            }
        });

        return matches;
    }

    public void EnterUniversity(string university)
    {
        var universityField = WaitForVisibleElement(UniversityField);

        universityField.Clear();
        universityField.SendKeys(university);
    }


    public void SelectCountry(string country)
    {
        var countryElement = WaitForVisibleElement(CountryDropdown);

        var selectCountry = new SelectElement(countryElement);

        selectCountry.SelectByText(country);
    }


    public void SelectTitle(string title)
    {
        var titleElement =WaitForVisibleElement(TitleDropdown);

        var selectTitle = new SelectElement(titleElement);

        selectTitle.SelectByText(title);
    }


    public void EnterDegree(string degree)
    {
        var degreeField =WaitForVisibleElement(DegreeField);

        degreeField.Clear();
        degreeField.SendKeys(degree);
    }


    public void SelectGraduationYear(string graduationYear)
    {
        var yearElement =WaitForVisibleElement(GraduationYearDropdown);

        var selectYear = new SelectElement(yearElement);

        selectYear.SelectByText(graduationYear);
    }


    public void ClickAddButton()
    {
        var addButton = WaitForVisibleElement(AddButton, requireEnabled: true);

        addButton.Click();
    }


    public void ClickCancelButton()
    {
        var cancelButton = WaitForVisibleElement(CancelButton, requireEnabled: true);
       
        cancelButton.Click();
    }


    public void AddEducation(string university, string country, string title, string degree, string graduationYear)
    {

        ClickAddNew();

        EnterUniversity(university);
        SelectCountry(country);
        SelectTitle(title);
        EnterDegree(degree);
        SelectGraduationYear(graduationYear);

        ClickAddButton();
    }

    public void DeleteEducation(
    string country,
    string university,
    string title,
    string degree,
    string graduationYear)
    {
        var removeIcon = _wait.Until(driver =>
        {
            var table = driver.FindElement(EducationTable);
            if (!table.Displayed)
                return null;

            IWebElement? matchingRow = null;

            foreach (var row in table.FindElements(By.XPath(".//tbody/tr[td]")))
            {
                var cells = row.FindElements(By.XPath("./td"));

                if (cells.Count < 5
                    || cells[0].Text.Trim() != country
                    || cells[1].Text.Trim() != university
                    || cells[2].Text.Trim() != title
                    || cells[3].Text.Trim() != degree
                    || cells[4].Text.Trim() != graduationYear)
                {
                    continue;
                }

                if (matchingRow is not null)
                {
                    throw new InvalidOperationException(
                        $"More than one education row matches '{university}'.");
                }

                matchingRow = row;
            }

            if (matchingRow is null)
                return null;

            // The Completion Task used the "remove" icon for this row.
            var icon = matchingRow.FindElement(By.CssSelector("i.remove"));
            return icon.Displayed && icon.Enabled ? icon : null;
        });

        removeIcon!.Click();
    }

    // duplicate message
    public void WaitForDuplicateEducationWarning()
    {
        var warning = By.XPath(
            "//*[normalize-space()='This information is already exist.']");

        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }

    //education required field and Add spaces for university or Degree
    public void SubmitEducation(EducationData education)
    {
        ClickAddNew();

        if (!string.IsNullOrEmpty(education.University))
            EnterUniversity(education.University);

        if (!string.IsNullOrWhiteSpace(education.Country))
            SelectCountry(education.Country);

        if (!string.IsNullOrWhiteSpace(education.Title))
            SelectTitle(education.Title);

        if (!string.IsNullOrEmpty(education.Degree))
            EnterDegree(education.Degree);

        if (!string.IsNullOrWhiteSpace(education.GraduationYear))
            SelectGraduationYear(education.GraduationYear);

        ClickAddButton();
    }

    public void WaitForRequiredFieldsWarning()
    {
        var warning = By.XPath(
            "//*[normalize-space()='Please enter all the fields']");

        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }

    public bool IsEducationFormOpen()
    {
        /*var cancelButton = By.CssSelector("input[type='button'][value='Cancel']");
        return _driver.FindElements(cancelButton).Any(button => button.Displayed);*/

        var cancelButton = By.CssSelector("input[type='button'][value='Cancel']");

        var button = _wait.Until(driver =>
            driver.FindElements(cancelButton)
                  .FirstOrDefault(element => element.Displayed && element.Enabled));

        return button != null;

    }

    public void WaitForFieldsSpaceWarning()
    {
        var warning = By.XPath(
            "//*[normalize-space()='Education information was invalid']");

        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }

    public void WaitForEducationMessage()
    {
        var warning = By.XPath(
            "//*[normalize-space()='Education has been added']");

        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }



    private IWebElement WaitForVisibleElement(By locator, bool requireEnabled = false)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed && (!requireEnabled || element.Enabled)
                ? element
                : null;
        })!;
    }

   



}