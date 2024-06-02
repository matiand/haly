using Haly.WebApp.Models;

namespace Haly.WebApp.Features.CurrentUser.TokenManagement;

public interface ICurrentUserStore
{
    PrivateUser? User { get; }
    string? Token { get; }
    bool IsEmpty { get; }
    Task Update(string token);
}
