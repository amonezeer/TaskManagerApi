using System.Security.Claims;

namespace TaskManagerApi.Services;

// небольшой хелпер, чтобы не копипастить в каждом контроллере
public static class UserHelper
{
    public static int GetUserId(ClaimsPrincipal user)
    {
        var val = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId not found in token");

        return int.Parse(val);
    }
}
