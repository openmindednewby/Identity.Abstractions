using Identity.Abstractions.Abstractions;
using Identity.Abstractions.Models;
using Shouldly;
using Xunit;

namespace Identity.Abstractions.Tests.Abstractions;

public sealed class UserManagementServiceDefaultsTests
{
    [Fact]
    public async Task SendSetPasswordEmailAsync_WithoutOverride_ThrowsNotSupported()
    {
        IUserManagementService service = new ProviderWithoutSetPasswordEmail();

        var act = () => service.SendSetPasswordEmailAsync("u-1");

        var ex = await Should.ThrowAsync<NotSupportedException>(act);
        ex.Message.ShouldContain(nameof(ProviderWithoutSetPasswordEmail));
    }

    private sealed class ProviderWithoutSetPasswordEmail : IUserManagementService
    {
        public Task<List<UserListItem>> GetUsersAsync(Guid? tenantId = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<UserListItem?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<string> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> SetUserEnabledAsync(string userId, bool enabled, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> DeleteUserAsync(string userId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> UpdatePasswordAsync(string userId, string newPassword, bool temporary = false, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> AssignRolesAsync(string userId, List<string> roles, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> RemoveRolesAsync(string userId, List<string> roles, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> UpdateUserProfileAsync(string userId, string? firstName, string? lastName, string? email, string? phoneNumber, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<List<UserSession>> GetUserSessionsAsync(string userId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> RevokeSessionAsync(string userId, string sessionId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
