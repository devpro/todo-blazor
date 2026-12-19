using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public class TodoPage(IPage page) : PageBase(page)
{
    // base

    protected override string WebPageTitle => "My tasks";

    // locators

    private ILocator NewInput => Page.GetByTestId("new-input");

    private ILocator AddButton => Page.GetByTestId("add-button");

    private ILocator LoadingSpinner => Page.GetByTestId("loading-message");

    private ILocator GetRowWithText(string title) => Page.GetByRole(AriaRole.Listitem)
        .Filter(new LocatorFilterOptions { HasText = title });

    private ILocator GetEditButton(string testId) => Page.GetByTestId(testId)
        .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Edit" });

    private ILocator GetTextbox(string testId) => Page.GetByTestId(testId)
        .GetByRole(AriaRole.Textbox);

    private ILocator GetCheckbox(string testId) => Page.GetByTestId(testId)
        .GetByRole(AriaRole.Checkbox);

    private ILocator GetDeleteButton(string testId) => Page.GetByTestId(testId)
        .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Delete" });

    private ILocator UndoToast => Page.GetByTestId("undo-toast");

    private ILocator UndoButton => UndoToast.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Undo" });

    private ILocator ErrorMessage => Page.GetByRole(AriaRole.Alert);

    private ILocator RetryButton => ErrorMessage.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Try again" });

    private ILocator EmptyMessage => Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "No tasks yet" });

    private ILocator CompletedButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Completed" });

    private ILocator GetFilterButton(string name) => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = true });

    // actions

    public override async Task WaitForReadyAsync()
    {
        await base.WaitForReadyAsync();
        await Assertions.Expect(LoadingSpinner).ToBeHiddenAsync();
        await Assertions.Expect(NewInput).ToBeEnabledAsync();
    }

    public async Task AddItemAsync(string title, bool pressEnter = false)
    {
        await Assertions.Expect(NewInput).ToBeEnabledAsync();
        await NewInput.FillAsync(title);

        if (pressEnter)
        {
            await NewInput.PressAsync("Enter");
        }
        else
        {
            await AddButton.ClickAsync();
        }

        await Assertions.Expect(GetRowWithText(title)).ToBeVisibleAsync();
        await Assertions.Expect(NewInput).ToBeFocusedAsync();
        await Assertions.Expect(NewInput).ToHaveValueAsync("");
    }

    public async Task SubmitItemAsync(string title)
    {
        await NewInput.FillAsync(title);
        await NewInput.PressAsync("Enter");
    }

    public async Task ClickCheckboxAsync(string title)
    {
        await GetCheckbox(await GetRowTestId(title)).ClickAsync();
    }

    public async Task VerifyNotDoneAsync(string title)
    {
        await Assertions.Expect(GetCheckbox(await GetRowTestId(title))).Not.ToBeCheckedAsync();
    }

    public async Task CompleteAsync(string title)
    {
        var rowTestId = await GetRowTestId(title);
        await GetCheckbox(rowTestId).CheckAsync();
        await Assertions.Expect(Page.GetByTestId(rowTestId)).ToBeHiddenAsync();
    }

    public async Task OpenCompletedAsync(string title)
    {
        await CompletedButton.ClickAsync();
        await Assertions.Expect(GetCheckbox(await GetRowTestId(title))).ToBeCheckedAsync();
    }

    public async Task FilterAsync(string name)
    {
        await GetFilterButton(name).ClickAsync();
        await Assertions.Expect(GetFilterButton(name)).ToHaveAttributeAsync("aria-pressed", "true");
    }

    public async Task VerifyTitlesAsync(params string[] titles)
    {
        await Assertions.Expect(Page.GetByRole(AriaRole.Listitem)).ToHaveTextAsync(titles);
    }

    public async Task<string> StartEditAsync(string title)
    {
        var rowTestId = await GetRowTestId(title);
        await GetEditButton(rowTestId).ClickAsync();
        await Assertions.Expect(GetTextbox(rowTestId)).ToBeVisibleAsync();
        return rowTestId;
    }

    public async Task<string> SubmitEditAsync(string title, string newTitle)
    {
        var rowTestId = await StartEditAsync(title);
        await GetTextbox(rowTestId).FillAsync(newTitle);
        await GetTextbox(rowTestId).PressAsync("Enter");
        return rowTestId;
    }

    public async Task SaveEditAsync(string title, string newTitle)
    {
        var rowTestId = await SubmitEditAsync(title, newTitle);

        await Assertions.Expect(Page.GetByTestId(rowTestId)).ToContainTextAsync(newTitle);
    }

    public async Task CancelEditAsync(string title)
    {
        var rowTestId = await StartEditAsync(title);
        await GetTextbox(rowTestId).FillAsync("discarded");
        await GetTextbox(rowTestId).PressAsync("Escape");
        await Assertions.Expect(GetTextbox(rowTestId)).ToBeHiddenAsync();
    }

    public async Task ClickDeleteAsync(string title)
    {
        await GetDeleteButton(await GetRowTestId(title)).ClickAsync();
    }

    public async Task DeleteAsync(string title)
    {
        await ClickDeleteAsync(title);

        await Assertions.Expect(GetRowWithText(title)).ToBeHiddenAsync();
        await Assertions.Expect(UndoToast).ToContainTextAsync(title);
    }

    public async Task VerifyUndoExpiresAsync()
    {
        // waits longer than the six seconds the message stays
        await Assertions.Expect(UndoToast).ToBeHiddenAsync(new LocatorAssertionsToBeHiddenOptions { Timeout = 12_000 });
    }

    public async Task VerifyErrorAsync(string message)
    {
        await Assertions.Expect(ErrorMessage).ToContainTextAsync(message);
    }

    public async Task VerifyNotShownAsEmptyAsync()
    {
        await Assertions.Expect(EmptyMessage).ToBeHiddenAsync();
    }

    public async Task RetryAsync()
    {
        await RetryButton.ClickAsync();
        await Assertions.Expect(ErrorMessage).ToBeHiddenAsync();
    }

    public async Task UndoDeleteAsync(string title)
    {
        await UndoButton.ClickAsync();
        await Assertions.Expect(GetRowWithText(title)).ToBeVisibleAsync();
        await Assertions.Expect(UndoToast).ToBeHiddenAsync();
    }

    public async Task<bool> HasTodoAsync(string title)
    {
        return await GetRowWithText(title).IsVisibleAsync();
    }

    private async Task<string> GetRowTestId(string title)
    {
        var row = GetRowWithText(title);
        await Assertions.Expect(row).ToBeVisibleAsync();
        return await row.GetAttributeAsync("data-testid") ??
               throw new InvalidDataException($"data test id is undefined for {title}");
    }
}
