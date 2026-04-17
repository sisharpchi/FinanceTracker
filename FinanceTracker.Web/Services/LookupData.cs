namespace FinanceTracker.Web.Services;

public static class LookupData
{
    public static IReadOnlyList<OptionItem> AccountTypes { get; } =
    [
        new(1, "Cash"),
        new(2, "Bank"),
        new(3, "Credit Card"),
        new(4, "Loan"),
        new(5, "Investment")
    ];

    public static IReadOnlyList<OptionItem> TransactionTypes { get; } =
    [
        new(1, "Income"),
        new(2, "Expense"),
        new(3, "Transfer"),
        new(4, "Adjustment")
    ];

    public static IReadOnlyList<OptionItem> BudgetIntervals { get; } =
    [
        new(1, "Monthly"),
        new(2, "Quarterly"),
        new(3, "Yearly")
    ];

    public static IReadOnlyList<OptionItem> RecurringIntervals { get; } =
    [
        new(1, "Daily"),
        new(2, "Weekly"),
        new(3, "Monthly"),
        new(4, "Yearly")
    ];

    public static IReadOnlyList<OptionItem> WorkspaceRoles { get; } =
    [
        new(1, "Owner"),
        new(2, "Admin"),
        new(3, "Member")
    ];

    public static string NameFor(IReadOnlyList<OptionItem> source, int value)
        => source.FirstOrDefault(x => x.Value == value)?.Label ?? value.ToString();
}

public sealed record OptionItem(int Value, string Label);
