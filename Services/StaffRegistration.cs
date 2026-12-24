using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Employee_Management_System.Services;

public sealed class StaffRegistration(PeopleStore store, IDataProtectionProvider protection)
{
    private readonly ITimeLimitedDataProtector _tokens =
        protection.CreateProtector("Northstar.StaffRegistration.v1").ToTimeLimitedDataProtector();

    public string? CreateInvitation(int employeeId)
    {
        var account = store.FindStaffForInvitation(employeeId);
        return account is null ? null : _tokens.Protect(
            JsonSerializer.Serialize(new Invitation(account.Id, employeeId, account.Email, account.PasswordSalt)),
            TimeSpan.FromHours(24));
    }

    public bool Complete(string token, string password)
    {
        try
        {
            var invitation = JsonSerializer.Deserialize<Invitation>(_tokens.Unprotect(token));
            return invitation is not null && store.CompleteStaffRegistration(invitation.AccountId,
                invitation.EmployeeId, invitation.Email, invitation.PreviousSalt, password);
        }
        catch (Exception error) when (error is CryptographicException or JsonException or FormatException)
        {
            return false;
        }
    }

    private sealed record Invitation(int AccountId, int EmployeeId, string Email, byte[] PreviousSalt);
}
