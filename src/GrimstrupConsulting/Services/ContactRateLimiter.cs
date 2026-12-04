using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Options;

namespace GrimstrupConsulting.Services;

/// <summary>
/// Limits contact form submissions per IP address. After the first submission the visitor must
/// wait one minute; the wait doubles with every further submission (1, 2, 4, 8... minutes).
/// The count resets 24 hours after the visitor's first submission.
/// On top of that, a site-wide cap (Contact:DailyLimit) stops sending once that many enquiries
/// have been sent by all visitors combined in the last 24 hours.
/// State is held in memory, so it also resets when the site restarts.
/// </summary>
public class ContactRateLimiter(IOptions<ContactOptions> options)
{
    private static readonly TimeSpan InitialDelay = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan Window = TimeSpan.FromHours(24);

    private sealed class Entry
    {
        public DateTimeOffset WindowStart;
        public DateTimeOffset Last;
        public DateTimeOffset PreviousLast;
        public int Count;
    }

    private readonly Dictionary<string, Entry> _entries = [];
    private readonly List<DateTimeOffset> _sent = [];
    private readonly Lock _gate = new();

    /// <summary>Time the visitor must still wait, or zero if they may submit now.</summary>
    public TimeSpan GetRemaining(IPAddress? address)
    {
        var now = DateTimeOffset.UtcNow;
        lock (_gate)
        {
            return _entries.TryGetValue(Key(address), out var entry) ? Remaining(entry, now) : TimeSpan.Zero;
        }
    }

    /// <summary>True when the site-wide daily cap has been reached and nothing more may be sent.</summary>
    public bool IsDailyCapReached()
    {
        var now = DateTimeOffset.UtcNow;
        lock (_gate)
        {
            return CapReached(now);
        }
    }

    /// <summary>
    /// Records a submission if the visitor is allowed to make one. Returns false if they are not:
    /// either the site-wide daily cap is reached, or they must still wait for the time given.
    /// </summary>
    public bool TryBegin(IPAddress? address, out TimeSpan remaining, out bool dailyCapReached)
    {
        var now = DateTimeOffset.UtcNow;
        var key = Key(address);
        lock (_gate)
        {
            Prune(now);

            dailyCapReached = CapReached(now);
            if (dailyCapReached)
            {
                remaining = TimeSpan.Zero;
                return false;
            }

            if (!_entries.TryGetValue(key, out var entry))
            {
                entry = new Entry { WindowStart = now };
                _entries[key] = entry;
            }

            remaining = Remaining(entry, now);
            if (remaining > TimeSpan.Zero)
            {
                return false;
            }

            entry.PreviousLast = entry.Last;
            entry.Last = now;
            entry.Count++;
            _sent.Add(now);
            return true;
        }
    }

    /// <summary>Undoes the last recorded submission, for when the email could not be sent.</summary>
    public void Cancel(IPAddress? address)
    {
        lock (_gate)
        {
            if (_entries.TryGetValue(Key(address), out var entry) && entry.Count > 0)
            {
                entry.Count--;
                entry.Last = entry.PreviousLast;
                if (_sent.Count > 0)
                {
                    _sent.RemoveAt(_sent.Count - 1);
                }
            }
        }
    }

    private static TimeSpan Remaining(Entry entry, DateTimeOffset now)
    {
        if (entry.Count == 0 || now >= entry.WindowStart + Window)
        {
            return TimeSpan.Zero;
        }

        // 1 minute after the first submission, doubling each time. Capped so it cannot overflow;
        // anything beyond the 24-hour window is cut short by the reset.
        var delay = InitialDelay * Math.Pow(2, Math.Min(entry.Count - 1, 16));
        var until = entry.Last + delay;
        var reset = entry.WindowStart + Window;
        if (until > reset)
        {
            until = reset;
        }

        return until > now ? until - now : TimeSpan.Zero;
    }

    private bool CapReached(DateTimeOffset now)
    {
        var limit = options.Value.DailyLimit;
        _sent.RemoveAll(sent => now >= sent + Window);
        return limit > 0 && _sent.Count >= limit;
    }

    private void Prune(DateTimeOffset now)
    {
        foreach (var key in _entries.Where(e => now >= e.Value.WindowStart + Window).Select(e => e.Key).ToList())
        {
            _entries.Remove(key);
        }
    }

    private static string Key(IPAddress? address)
    {
        if (address is null)
        {
            return "unknown";
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        // An IPv6 customer is normally given a whole /64 block, so treat the block as one visitor.
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var bytes = address.GetAddressBytes();
            Array.Clear(bytes, 8, 8);
            return new IPAddress(bytes).ToString();
        }

        return address.ToString();
    }

    /// <summary>Formats a wait for display, rounded up, e.g. "45 seconds" or "1 hour 4 minutes".</summary>
    public static string Describe(TimeSpan remaining)
    {
        static string Unit(int value, string name) => $"{value} {name}{(value == 1 ? "" : "s")}";

        var seconds = (int)Math.Ceiling(remaining.TotalSeconds);
        if (seconds < 60)
        {
            return Unit(Math.Max(seconds, 1), "second");
        }

        var minutes = (int)Math.Ceiling(remaining.TotalMinutes);
        if (minutes < 60)
        {
            return Unit(minutes, "minute");
        }

        var hours = minutes / 60;
        minutes %= 60;
        return minutes == 0 ? Unit(hours, "hour") : $"{Unit(hours, "hour")} {Unit(minutes, "minute")}";
    }
}
