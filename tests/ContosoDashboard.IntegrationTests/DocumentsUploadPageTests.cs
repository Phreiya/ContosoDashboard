using Bunit;
using Xunit;
using Microsoft.AspNetCore.Components;
using ContosoDashboard.Shared;

namespace ContosoDashboard.IntegrationTests;

public class DocumentsUploadPageTests
{
    [Fact]
    public void TestProjectCanUseBUnit()
    {
        using var context = new TestContext();
        Assert.NotNull(context);
    }

    [Fact]
    public void DocumentUploadFormPropagatesRequiredFieldsAndDescription()
    {
        using var context = new TestContext();
        var title = string.Empty;
        var category = string.Empty;
        string? description = null;

        var component = context.RenderComponent<DocumentUploadForm>(parameters => parameters
            .Add(p => p.TitleChanged, EventCallback.Factory.Create<string>(this, value => title = value))
            .Add(p => p.CategoryChanged, EventCallback.Factory.Create<string>(this, value => category = value))
            .Add(p => p.DescriptionChanged, EventCallback.Factory.Create<string?>(this, value => description = value)));

        component.Find("#documentTitle").Input("Test.pdf");
        component.Find("#documentCategory").Input("Project Documents");
        component.Find("#documentDescription").Input("Test document");

        Assert.Equal("Test.pdf", title);
        Assert.Equal("Project Documents", category);
        Assert.Equal("Test document", description);
    }

    [Fact]
    public void DocumentTagEditorPropagatesTags()
    {
        using var context = new TestContext();
        var tags = string.Empty;

        var component = context.RenderComponent<DocumentTagEditor>(parameters => parameters
            .Add(p => p.TagsTextChanged, EventCallback.Factory.Create<string>(this, value => tags = value)));

        component.Find("#documentTags").Input("test, pdf");

        Assert.Equal("test, pdf", tags);
    }
}
