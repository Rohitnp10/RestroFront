using System.Text.Json;
using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestaurantManagementSystem.Web.Helpers;

public static class SessionHelper
{
    public static void SetUserSession(
        IHttpContextAccessor accessor,
        AuthResponseDto user)
    {
        var session = accessor.HttpContext!.Session;

        session.SetString( "AccessToken", user.AccessToken);

        session.SetString( "RefreshToken",user.RefreshToken);

        session.SetString( "SessionId",user.SessionId);

        session.SetString( "UserId",user.UserId);

        session.SetString( "Email", user.Email);

        session.SetInt32( "BranchId",user.BranchId);

        session.SetString( "Role", user.Role);

        session.SetString( "FullName",  $"{user.FirstName} {user.LastName}");


    }

    //Storing SystemMenus in session as JSON string
    public static void SetSystemMenuSession<T>(IHttpContextAccessor accessor,T data)
    {
        var session = accessor.HttpContext!.Session;

        var json = JsonSerializer.Serialize(data);

        session.SetString("SystemMenus", json);
    }

    //Retrieving SystemMenus from session and deserializing it back to the original type
    public static T? GetSystemMenuSession<T>( IHttpContextAccessor accessor)
    {
        var session = accessor.HttpContext!.Session;

        var json = session.GetString("SystemMenus");

        if (string.IsNullOrEmpty(json))
            return default;

        return JsonSerializer.Deserialize<T>(json);
    }


    //Storing SystemSubMenus in session as JSON string
    public static void SetSystemSubMenuSession<T>(IHttpContextAccessor accessor, T data)
    {
        var session = accessor.HttpContext!.Session;

        var json = JsonSerializer.Serialize(data);

        session.SetString("SystemSubMenus", json);
    }

    //Retrieving SystemSubMenus from session and deserializing it back to the original type
    public static T? GetSystemSubMenuSession<T>(IHttpContextAccessor accessor)
    {
        var session = accessor.HttpContext!.Session;

        var json = session.GetString("SystemSubMenus");

        if (string.IsNullOrEmpty(json))
            return default;

        return JsonSerializer.Deserialize<T>(json);
    }


    public static string? GetUserId(IHttpContextAccessor accessor)
    {
        return accessor.HttpContext?.Session.GetString("UserId");
    }

    public static int GetBranchId(
      IHttpContextAccessor accessor)
    {
        var branchId = accessor.HttpContext?
            .Session.GetInt32("BranchId");

        return branchId ?? 0;
    }

    public static string? GetEmail(
        IHttpContextAccessor accessor)
    {
        return accessor.HttpContext?
            .Session.GetString("Email");
    }

    public static string? GetFullName(
        IHttpContextAccessor accessor)
    {
        return accessor.HttpContext?
            .Session.GetString("FullName");
    }

    public static List<string> GetRoles(
        IHttpContextAccessor accessor)
    {
        var roles =
            accessor.HttpContext?
            .Session.GetString("Roles");

        if (string.IsNullOrWhiteSpace(roles))
            return new List<string>();

        return JsonSerializer.Deserialize<List<string>>(roles)!
               ?? new List<string>();
    }

    public static bool IsAdmin(
        IHttpContextAccessor accessor)
    {
        return GetRoles(accessor)
            .Contains("Admin");
    }

    public static void ClearSession(
        IHttpContextAccessor accessor)
    {
        accessor.HttpContext?.Session.Clear();
    }
}