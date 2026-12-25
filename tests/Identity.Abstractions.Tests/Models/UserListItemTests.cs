using Identity.Abstractions.Models;
using Shouldly;
using Xunit;

namespace Identity.Abstractions.Tests.Models;

public sealed class UserListItemTests
{
    [Fact]
    public void RequiredActions_WithoutProviderValue_IsEmpty()
    {
        var item = new UserListItem { Id = "u-1" };

        var actions = item.RequiredActions;

        actions.ShouldBeEmpty();
    }
}
