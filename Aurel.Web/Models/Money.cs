using System.Text;

namespace Aurel.Web;

public static class Money
{
    /// <summary>Formats an amount in INR with Indian digit grouping, e.g. ₹4,82,500.</summary>
    public static string Format(decimal amount)
    {
        var whole = (long)Math.Round(amount, MidpointRounding.AwayFromZero);
        var digits = Math.Abs(whole).ToString();
        var sb = new StringBuilder();
        if (digits.Length <= 3) sb.Append(digits);
        else
        {
            var last3 = digits[^3..];
            var rest = digits[..^3];
            var groups = new List<string>();
            while (rest.Length > 2) { groups.Insert(0, rest[^2..]); rest = rest[..^2]; }
            if (rest.Length > 0) groups.Insert(0, rest);
            sb.Append(string.Join(",", groups)).Append(',').Append(last3);
        }
        return (whole < 0 ? "-₹" : "₹") + sb;
    }
}
