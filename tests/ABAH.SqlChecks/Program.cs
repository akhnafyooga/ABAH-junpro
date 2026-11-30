// ABAH SQL checks: runs the desktop app's exact SQL against a real PostgreSQL database.
//
// Usage: dotnet run --project tests/ABAH.SqlChecks -- "Host=127.0.0.1;Port=5432;Database=abah_test;Username=postgres;Password=..."
//
// The connection must be a superuser on a LOCAL, disposable database: the checks run
// database/supabase_setup.sql, then act as the limited abah_app role exactly like the EXE,
// and leave test rows behind. Never point this at the hosted database.

using Npgsql;

var connection = args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("ABAH_TEST_CONNECTION");
if (string.IsNullOrWhiteSpace(connection))
{
    Console.Error.WriteLine("Pass a local PostgreSQL superuser connection string, or set ABAH_TEST_CONNECTION.");
    return 2;
}
var host = new NpgsqlConnectionStringBuilder(connection).Host;
if (host is not ("localhost" or "127.0.0.1" or "::1"))
{
    Console.Error.WriteLine($"Refusing to run against '{host}'. These checks write test data; use a local database.");
    return 2;
}

await using var admin = NpgsqlDataSource.Create(connection);
var results = new List<(string Section, string Name, bool Ok, string Detail)>();
var gaps = new List<(string Name, string Detail)>();
string section = "";
void Section(string name) { section = name; Console.WriteLine($"\n== {name}"); }
void Check(string name, bool ok, string detail = "")
{
    results.Add((section, name, ok, detail));
    Console.WriteLine($"  [{(ok ? "PASS" : "FAIL")}] {name}{(detail.Length > 0 ? "  (" + detail + ")" : "")}");
}
void Gap(string name, string detail) { gaps.Add((name, detail)); Console.WriteLine($"  [GAP ] {name}  ({detail})"); }

// ---------------------------------------------------------------- setup

var script = await File.ReadAllTextAsync(FindRepoFile("database/supabase_setup.sql"));
await using (var c = admin.CreateCommand(script)) await c.ExecuteNonQueryAsync();
await using (var c = admin.CreateCommand(script)) await c.ExecuteNonQueryAsync(); // must be safe to re-run

// Every app statement runs as abah_app, the same limited role the release EXE logs in with.
async Task<NpgsqlConnection> AppConnection()
{
    var conn = await admin.OpenConnectionAsync();
    await using var c = new NpgsqlCommand("SET ROLE abah_app", conn);
    await c.ExecuteNonQueryAsync();
    return conn;
}
await using var app = await AppConnection();

NpgsqlCommand Cmd(NpgsqlConnection conn, string sql, object[] v)
{
    var c = new NpgsqlCommand(sql, conn);
    for (int i = 0; i < v.Length; i++) c.Parameters.AddWithValue($"p{i}", v[i]);
    return c;
}
async Task<int> Exec(string sql, params object[] v) { await using var c = Cmd(app, sql, v); return await c.ExecuteNonQueryAsync(); }
async Task<int> ExecOn(NpgsqlConnection conn, string sql, params object[] v) { await using var c = Cmd(conn, sql, v); return await c.ExecuteNonQueryAsync(); }
async Task<object> Scalar(string sql, params object[] v) { await using var c = Cmd(app, sql, v); return await c.ExecuteScalarAsync(); }
async Task<object> AdminScalar(string sql, params object[] v) { await using var c = admin.CreateCommand(sql); for (int i = 0; i < v.Length; i++) c.Parameters.AddWithValue($"p{i}", v[i]); return await c.ExecuteScalarAsync(); }
async Task<string> Error(Func<Task> f) { try { await f(); return null; } catch (PostgresException e) { return e.SqlState; } }

// ---------------------------------------------------------------- the app's SQL (copied from MainWindow.xaml.cs)

const string Publish = """
    INSERT INTO waste_listings(material_type,estimated_weight_kg,pickup_area,mode,pickup_instructions,producer_id)
    VALUES (@p0,@p1,@p2,@p3,@p4,NULLIF(@p5,0))
    """;
const string Offer = """
    INSERT INTO workflow_offers(listing_id,collector_id,rate,fee,scheduled_at)
    SELECT listing_id,@p1,@p2,@p3,@p4 FROM waste_listings
    WHERE listing_id=@p0 AND NOT reserved AND @p3 <= estimated_weight_kg * @p2
    """;
const string Accept = """
    WITH reserved_listing AS (
        UPDATE waste_listings l SET reserved=true FROM workflow_offers o
        WHERE o.id=@p0 AND o.listing_id=l.listing_id AND NOT l.reserved
          AND o.status='Pending' AND o.scheduled_at > now() AND coalesce(l.producer_id,0)=@p1
        RETURNING l.listing_id
    )
    UPDATE workflow_offers o SET status='Scheduled' FROM reserved_listing r
    WHERE o.id=@p0 AND o.listing_id=r.listing_id
    """;
const string Collect = "UPDATE workflow_offers SET status='Collected' WHERE id=@p0 AND collector_id=@p1 AND status='Scheduled'";
const string Weigh = """
    UPDATE workflow_offers SET status='Review',actual_kg=@p2,evidence=@p3
    WHERE id=@p0 AND collector_id=@p1 AND status IN ('Collected','Correction')
      AND @p2 * rate >= fee
    """;
const string Confirm = """
    UPDATE workflow_offers o SET
        status=CASE WHEN l.mode='Donation' THEN 'Completed' ELSE 'Verified' END,
        completed_at=CASE WHEN l.mode='Donation' THEN now() END
    FROM waste_listings l
    WHERE o.id=@p0 AND l.listing_id=o.listing_id AND o.status='Review' AND coalesce(l.producer_id,0)=@p1
    """;
const string Correct = """
    UPDATE workflow_offers SET status='Correction',correction=@p1
    WHERE id=@p0 AND status='Review' AND listing_id IN
        (SELECT listing_id FROM waste_listings WHERE coalesce(producer_id,0)=@p2)
    """;
const string Record = "UPDATE workflow_offers SET status='Recorded',payment_reference=@p2 WHERE id=@p0 AND collector_id=@p1 AND status='Verified'";
const string Ack = """
    UPDATE workflow_offers SET status='Completed',completed_at=now()
    WHERE id=@p0 AND status='Recorded' AND listing_id IN
        (SELECT listing_id FROM waste_listings WHERE coalesce(producer_id,0)=@p1)
    """;
const string Scope = "(@p0=0 OR o.collector_id=@p0) AND (@p1<0 OR coalesce(l.producer_id,0)=@p1)";
string Workflow(string filter) => $"""
    SELECT o.id, o.status, CASE WHEN o.status <> 'Pending' THEN l.pickup_instructions END AS instructions
    FROM workflow_offers o JOIN waste_listings l ON l.listing_id=o.listing_id
    JOIN collectors c ON c.collector_id=o.collector_id
    WHERE ({filter}) AND {Scope} ORDER BY o.scheduled_at, o.id DESC
    """;
const string Listings = """
    SELECT count(*) FROM waste_listings
    WHERE NOT reserved AND (@p0<0 OR coalesce(producer_id,0)=@p0)
    """;

byte[] photo = [137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 0];
var tomorrow = DateTime.UtcNow.AddDays(1);
const int DemoProducer = 0, AnyProducer = -1;
string tag = DateTime.UtcNow.ToString("HHmmss");
int melati = (int)await Scalar("SELECT collector_id FROM collectors WHERE demo_key='melati'");
int other = (int)await AdminScalar("INSERT INTO collectors(demo_key,name) VALUES ('test_other','Other Test Bank') ON CONFLICT (demo_key) DO UPDATE SET name=excluded.name RETURNING collector_id");

async Task<int> NewListing(string material, decimal kg, string mode, int owner = DemoProducer)
{
    await Exec(Publish, $"{material} {tag}", kg, "Bandung", mode, "West gate of the library", owner);
    return (int)await Scalar("SELECT max(listing_id) FROM waste_listings");
}
async Task<int> NewOffer(int listing, int collector, decimal rate, decimal fee)
    => await Exec(Offer, listing, collector, rate, fee, tomorrow) == 0 ? 0 : (int)await Scalar("SELECT max(id) FROM workflow_offers");
async Task<string> Status(int id) => (string)await Scalar("SELECT status FROM workflow_offers WHERE id=@p0", id);

// ---------------------------------------------------------------- workflow

Section("Workflow SQL");
int L = await NewListing("Kardus Bekas", 12.50m, "Trade");
int O = await NewOffer(L, melati, 4000, 5000);
Check("offer saved", O > 0);
Check("estimated payout is Rp 45,000", (decimal)await Scalar("SELECT round(l.estimated_weight_kg*o.rate-o.fee,2) FROM workflow_offers o JOIN waste_listings l USING(listing_id) WHERE o.id=@p0", O) == 45000m);
Check("pickup instructions hidden while the offer is Pending", await FirstInstructions(O) is null);
Check("producer accepts", await Exec(Accept, O, DemoProducer) == 1);
Check("accepting twice changes nothing", await Exec(Accept, O, DemoProducer) == 0);
Check("pickup instructions visible after acceptance", await FirstInstructions(O) is string);
Check("another collector cannot mark it collected", await Exec(Collect, O, other) == 0);
Check("collector marks it collected", await Exec(Collect, O, melati) == 1);
Check("collector submits 12.20 kg with a photo", await Exec(Weigh, O, melati, 12.20m, photo) == 1);
Check("measured payout is Rp 43,800", (decimal)await Scalar("SELECT round(actual_kg*rate-fee,2) FROM workflow_offers WHERE id=@p0", O) == 43800m);
Check("producer confirms the weight", await Exec(Confirm, O, DemoProducer) == 1);
Check("collector records payment TEST-001", await Exec(Record, O, melati, "TEST-001") == 1);
Check("producer acknowledges receipt", await Exec(Ack, O, DemoProducer) == 1);
Check("pickup is Completed", await Status(O) == "Completed");

int LD = await NewListing("PET bottles", 5m, "Donation");
int OD = await NewOffer(LD, melati, 0, 0);
await Exec(Accept, OD, DemoProducer); await Exec(Collect, OD, melati); await Exec(Weigh, OD, melati, 4.8m, photo);
Check("donation completes when the weight is confirmed", await Exec(Confirm, OD, DemoProducer) == 1 && await Status(OD) == "Completed");

int LC = await NewListing("Office paper", 10m, "Trade");
int OC = await NewOffer(LC, melati, 1000, 0);
await Exec(Accept, OC, DemoProducer); await Exec(Collect, OC, melati); await Exec(Weigh, OC, melati, 10m, photo);
Check("producer requests a correction with a reason", await Exec(Correct, OC, "Scale display is unreadable", DemoProducer) == 1 && await Status(OC) == "Correction");
await Exec(Weigh, OC, melati, 9.6m, photo);
Check("corrected weight is used for the payout", (decimal)await Scalar("SELECT actual_kg FROM workflow_offers WHERE id=@p0", OC) == 9.6m);

int LX = await NewListing("Cardboard race", 8m, "Trade");
int A1 = await NewOffer(LX, melati, 2000, 0), A2 = await NewOffer(LX, other, 2500, 0);
await using (var c1 = await AppConnection())
await using (var c2 = await AppConnection())
{
    var accepted = await Task.WhenAll(ExecOn(c1, Accept, A1, DemoProducer), ExecOn(c2, Accept, A2, DemoProducer));
    Check("two accepts at the same moment schedule exactly one pickup", accepted.Sum() == 1, $"rows {string.Join(",", accepted)}");
}
Check("a fee above the estimated value is refused", await NewOffer(await NewListing("Cans", 2m, "Trade"), melati, 1000, 5000) == 0);
int LW = await NewListing("Glass", 5m, "Trade"); int OW = await NewOffer(LW, melati, 1000, 4000);
await Exec(Accept, OW, DemoProducer); await Exec(Collect, OW, melati);
Check("a weight that would make the payout negative is refused", await Exec(Weigh, OW, melati, 2m, photo) == 0);

foreach (var (who, owner) in new[] { (DemoProducer, DemoProducer), (melati, AnyProducer) })
{
    var err = await Error(async () => { await using var c = Cmd(app, Workflow("o.status <> 'Pending' OR NOT l.reserved"), [who, owner]); await using var r = await c.ExecuteReaderAsync(); while (await r.ReadAsync()) { } });
    Check($"Activity query runs as {(who == 0 ? "the producer" : "Melati")}", err is null, err ?? "");
}

// ---------------------------------------------------------------- permissions of the app login

Section("abah_app permissions");
Check("cannot delete rows", await Error(() => Exec("DELETE FROM workflow_offers WHERE id=@p0", O)) == "42501");
Check("cannot drop a table", await Error(() => Exec("DROP TABLE collectors")) is "42501" or "42P01");
Check("cannot add a collector directly", await Error(() => Exec("INSERT INTO collectors(name) VALUES ('Fake')")) == "42501");
Check("cannot read the accounts table", await Error(() => Scalar("SELECT count(*) FROM accounts")) == "42501");

// ---------------------------------------------------------------- accounts

Section("Accounts");
string u = $"rina{tag}", bank = $"bank{tag}";
async Task<(int Id, string Role, object Collector)> SignUp(string user, string name, string role, byte[] salt, byte[] hash)
{
    await using var c = Cmd(app, "SELECT account_id, role, collector_id FROM abah_sign_up(@p0,@p1,@p2,@p3,@p4)", [user, name, role, salt, hash]);
    await using var r = await c.ExecuteReaderAsync();
    return await r.ReadAsync() ? (r.GetInt32(0), r.GetString(1), r.GetValue(2)) : (0, null, null);
}
var rina = await SignUp(u, "Rina", "Producer", [1], [0xAA]);
Check("producer signs up", rina.Id > 0 && rina.Role == "Producer" && rina.Collector is DBNull);
var sari = await SignUp(bank, "Bank Sampah Sari", "Collector", [2], [0xBB]);
Check("collector sign-up creates its own collector record", sari.Id > 0 && sari.Collector is int);
Check("duplicate username is refused, ignoring capitals", await Error(() => SignUp(u.ToUpperInvariant(), "Other", "Producer", [3], [0xCC])) == "23505");
Check("invalid username is refused", await Error(() => SignUp("a b", "X", "Producer", [3], [0xCC])) == "23514");
Check("unknown role is refused", await Error(() => SignUp($"admin{tag}", "X", "Admin", [3], [0xCC])) == "23514");
Check("salt is returned for a known user, regardless of spaces and capitals", await Scalar("SELECT abah_password_salt(@p0)", $" {u.ToUpperInvariant()} ") is byte[] { Length: 1 } s && s[0] == 1);
Check("salt is empty for an unknown user", await Scalar("SELECT abah_password_salt(@p0)", $"nobody{tag}") is DBNull);
Check("sign-in with the right hash returns the account", (long)await Scalar("SELECT count(*) FROM abah_sign_in(@p0,@p1)", u, new byte[] { 0xAA }) == 1);
Check("sign-in with a wrong hash returns nothing", (long)await Scalar("SELECT count(*) FROM abah_sign_in(@p0,@p1)", u, new byte[] { 0xAB }) == 0);
int RL = await NewListing("Rina cans", 3m, "Trade", rina.Id);
Check("a listing is saved with its owner", (int)await Scalar("SELECT producer_id FROM waste_listings WHERE listing_id=@p0", RL) == rina.Id);
Check("the owner sees only their own listings", (long)await Scalar(Listings, rina.Id) == 1);
int RO = await NewOffer(RL, melati, 1000, 0);
Check("another producer cannot accept the owner's offer", await Exec(Accept, RO, DemoProducer) == 0 && await Exec(Accept, RO, rina.Id) == 1);

// ---------------------------------------------------------------- known gaps (not built yet, see README)

Section("Known gaps, reported but not counted");
Gap("no cancel or decline state", (long)await AdminScalar("SELECT count(*) FROM pg_constraint WHERE pg_get_constraintdef(oid) ILIKE '%Cancel%'") > 0 ? "now exists" : "a stalled pickup keeps its listing reserved");
Gap("losing offers stay Pending", $"{await Scalar("SELECT count(*) FROM workflow_offers WHERE listing_id=@p0 AND status='Pending'", LX)} left after the race");
Gap("correction history is not kept", "the corrected weight replaces the first one");
int OJ = await NewOffer(await NewListing("Jump probe", 1m, "Trade"), melati, 1000, 0);
var jump = await Error(() => Exec("UPDATE workflow_offers SET status='Completed' WHERE id=@p0 AND status='Pending'", OJ));
Gap("the database does not enforce state order", jump is null && await Status(OJ) == "Completed" ? "the app login can jump Pending to Completed" : "jump refused");
var edit = await Error(() => Exec("UPDATE workflow_offers SET payment_reference='EDITED' WHERE id=@p0", O));
Gap("a completed receipt can still be edited by the app login", edit is null ? "edit accepted" : "edit refused");

// ---------------------------------------------------------------- summary

Console.WriteLine();
foreach (var g in results.GroupBy(r => r.Section))
    Console.WriteLine($"{g.Key}: {g.Count(r => r.Ok)} / {g.Count()} pass");
int failed = results.Count(r => !r.Ok);
Console.WriteLine($"Total: {results.Count - failed} / {results.Count} pass, {gaps.Count} known gaps listed");
return failed == 0 ? 0 : 1;

async Task<object> FirstInstructions(int id)
{
    await using var c = Cmd(app, Workflow("o.id=" + id), [DemoProducer, DemoProducer]);
    await using var r = await c.ExecuteReaderAsync();
    return await r.ReadAsync() ? r.GetValue(2) is DBNull ? null : r.GetValue(2) : "missing";
}

static string FindRepoFile(string relative)
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
    {
        var path = Path.Combine(dir.FullName, relative);
        if (File.Exists(path)) return path;
    }
    throw new FileNotFoundException($"Could not find {relative} above {AppContext.BaseDirectory}.");
}
