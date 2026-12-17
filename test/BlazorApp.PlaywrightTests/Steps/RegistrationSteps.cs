using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Support;
using Reqnroll;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Steps;

[Binding]
public class RegistrationSteps(ScenarioContext scenarioContext)
    : StepBase(scenarioContext)
{
    private KestrelWebAppFactory<Program> Factory => (KestrelWebAppFactory<Program>)_scenarioContext[ScenarioContextKeys.AppFactory];

    [Given("I have an invitation link")]
    public async Task HaveAnInvitationLink()
    {
        _scenarioContext[ScenarioContextKeys.Invitation] = await Factory.CreateInvitationAsync();
    }

    [When("I open the invitation link")]
    public async Task OpenTheInvitationLink()
    {
        var registerPage = new RegisterPage(Page);
        await registerPage.NavigateToAsync(ServerAddress, (string)_scenarioContext[ScenarioContextKeys.Invitation]);
        SetCurrentPage(registerPage);
    }

    [Given("I am a new user")]
    public async Task AmANewUser()
    {
        await HaveAnInvitationLink();
        await OpenTheInvitationLink();
    }

    [Given("I register with valid credentials")]
    [When("I register with valid credentials")]
    public async Task RegisterWithValidCredentials()
    {
        var registerPage = GetCurrentPage<RegisterPage>();
        var email = GenerateEmail();
        var password = GeneratePassword();
        _scenarioContext[ScenarioContextKeys.RegisteredEmail] = email;
        _scenarioContext[ScenarioContextKeys.RegisteredPassword] = password;
        await registerPage.EnterCredentialsAsync(email, password, password);
        var todoPage = await registerPage.SubmitAndVerifySuccessAsync();
        SetCurrentPage(todoPage);
    }

    [Then("I am on the todo page")]
    public async Task OnTheTodoPage()
    {
        var todoPage = GetCurrentPage<TodoPage>();
        await todoPage.VerifyPageHeaderAsync("My tasks");
    }

    [When("I open the register page without an invitation")]
    public async Task OpenTheRegisterPageWithoutAnInvitation()
    {
        var registerPage = new RegisterPage(Page);
        await registerPage.NavigateToAsync(ServerAddress, invite: null);
        SetCurrentPage(registerPage);
    }

    [Then("I see that registration needs an invitation")]
    public async Task SeeThatRegistrationNeedsAnInvitation()
    {
        var registerPage = GetCurrentPage<RegisterPage>();
        await registerPage.VerifyInvitationNeededAsync();
    }
}
