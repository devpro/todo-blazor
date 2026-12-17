using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Reqnroll;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Steps;

[Binding]
public partial class HomeSteps(ScenarioContext scenarioContext)
    : StepBase(scenarioContext)
{
    [Given("I navigate to the home page")]
    public async Task GivenNavigateToHomePage()
    {
        // shows the login page, because the home page is the list of the signed-in user
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateToAsync(ServerAddress);
        SetCurrentPage(loginPage);
    }

    [Given("the login page shows {string}")]
    public async Task GivenLoginPageShowsTitle(string expectedTitle)
    {
        var loginPage = GetCurrentPage<LoginPage>();
        await loginPage.VerifyPageHeaderAsync(expectedTitle);
    }

    [Given("I am a new user")]
    public async Task GivenAmNewUser()
    {
        await GivenNavigateToHomePage();
        await WhenOpenRegisterPage();
    }

    [When("I open the login page")]
    public async Task WhenOpenLogin()
    {
        var currentPage = GetCurrentPage<PageBase>();
        var loginPage = await currentPage.OpenLoginAsync();
        await loginPage.VerifyPageHeaderAsync("Log in");
        SetCurrentPage(loginPage);
    }

    [When("I open the register page")]
    public async Task WhenOpenRegisterPage()
    {
        var currentPage = GetCurrentPage<PageBase>();
        var registerPage = await currentPage.OpenRegisterAsync();
        await registerPage.VerifyPageHeaderAsync("Register");
        SetCurrentPage(registerPage);
    }

    [When("I open the todo page")]
    public async Task OpenTheTodoPage()
    {
        var currentPage = GetCurrentPage<PageBase>();
        var todoPage = await currentPage.OpenTodoAsync();
        await todoPage.VerifyPageHeaderAsync(TodoTitleRegex());
        SetCurrentPage(todoPage);
    }

    [GeneratedRegex("My tasks", RegexOptions.None)]
    private static partial Regex TodoTitleRegex();
}
