using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Support;
using Reqnroll;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Steps;

[Binding]
public class AuthenticationSteps(ScenarioContext scenarioContext)
    : StepBase(scenarioContext)
{
    [When("I enter invalid credentials")]
    public async Task EnterInvalidCredentials()
    {
        var loginPage = GetCurrentPage<LoginPage>();
        await loginPage.EnterCredentialsAsync(GenerateEmail(), GeneratePassword());

    }

    [Then("I see login error {string}")]
    public async Task SeeLoginError(string message)
    {
        var loginPage = GetCurrentPage<LoginPage>();
        await loginPage.SubmitAndVerifyFailureAsync(message);
    }

    [When("I login with the registered credentials")]
    public async Task LoginRegistered()
    {
        var currentPage = GetCurrentPage<PageBase>();
        var loginPage = await currentPage.OpenLoginAsync();
        await loginPage.EnterCredentialsAsync((string)_scenarioContext[ScenarioContextKeys.RegisteredEmail],
            (string)_scenarioContext[ScenarioContextKeys.RegisteredPassword]);
        SetCurrentPage(loginPage);
    }

    [Then("I am on the todo page after successful login")]
    public async Task OnTheTodoPageAfterSuccessfulLogin()
    {
        var loginPage = GetCurrentPage<LoginPage>();
        var todoPage = await loginPage.SubmitAndVerifySuccessAsync();
        SetCurrentPage(todoPage);
    }

    [Given("I am logged in")]
    public async Task AmLoggedIn()
    {
        await LoginRegistered();
        await OnTheTodoPageAfterSuccessfulLogin();
    }

    [When("I click logout")]
    public async Task ClickLogout()
    {
        var currentPage = GetCurrentPage<PageBase>();
        var loginPage = await currentPage.ClickLogoutAsync();
        SetCurrentPage(loginPage);
    }

    [Then("I am back on the login page")]
    public async Task BackOnTheLoginPage()
    {
        var loginPage = GetCurrentPage<LoginPage>();
        await loginPage.VerifyPageHeaderAsync("Log in");
    }
}
