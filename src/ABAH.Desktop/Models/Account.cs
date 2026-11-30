namespace ABAH.Desktop.Models;

public enum AccountRole { Producer, Collector }

/// <summary>
/// Who is using the app. Either a real account (signed in or just created) or the
/// demo session, where the "Acting as" selector switches between shared roles.
/// </summary>
public sealed class Session
{
    private Session(int accountId, string displayName, AccountRole role, int collectorId, bool isDemo)
    {
        AccountId = accountId;
        DisplayName = displayName;
        Role = role;
        CollectorId = collectorId;
        IsDemo = isDemo;
    }

    /// <summary>Account row id. 0 for the demo session.</summary>
    public int AccountId { get; }
    public string DisplayName { get; }
    public AccountRole Role { get; }
    /// <summary>The collector this account acts for. 0 for producers and the demo session.</summary>
    public int CollectorId { get; }
    public bool IsDemo { get; }

    public static Session Demo() => new(0, "Demo", AccountRole.Producer, 0, isDemo: true);

    public static Session ForAccount(int accountId, string displayName, AccountRole role, int collectorId)
    {
        if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId));
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("A display name is required.", nameof(displayName));
        if ((role == AccountRole.Collector) != (collectorId > 0))
            throw new ArgumentException("Only collector accounts act for a collector.", nameof(collectorId));
        return new(accountId, displayName.Trim(), role, collectorId, isDemo: false);
    }
}
