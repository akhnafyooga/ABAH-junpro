using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using Npgsql;

namespace ABAH.Desktop;

public partial class MainWindow : Window
{
    private readonly Models.Session _session;
    private int _page = 1;
    private int _collector;
    /// <summary>Producer account whose listings are shown: 0 = the shared demo producer, -1 = any (collector view).</summary>
    private int ListingOwner => IsProducer ? _session.AccountId : -1;
    private bool _loadingRoles;
    private int? _focusId;
    private int _render;
    private sealed record DemoRole(int Id, string Name)
    {
        public override string ToString() => Name; // accessible name for screen readers and UI Automation
    }
    private enum Tone { Info, Success, Warning, Error }

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static readonly string[] PageNames =
        ["Home", "Listings", "Activity", "Impact", "Settings"];

    private int _activityTab; // 0 = Needs me, 1 = Waiting on others, 2 = Completed
    private int _activityNeedsCount;

    // ---------------------------------------------------------------- SQL (unchanged workflow rules)

    // @p0 = collector (0 = producer view), @p1 = owning producer (0 = demo producer, -1 = any).
    private const string Scope = "(@p0=0 OR o.collector_id=@p0) AND (@p1<0 OR coalesce(l.producer_id,0)=@p1)";

    private const string StatsSql = $"""
        SELECT (SELECT count(*) FROM waste_listings WHERE NOT reserved AND (@p1<0 OR coalesce(producer_id,0)=@p1)) AS "Available listings",
        count(*) FILTER (WHERE o.status='Pending') AS "Pending offers",
        count(*) FILTER (WHERE o.status NOT IN ('Pending','Completed')) AS "Active pickups",
        coalesce(sum(o.actual_kg) FILTER (WHERE o.status='Completed'), 0) AS "Completed kg"
        FROM workflow_offers o JOIN waste_listings l ON l.listing_id=o.listing_id
        WHERE {Scope}
        """;

    private const string ImpactSql = $"""
        SELECT l.material_type AS "Material", count(*) AS "Completed pickups", sum(o.actual_kg) AS "Completed kg"
        FROM workflow_offers o JOIN waste_listings l ON l.listing_id=o.listing_id
        WHERE o.status='Completed' AND {Scope} GROUP BY l.material_type ORDER BY l.material_type
        """;

    private const string ListingsSql = """
        SELECT listing_id AS "ID", material_type AS "Material", estimated_weight_kg AS "Estimated kg",
        mode AS "Mode", pickup_area AS "Area" FROM waste_listings
        WHERE NOT reserved AND (@p0<0 OR coalesce(producer_id,0)=@p0) ORDER BY listing_id DESC
        """;

    private static string WorkflowSql(string filter) => $"""
        SELECT o.id AS "ID", l.material_type AS "Material", l.mode AS "Mode",
        c.name AS "Collector", o.scheduled_at AT TIME ZONE 'Asia/Jakarta' AS "Pickup (WIB)",
        o.status AS "Status", o.rate AS "Rp/kg", o.fee AS "Fee",
        l.estimated_weight_kg AS "Estimated kg",
        round(l.estimated_weight_kg * o.rate - o.fee, 2) AS "Estimated net",
        o.actual_kg AS "Measured kg",
        round(o.actual_kg * o.rate - o.fee, 2) AS "Measured net",
        o.correction AS "Correction reason", o.payment_reference AS "Payment reference", l.pickup_area AS "Area",
        CASE WHEN o.status <> 'Pending' THEN l.pickup_instructions END AS "Pickup instructions",
        o.evidence IS NOT NULL AS "Has photo"
        FROM workflow_offers o JOIN waste_listings l ON l.listing_id=o.listing_id
        JOIN collectors c ON c.collector_id=o.collector_id
        WHERE ({filter}) AND {Scope} ORDER BY o.scheduled_at, o.id DESC
        """;

    private const string ActivityFilter = "NOT (o.status='Pending' AND l.reserved)";

    private async Task<DataView> GetActivityRowsAsync() =>
        await QueryAsync(WorkflowSql(ActivityFilter), _collector, ListingOwner);

    // ---------------------------------------------------------------- Startup, roles and navigation

    public MainWindow(Models.Session session)
    {
        _session = session;
        _collector = session.CollectorId;
        InitializeComponent();
        if (!session.IsDemo)
        {
            RoleBox.Visibility = Visibility.Collapsed;
            AccountBox.Visibility = Visibility.Visible;
            AccountName.Text = session.DisplayName;
            AccountRoleText.Text = session.Role == Models.AccountRole.Collector ? "Collector" : "Producer";
            SignOutButton.Content = "Sign out";
            DemoNote.Visibility = Visibility.Collapsed;
        }
        Loaded += async (_, _) =>
        {
            await LoadRolesAsync();
            await ShowPageAsync();
        };
    }

    private async Task LoadRolesAsync()
    {
        if (!_session.IsDemo) return;
        _loadingRoles = true;
        var roles = new List<DemoRole> { new(0, "Producer") };
        try
        {
            foreach (DataRowView row in await QueryAsync("SELECT collector_id, name FROM collectors WHERE demo_key IS NOT NULL ORDER BY name"))
                roles.Add(new DemoRole((int)row[0], (string)row[1]));
        }
        catch (Exception ex) when (Handled(ex))
        {
            RoleSelector.ToolTip = Error(ex);
        }
        finally
        {
            RoleSelector.ItemsSource = roles;
            RoleSelector.SelectedValue = _collector;
            RoleSelector.IsEnabled = roles.Count > 1;
            if (RoleSelector.IsEnabled) RoleSelector.ToolTip = null;
            _loadingRoles = false;
        }
    }

    private string RoleName => _session.IsDemo ? (RoleSelector.SelectedItem as DemoRole)?.Name ?? "Producer" : _session.DisplayName;
    private bool IsProducer => _collector == 0;

    private async void RoleSelector_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingRoles || RoleSelector.SelectedValue is not int id || id == _collector) return;
        _collector = id;
        UpdateNavLabels();
        await ShowPageAsync($"You are now acting as {RoleName}.", Tone.Info);
    }

    private async void Navigate_Click(object sender, RoutedEventArgs e)
    {
        var page = int.Parse((string)((RadioButton)sender).Tag, Inv);
        if (page == 9)
        {
            Close();
            return;
        }
        _page = page;
        await ShowPageAsync();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        if (_session.IsDemo && !RoleSelector.IsEnabled) await LoadRolesAsync();
        await ShowPageAsync();
    }

    private void BannerClose_Click(object sender, RoutedEventArgs e) => Banner.Visibility = Visibility.Collapsed;

    private Task GoToAsync(int page, int? focusId = null)
    {
        _page = page;
        _focusId = focusId;
        return ShowPageAsync();
    }

    private void SelectNav(int page)
    {
        foreach (var nav in NavPanel.Children.OfType<RadioButton>())
            nav.IsChecked = (string)nav.Tag == page.ToString(Inv);
    }

    /// <summary>The Activity tab that holds a pickup.</summary>
    private int TabForRow(DataRowView row)
    {
        if (S(row, "Status") == "Completed") return 2;
        return NextStep(row).Mine ? 0 : 1;
    }

    private int ActivityNeedsCount(IEnumerable<DataRowView> rows) =>
        rows.Count(row => NextStep(row).Mine);

    // ---------------------------------------------------------------- Database helpers

    private static NpgsqlDataSource Database() => Data.Db.Source;

    private void SignOut_Click(object sender, RoutedEventArgs e)
    {
        var signIn = new Views.SignInWindow();
        Application.Current.MainWindow = signIn;
        signIn.Show();
        Close();
    }

    private async Task<DataView> QueryAsync(string sql, params object[] values)
    {
        await using var command = Command(sql, values);
        await using var reader = await command.ExecuteReaderAsync();
        var table = new DataTable();
        table.Load(reader);
        return table.DefaultView;
    }

    private async Task<object?> ScalarAsync(string sql, params object[] values)
    {
        await using var command = Command(sql, values);
        return await command.ExecuteScalarAsync();
    }

    private NpgsqlCommand Command(string sql, object[] values)
    {
        var command = Database().CreateCommand(sql);
        for (int i = 0; i < values.Length; i++)
            command.Parameters.AddWithValue($"p{i}", values[i]);
        return command;
    }

    private async Task SaveAsync(string sql, params object[] values)
    {
        await using var cmd = Command(sql, values);
        if (await cmd.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException("This action is no longer available. Press Refresh to see the latest state.");
    }

    /// <summary>Runs a save, then stays on Activity with the record selected and shows a confirmation.</summary>
    private async Task RunAsync(UIElement scope, Func<Task> work, string success, int? pickupId = null)
    {
        scope.IsEnabled = false;
        RoleSelector.IsEnabled = false;
        Notify("Saving…", Tone.Info);
        try
        {
            await work();
            if (pickupId is int pid)
            {
                _page = 3;
                _focusId = pid;
                try
                {
                    var rows = await GetActivityRowsAsync();
                    _activityNeedsCount = ActivityNeedsCount(rows.Cast<DataRowView>());
                    _activityTab = rows.Cast<DataRowView>().FirstOrDefault(row => Convert.ToInt32(row["ID"]) == pid) is { } current
                        ? TabForRow(current)
                        : 0;
                }
                catch (Exception ex) when (Handled(ex))
                {
                    _activityTab = 0;
                }
            }
            await ShowPageAsync(success, Tone.Success);
        }
        catch (Exception ex) when (Handled(ex))
        {
            Notify(Error(ex), Tone.Error);
        }
        finally
        {
            scope.IsEnabled = true;
            RoleSelector.IsEnabled = _session.IsDemo && RoleSelector.Items.Count > 1;
        }
    }

    private static bool Handled(Exception ex) =>
        ex is NpgsqlException or ArgumentException or InvalidOperationException or IOException;

    private static string Error(Exception ex) => ex is PostgresException { SqlState: "42P01" or "42703" } schema
        ? $"The database is not set up. Run database/supabase_setup.sql, then refresh. (Database said: {schema.MessageText})"
        : ex is PostgresException { SqlState: "28P01" or "28000" } ? "The database rejected ABAH's login. The release's database password may have changed."
        : ex is PostgresException { SqlState: "42501" } ? "ABAH's database login is not allowed to do this. Re-run database/supabase_setup.sql."
        : ex is NpgsqlException ? "Can't reach the database. Check your internet connection, then press Refresh before retrying."
        : ex.Message;

    // ---------------------------------------------------------------- Page rendering

    private async Task ShowPageAsync(string? notice = null, Tone tone = Tone.Success)
    {
        int page = _page, render = ++_render;
        PageTitle.Text = PageNames[page - 1];
        PageSubtitle.Text = Subtitle(page);
        Title = $"ABAH — {PageTitle.Text}";
        SelectNav(page);
        UpdateNavLabels();
        if (notice is null) Banner.Visibility = Visibility.Collapsed;
        else Notify(notice, tone);

        UIElement content;
        try
        {
            content = page switch
            {
                1 => Scroll(await BuildDashboardAsync()),
                2 => await BuildListingsAsync(),
                3 => await BuildActivityAsync(),
                4 => Scroll(await BuildImpactAsync()),
                _ => Scroll(BuildSettings())
            };
            UpdateBadges(render);
        }
        catch (Exception ex) when (Handled(ex))
        {
            content = Scroll(EmptyState("⚠", "This page couldn't load", "Check the message above, then press Refresh."));
            if (render == _render) Notify(Error(ex), Tone.Error);
        }

        if (render != _render) return; // the user moved on while this page was loading
        PageHost.Content = content;
        _focusId = null;
    }

    private void UpdateNavLabels() =>
        ListingsLabel.Text = IsProducer ? "☰   My listings" : "☰   Find material";

    private void UpdateBadges(int render)
    {
        if (render != _render) return;
        var task = GetActivityRowsAsync();
        task.ContinueWith(t =>
        {
            if (render != _render || t.IsFaulted || t.IsCanceled) return;
            var rows = t.Result.Cast<DataRowView>().ToList();
            var needs = ActivityNeedsCount(rows);
            Dispatcher.Invoke(() =>
            {
                if (render != _render) return;
                _activityNeedsCount = needs;
                SetBadge(HomeBadge, HomeBadgeText, needs);
                SetBadge(ActivityBadge, ActivityBadgeText, needs);
            });
        }, TaskScheduler.Default);
    }

    private static void SetBadge(Border badge, TextBlock label, int count)
    {
        label.Text = count.ToString(Inv);
        badge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
        badge.ToolTip = count == 0 ? null : $"{count} {(count == 1 ? "item needs" : "items need")} your action";
    }

    private string Subtitle(int page) => page switch
    {
        1 => IsProducer ? "Your recycling activity and what needs you next." : $"Pickups and payments for {RoleName}.",
        2 => IsProducer ? "Publish recyclable material for local collectors." : "Find material to collect and propose a pickup.",
        3 => "Everything waiting on you or others, in one place.",
        4 => "Verified material recovered through completed pickups.",
        _ => _session.IsDemo ? "Demo role, connection and app information." : "Your account, connection and app information."
    };

    // ---- Dashboard

    private async Task<UIElement> BuildDashboardAsync()
    {
        var stats = (await QueryAsync(StatsSql, _collector, ListingOwner))[0];
        string todoFilter = IsProducer
            ? "(o.status='Pending' AND NOT l.reserved) OR o.status IN ('Review','Recorded')"
            : "o.status IN ('Scheduled','Collected','Correction','Verified')";
        var todo = await QueryAsync(WorkflowSql(todoFilter), _collector, ListingOwner);

        var root = new StackPanel();

        // Hero
        var hero = new Border { Background = Res("GreenDarkBrush"), CornerRadius = new CornerRadius(16), Padding = new Thickness(26, 22, 26, 22), Margin = new Thickness(0, 0, 0, 18) };
        var heroGrid = new DockPanel();
        var cta = Button(IsProducer ? "+  Publish material" : "Find material  →", () => GoToAsync(2));
        cta.VerticalAlignment = VerticalAlignment.Center;
        DockPanel.SetDock(cta, Dock.Right);
        heroGrid.Children.Add(cta);
        var heroText = new StackPanel();
        heroText.Children.Add(new TextBlock { Text = $"Welcome back, {RoleName}", Foreground = Brushes.White, FontSize = 22, FontWeight = FontWeights.Bold });
        heroText.Children.Add(new TextBlock
        {
            Text = todo.Count == 0 ? "You're all caught up. Nothing needs your action right now."
                : $"{todo.Count} {(todo.Count == 1 ? "item needs" : "items need")} your action.",
            Foreground = Res("SidebarTextBrush"), FontSize = 13.5, Margin = new Thickness(0, 4, 0, 0)
        });
        heroGrid.Children.Add(heroText);
        hero.Child = heroGrid;
        root.Children.Add(hero);

        // Stats
        var tiles = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, -12, 10) };
        tiles.Children.Add(StatTile("☰", stats["Available listings"].ToString()!, "Available listings", "#2563EB", "#E6F0FF", () => GoToAsync(2)));
        tiles.Children.Add(StatTile("⇄", stats["Pending offers"].ToString()!, "Pending offers", "#B7791F", "#FBF1D6", () => GoToAsync(3)));
        tiles.Children.Add(StatTile("⛟", stats["Active pickups"].ToString()!, "Active pickups", "#6D4AFF", "#EFEAFF", () => GoToAsync(3)));
        tiles.Children.Add(StatTile("♻", Kg(stats["Completed kg"]), "Recovered material", "#22885F", "#E3F4EC", () => GoToAsync(4)));
        root.Children.Add(tiles);

        // Needs action
        root.Children.Add(SectionHeader("Needs your action", todo.Count == 0 ? "" : $"{todo.Count} open"));
        if (todo.Count == 0)
        {
            root.Children.Add(Card(EmptyState("✓", "You're caught up",
                IsProducer ? "New offers, weight reviews and payments to confirm will appear here."
                           : "Pickups to collect, weigh or pay for will appear here.")));
        }
        else
        {
            var list = new StackPanel();
            foreach (DataRowView row in todo)
            {
                int id = Convert.ToInt32(row["ID"]);
                var item = new Border
                {
                    Background = Brushes.White, BorderBrush = Res("LineBrush"), BorderThickness = new Thickness(1.5),
                    CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 12, 16, 12), Margin = new Thickness(0, 0, 0, 8),
                    Cursor = Cursors.Hand, Child = WorkflowCard(row, showTurn: false, extra: $"{NextStep(row).Text}")
                };
                item.MouseEnter += (_, _) => item.BorderBrush = Res("GreenBrush");
                item.MouseLeave += (_, _) => item.BorderBrush = Res("LineBrush");
                item.MouseLeftButtonUp += async (_, _) => await GoToAsync(3, id);
                list.Children.Add(item);
            }
            root.Children.Add(list);
        }
        return root;
    }

    private UIElement StatTile(string icon, string value, string label, string fg, string bg, Func<Task> open)
    {
        var content = new StackPanel();
        content.Children.Add(new Border
        {
            Width = 38, Height = 38, CornerRadius = new CornerRadius(11), Background = Hex(bg), HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock { Text = icon, FontSize = 17, Foreground = Hex(fg), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        });
        content.Children.Add(new TextBlock { Text = value, FontSize = 26, FontWeight = FontWeights.Bold, Foreground = Res("InkBrush"), Margin = new Thickness(0, 12, 0, 0) });
        content.Children.Add(new TextBlock { Text = label, FontSize = 12.5, Foreground = Res("MutedBrush") });
        var card = Card(content);
        card.Margin = new Thickness(0, 0, 12, 12);
        card.Cursor = Cursors.Hand;
        card.ToolTip = $"Open {label.ToLowerInvariant()}";
        card.MouseLeftButtonUp += async (_, _) => await open();
        return card;
    }

    // ---- Listings

    private async Task<UIElement> BuildListingsAsync()
    {
        var rows = await QueryAsync(ListingsSql, ListingOwner);
        if (IsProducer)
            return MasterDetail(rows, ListingCard, _ => PublishForm(), "No listings yet",
                "Publish your first recyclable material with the form on the right.", rebuildOnSelect: false, search: true);
        return MasterDetail(rows, ListingCard, OfferForm, "No material available right now",
            "New listings from producers will appear here.", search: true);
    }

    private UIElement ListingCard(DataRowView row)
    {
        var grid = new DockPanel();
        var pill = Pill(S(row, "Mode"));
        DockPanel.SetDock(pill, Dock.Right);
        grid.Children.Add(pill);
        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = S(row, "Material"), FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Res("InkBrush") });
        text.Children.Add(Muted($"{Kg(row["Estimated kg"])} estimated  ·  {Or(S(row, "Area"), "Area not set")}"));
        grid.Children.Add(text);
        return grid;
    }

    private UIElement PublishForm()
    {
        var form = new StackPanel();
        form.Children.Add(Heading("Publish a listing", "Collectors see the material, weight, mode and area."));

        var material = Field(form, "Material");
        form.Children.Add(Hint("For example PET bottles, cardboard, aluminium cans."));
        var kg = Field(form, "Estimated weight (kg)");

        form.Children.Add(new TextBlock { Text = "Mode", Style = (Style)FindResource("FieldLabel") });
        var modes = new StackPanel { Orientation = Orientation.Horizontal };
        var trade = new RadioButton { Content = "Trade", IsChecked = true, GroupName = "publish-mode", Style = (Style)FindResource("Segment") };
        var donation = new RadioButton { Content = "Donation", GroupName = "publish-mode", Style = (Style)FindResource("Segment") };
        modes.Children.Add(trade);
        modes.Children.Add(donation);
        form.Children.Add(modes);
        var modeHint = Hint("Collectors pay you per kg, minus their pickup fee.");
        form.Children.Add(modeHint);
        trade.Checked += (_, _) => modeHint.Text = "Collectors pay you per kg, minus their pickup fee.";
        donation.Checked += (_, _) => modeHint.Text = "Free pickup. No price, fee or payment steps.";

        var area = Field(form, "Pickup area (city or district)");
        AddAreaLookup(form, area);

        var address = Field(form, "Meeting point / pickup instructions (optional)");
        address.AcceptsReturn = true;
        address.TextWrapping = TextWrapping.Wrap;
        address.MinHeight = 64;
        address.VerticalContentAlignment = VerticalAlignment.Top;
        form.Children.Add(Hint("Shown only to the collector you accept. Use a public landmark."));

        var publish = Button("Publish listing", () => RunAsync(form, () => SaveAsync("""
            INSERT INTO waste_listings(material_type,estimated_weight_kg,pickup_area,mode,pickup_instructions,producer_id)
            VALUES (@p0,@p1,@p2,@p3,@p4,NULLIF(@p5,0))
            """, Required(material), Number(kg, positive: true), Required(area),
            donation.IsChecked == true ? "Donation" : "Trade", address.Text.Trim(), ListingOwner),
            "Listing published. Collectors can now send offers."));
        publish.Margin = new Thickness(0, 20, 0, 0);
        publish.HorizontalAlignment = HorizontalAlignment.Stretch;
        form.Children.Add(publish);
        return form;
    }

    private UIElement OfferForm(DataRowView? listing)
    {
        if (listing is null)
            return EmptyState("☰", "Choose a listing", "Select material on the left to propose a pickup.");

        bool donation = S(listing, "Mode") == "Donation";
        decimal estimate = Convert.ToDecimal(listing["Estimated kg"]);
        var form = new StackPanel();
        var head = new DockPanel();
        var pill = Pill(S(listing, "Mode"));
        DockPanel.SetDock(pill, Dock.Right);
        head.Children.Add(pill);
        head.Children.Add(new TextBlock { Text = S(listing, "Material"), FontSize = 20, FontWeight = FontWeights.Bold, Foreground = Res("InkBrush"), TextWrapping = TextWrapping.Wrap });
        form.Children.Add(head);
        form.Children.Add(Muted($"{Kg(estimate)} estimated  ·  {Or(S(listing, "Area"), "Area not set")}  ·  Listing #{listing["ID"]}"));
        form.Children.Add(Spacer(12));
        form.Children.Add(Callout(donation
            ? "Donation listing: there is no price or fee. Propose a pickup time."
            : "Propose your rate and pickup fee. The producer sees the estimated payout before accepting.", Tone.Info));

        TextBox? rate = null, fee = null;
        TextBlock? preview = null;
        if (!donation)
        {
            rate = Field(form, "Rate (Rp per kg)");
            fee = Field(form, "Pickup fee (Rp)", "0");
            preview = new TextBlock { FontSize = 13, Foreground = Res("InkBrush"), TextWrapping = TextWrapping.Wrap };
            var previewBox = new Border { Background = Res("Green050Brush"), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 12, 0, 0), Child = preview };
            form.Children.Add(previewBox);
            void Update()
            {
                if (TryNumber(rate.Text, out var r) && TryNumber(fee.Text, out var f) && r > 0)
                {
                    var net = estimate * r - f;
                    preview.Text = $"Estimated payout to producer: {Rp(net)}\n{Kg(estimate)} × {Rp(r)} − {Rp(f)} fee";
                    preview.Foreground = net < 0 ? Hex("#BE123C") : Res("InkBrush");
                }
                else preview.Text = "Enter a rate to see the estimated payout.";
            }
            rate.TextChanged += (_, _) => Update();
            fee.TextChanged += (_, _) => Update();
            Update();
        }

        var wib = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
        form.Children.Add(new TextBlock { Text = "Pickup date", Style = (Style)FindResource("FieldLabel") });
        var date = new DatePicker
        {
            SelectedDate = wib.Date.AddDays(1), DisplayDateStart = wib.Date, MinHeight = 34, FontSize = 13,
            SelectedDateFormat = DatePickerFormat.Long
        };
        form.Children.Add(date);
        form.Children.Add(new TextBlock { Text = "Pickup time (WIB)", Style = (Style)FindResource("FieldLabel") });
        var times = Enumerable.Range(12, 25).Select(h => $"{h / 2:00}:{h % 2 * 30:00}").ToList(); // 06:00 – 18:00
        var time = new ComboBox { ItemsSource = times, SelectedItem = "09:00", MinHeight = 34, FontSize = 13, MaxDropDownHeight = 260 };
        form.Children.Add(time);

        int listingId = Convert.ToInt32(listing["ID"]);
        var submit = Button("Send offer", () => RunAsync(form, () =>
        {
            decimal price = donation ? 0 : Number(rate!, positive: true);
            decimal pickupFee = donation ? 0 : Number(fee!);
            if (!donation && pickupFee > estimate * price)
                throw new InvalidOperationException($"The pickup fee can't be more than the estimated value ({Rp(estimate * price)}).");
            if (date.SelectedDate is not DateTime day || time.SelectedItem is not string clock)
                throw new InvalidOperationException("Choose a pickup date and time.");
            var local = day.Date + TimeSpan.ParseExact(clock, @"hh\:mm", Inv);
            var utc = new DateTimeOffset(local, TimeSpan.FromHours(7)).UtcDateTime;
            if (utc <= DateTime.UtcNow)
                throw new InvalidOperationException("Choose a pickup time in the future.");
            return SaveAsync("""
                INSERT INTO workflow_offers(listing_id,collector_id,rate,fee,scheduled_at)
                SELECT listing_id,@p1,@p2,@p3,@p4 FROM waste_listings
                WHERE listing_id=@p0 AND NOT reserved AND @p3 <= estimated_weight_kg * @p2
                """, listingId, Collector(), price, pickupFee, utc);
        }, "Offer sent. The producer will see it under Activity."));
        submit.Margin = new Thickness(0, 20, 0, 0);
        submit.HorizontalAlignment = HorizontalAlignment.Stretch;
        form.Children.Add(submit);
        return form;
    }

    // ---- Activity

    private async Task<UIElement> BuildActivityAsync()
    {
        var all = (await GetActivityRowsAsync()).Cast<DataRowView>().ToList();
        _activityNeedsCount = ActivityNeedsCount(all);

        List<DataRowView> Ordered(IEnumerable<DataRowView> source, bool newestFirst)
        {
            var ordered = newestFirst
                ? source.OrderByDescending(PickupSortKey).ThenByDescending(GetId)
                : source.OrderBy(PickupSortKey).ThenBy(GetId);
            return [.. ordered];
        }

        var needs = Ordered(all.Where(row => TabForRow(row) == 0), newestFirst: false);
        var waiting = Ordered(all.Where(row => TabForRow(row) == 1), newestFirst: false);
        var done = Ordered(all.Where(row => TabForRow(row) == 2), newestFirst: true);

        if (_focusId is int focus && all.Any(row => Convert.ToInt32(row["ID"]) == focus))
        {
            var focused = all.First(row => Convert.ToInt32(row["ID"]) == focus);
            _activityTab = TabForRow(focused);
        }
        else if (_activityTab is < 0 or > 2)
        {
            _activityTab = 0;
        }
        if (_activityTab == 0 && needs.Count == 0 && waiting.Count > 0 && _focusId is null)
            _activityTab = 1;

        var root = new DockPanel();

        var tabs = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(28, 16, 28, 0) };
        tabs.Children.Add(TabButton($"Needs me ({needs.Count})", 0));
        tabs.Children.Add(TabButton($"Waiting on others ({waiting.Count})", 1));
        tabs.Children.Add(TabButton($"Completed ({done.Count})", 2));
        DockPanel.SetDock(tabs, Dock.Top);
        root.Children.Add(tabs);

        var searchRow = new DockPanel { Margin = new Thickness(28, 10, 28, 0) };
        var (box, input) = SearchBox("Search material or collector…");
        searchRow.Children.Add(box);
        DockPanel.SetDock(searchRow, Dock.Top);
        root.Children.Add(searchRow);

        List<DataRowView> current = _activityTab switch { 1 => waiting, 2 => done, _ => needs };
        (string title, string body) = _activityTab switch
        {
            1 => ("Nothing waiting on others",
                IsProducer ? "Accepted pickups and payments to record will wait here."
                           : "Offers you sent wait here until the producer decides."),
            2 => ("No completed pickups yet",
                "Receipts land here once the producer acknowledges payment."),
            _ => ("You're caught up",
                IsProducer ? "New offers, weight reviews and payments to confirm will appear here."
                           : "Pickups to collect, weigh or pay for will appear here.")
        };

        var table = new DataTable();
        if (all.Count > 0)
        {
            foreach (DataColumn column in all[0].Row.Table.Columns)
                table.Columns.Add(column.ColumnName, column.DataType);
        }
        foreach (DataRowView row in current)
        {
            var copy = table.NewRow();
            copy.ItemArray = (object[])row.Row.ItemArray.Clone();
            table.Rows.Add(copy);
        }
        var view = table.DefaultView;

        var list = MasterDetail(view, row => WorkflowCard(row), WorkflowDetail, title, body,
            prefer: row => _focusId is int want && Convert.ToInt32(row["ID"]) == want ? true : NextStep(row).Mine,
            emptyAction: _activityTab == 0 && waiting.Count > 0
                ? Button("View Waiting on others →", () => GoToActivityTabAsync(1), "GhostButton")
                : null);
        input.TextChanged += (_, _) =>
        {
            var term = input.Text.Trim();
            if (list is Grid grid && grid.Children.OfType<DockPanel>().FirstOrDefault() is { } left
                && left.Children.OfType<ListBox>().FirstOrDefault() is { } items)
            {
                foreach (ListBoxItem item in items.Items)
                {
                    var row = (DataRowView)item.Tag;
                    bool match = term.Length == 0
                        || S(row, "Material").Contains(term, StringComparison.OrdinalIgnoreCase)
                        || S(row, "Collector").Contains(term, StringComparison.OrdinalIgnoreCase)
                        || S(row, "Status").Contains(term, StringComparison.OrdinalIgnoreCase);
                    item.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        };
        root.Children.Add(list);
        return root;
    }

    private static int GetId(DataRowView row) => Convert.ToInt32(row["ID"]);

    private static DateTime PickupSortKey(DataRowView row) =>
        row["Pickup (WIB)"] is DateTime when ? DateTime.SpecifyKind(when, DateTimeKind.Unspecified) : DateTime.MaxValue;

    private RadioButton TabButton(string label, int tab)
    {
        var button = new RadioButton
        {
            Content = label, GroupName = "activity-tab", IsChecked = _activityTab == tab,
            Style = (Style)FindResource("Segment"), Margin = new Thickness(0, 0, 8, 0),
            ToolTip = label,
        };
        button.Checked += async (_, _) => await GoToActivityTabAsync(tab);
        return button;
    }

    private Task GoToActivityTabAsync(int tab)
    {
        if (_activityTab == tab && _page == 3 && PageHost.Content is not null) return Task.CompletedTask;
        _activityTab = tab;
        return GoToAsync(3);
    }

    private UIElement WorkflowCard(DataRowView row) => WorkflowCard(row, showTurn: true, extra: null);

    private UIElement WorkflowCard(DataRowView row, bool showTurn, string? extra)
    {
        string status = S(row, "Status");
        bool donation = S(row, "Mode") == "Donation";
        var grid = new DockPanel();
        var right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
        if (showTurn && NextStep(row).Mine) right.Children.Add(Chip("Your turn", "#14533B", "#CDEEDD"));
        right.Children.Add(Pill(status));
        DockPanel.SetDock(right, Dock.Right);
        grid.Children.Add(right);

        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = S(row, "Material"), FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Res("InkBrush") });
        text.Children.Add(Muted($"{S(row, "Collector")}  ·  {When(row["Pickup (WIB)"])}"));
        string money = donation ? "Donation"
            : row["Measured net"] is DBNull
                ? $"{Rp(row["Rp/kg"])}/kg  ·  est. payout {Rp(row["Estimated net"])}"
                : $"{Kg(row["Measured kg"])} measured  ·  payout {Rp(row["Measured net"])}";
        text.Children.Add(Muted(money));
        if (extra is not null)
            text.Children.Add(new TextBlock { Text = extra, FontSize = 12.5, Foreground = Res("Green600Brush"), FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap });
        grid.Children.Add(text);
        return grid;
    }

    private (bool Mine, string Text) NextStep(DataRowView row)
    {
        string collector = S(row, "Collector");
        return (S(row, "Status"), IsProducer) switch
        {
            ("Pending", true) => (true, "Review the offer and accept it to schedule the pickup."),
            ("Pending", false) => (false, "Waiting for the producer to accept your offer."),
            ("Scheduled", false) => (true, "Collect the material at the scheduled time, then mark it collected."),
            ("Scheduled", true) => (false, $"Waiting for {collector} to collect the material."),
            ("Collected", false) => (true, "Weigh the material and submit the measured weight with a scale photo."),
            ("Collected", true) => (false, $"Waiting for {collector} to submit the measured weight."),
            ("Correction", false) => (true, $"The producer asked for a correction: “{S(row, "Correction reason").TrimEnd('.', ' ')}”. Submit a corrected weight."),
            ("Correction", true) => (false, $"Waiting for {collector} to submit a corrected weight."),
            ("Review", true) => (true, "Check the scale photo and weight, then confirm or ask for a correction."),
            ("Review", false) => (false, "Waiting for the producer to review the weight."),
            ("Verified", false) => (true, "Pay the producer outside ABAH, then record the payment reference."),
            ("Verified", true) => (false, $"Waiting for {collector} to record the payment."),
            ("Recorded", true) => (true, "Check that the payment arrived, then acknowledge receipt."),
            ("Recorded", false) => (false, "Waiting for the producer to acknowledge receipt."),
            _ => (false, S(row, "Mode") == "Donation"
                ? "Donation completed. The verified weight counts toward Impact."
                : "Completed. The receipt is final and the weight counts toward Impact.")
        };
    }

    private UIElement WorkflowDetail(DataRowView? row)
    {
        if (row is null)
            return EmptyState("⇄", "Nothing selected", "Select an item on the left to see its timeline and next step.");

        int id = Convert.ToInt32(row["ID"]);
        string status = S(row, "Status");
        bool donation = S(row, "Mode") == "Donation";
        var panel = new StackPanel();

        var head = new DockPanel();
        var pill = Pill(status);
        DockPanel.SetDock(pill, Dock.Right);
        head.Children.Add(pill);
        head.Children.Add(new TextBlock { Text = S(row, "Material"), FontSize = 20, FontWeight = FontWeights.Bold, Foreground = Res("InkBrush"), TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(head);
        panel.Children.Add(Muted($"{(donation ? "Donation" : "Trade")}  ·  Pickup #{id}  ·  {S(row, "Collector")}"));
        panel.Children.Add(Timeline(status, donation));

        var (mine, text) = NextStep(row);
        panel.Children.Add(Callout(text, mine ? Tone.Success : status == "Completed" ? Tone.Info : Tone.Warning, mine ? "Your turn" : null));

        var actions = new StackPanel { Margin = new Thickness(0, 4, 0, 0) };
        panel.Children.Add(actions);
        AddActions(actions, row, id, status, donation, mine);

        panel.Children.Add(SectionLabel("Details"));
        var facts = new List<(string, string)>
        {
            ("Collector", S(row, "Collector")),
            ("Pickup time", When(row["Pickup (WIB)"])),
            ("Area", Or(S(row, "Area"), "—"))
        };
        if (row["Pickup instructions"] is string instructions && instructions.Length > 0)
            facts.Add(("Meeting point", instructions));
        facts.Add(("Estimated weight", Kg(row["Estimated kg"])));
        if (!donation)
        {
            facts.Add(("Rate", $"{Rp(row["Rp/kg"])} per kg"));
            facts.Add(("Pickup fee", Rp(row["Fee"])));
            facts.Add(("Estimated payout", Rp(row["Estimated net"])));
        }
        if (row["Measured kg"] is not DBNull)
        {
            facts.Add(("Measured weight", Kg(row["Measured kg"])));
            if (!donation) facts.Add(("Payout from measured weight", Rp(row["Measured net"])));
        }
        if (status == "Correction" && row["Correction reason"] is string correction)
            facts.Add(("Correction requested", correction));
        if (row["Payment reference"] is string reference)
            facts.Add(("Payment reference", reference));
        panel.Children.Add(Facts(facts));
        return panel;
    }

    private void AddActions(StackPanel actions, DataRowView row, int id, string status, bool donation, bool mine)
    {
        bool photo = row["Has photo"] is true;
        if (photo)
        {
            var view = Button("View scale photo", () => ShowPhotoAsync(id), "SecondaryButton");
            view.Margin = new Thickness(0, 10, 0, 0);
            actions.Children.Add(view);
        }

        if (status == "Scheduled" && IsProducer)
            AddWhatsApp(actions, S(row, "Collector"));
        if (!mine) return;

        switch (status)
        {
            case "Pending":
                actions.Children.Add(Wide(Button("Accept offer and schedule pickup", () => RunAsync(actions, () => SaveAsync("""
                    WITH reserved_listing AS (
                        UPDATE waste_listings l SET reserved=true FROM workflow_offers o
                        WHERE o.id=@p0 AND o.listing_id=l.listing_id AND NOT l.reserved
                          AND o.status='Pending' AND o.scheduled_at > now() AND coalesce(l.producer_id,0)=@p1
                        RETURNING l.listing_id
                    )
                    UPDATE workflow_offers o SET status='Scheduled' FROM reserved_listing r
                    WHERE o.id=@p0 AND o.listing_id=r.listing_id
                    """, id, ListingOwner), "Offer accepted. The pickup is scheduled and the collector can see your meeting point.", id))));
                actions.Children.Add(Hint("Accepting reserves the listing. Other offers for it can no longer be accepted."));
                break;

            case "Scheduled":
                actions.Children.Add(Wide(Button("Mark collected", () => RunAsync(actions, () => SaveAsync("""
                    UPDATE workflow_offers SET status='Collected'
                    WHERE id=@p0 AND collector_id=@p1 AND status='Scheduled'
                    """, id, Collector()), "Marked collected. Next, submit the measured weight.", id))));
                break;

            case "Collected" or "Correction":
                AddWeightForm(actions, row, id, donation);
                break;

            case "Review":
                actions.Children.Add(Wide(Button("Confirm weight", () => RunAsync(actions, () => SaveAsync("""
                    UPDATE workflow_offers o SET
                        status=CASE WHEN l.mode='Donation' THEN 'Completed' ELSE 'Verified' END,
                        completed_at=CASE WHEN l.mode='Donation' THEN now() END
                    FROM waste_listings l
                    WHERE o.id=@p0 AND l.listing_id=o.listing_id AND o.status='Review' AND coalesce(l.producer_id,0)=@p1
                    """, id, ListingOwner), donation ? "Weight confirmed. The donation is complete." : "Weight confirmed. The collector can now record payment.", id))));
                var reason = Field(actions, "Something wrong? Describe what to fix");
                var correct = Button("Request correction", () => RunAsync(actions, () => SaveAsync("""
                    UPDATE workflow_offers SET status='Correction',correction=@p1
                    WHERE id=@p0 AND status='Review' AND listing_id IN
                        (SELECT listing_id FROM waste_listings WHERE coalesce(producer_id,0)=@p2)
                    """, id, Required(reason), ListingOwner), "Correction requested. The collector will submit a new weight.", id), "DangerButton");
                correct.Margin = new Thickness(0, 8, 0, 0);
                actions.Children.Add(correct);
                break;

            case "Verified":
                var reference = Field(actions, "Payment reference (transfer ID or receipt number)");
                actions.Children.Add(Hint($"Pay {Rp(row["Measured net"])} outside ABAH first. ABAH only stores the reference."));
                actions.Children.Add(Wide(Button("Record payment", () => RunAsync(actions, () => SaveAsync("""
                    UPDATE workflow_offers SET status='Recorded',payment_reference=@p2
                    WHERE id=@p0 AND collector_id=@p1 AND status='Verified'
                    """, id, Collector(), Required(reference)), "Payment recorded. The producer will acknowledge receipt.", id))));
                break;

            case "Recorded":
                actions.Children.Add(Wide(Button("Acknowledge receipt", () => RunAsync(actions, () => SaveAsync("""
                    UPDATE workflow_offers SET status='Completed',completed_at=now()
                    WHERE id=@p0 AND status='Recorded' AND listing_id IN
                        (SELECT listing_id FROM waste_listings WHERE coalesce(producer_id,0)=@p1)
                    """, id, ListingOwner), "Receipt acknowledged. This pickup is complete.", id))));
                actions.Children.Add(Hint($"Confirm you received {Rp(row["Measured net"])} with reference {S(row, "Payment reference")}."));
                break;
        }
    }

    private void AddWeightForm(StackPanel actions, DataRowView row, int id, bool donation)
    {
        decimal rate = Convert.ToDecimal(row["Rp/kg"]), fee = Convert.ToDecimal(row["Fee"]);
        var weight = Field(actions, "Measured weight (kg)");
        actions.Children.Add(Hint($"Listed estimate: {Kg(row["Estimated kg"])}. Enter what the scale shows."));
        TextBlock? preview = null;
        if (!donation)
        {
            preview = Hint("");
            preview.Visibility = Visibility.Collapsed;
            preview.FontWeight = FontWeights.SemiBold;
            actions.Children.Add(preview);
            weight.TextChanged += (_, _) =>
            {
                bool valid = TryNumber(weight.Text, out var kg) && kg > 0;
                preview.Visibility = valid ? Visibility.Visible : Visibility.Collapsed;
                if (!valid) return;
                var net = kg * rate - fee;
                preview.Text = $"Payout at this weight: {Rp(net)}";
                preview.Foreground = net < 0 ? Hex("#BE123C") : Res("Green600Brush");
            };
        }

        string? evidencePath = null;
        var photoName = Hint("No scale photo selected.");
        var choose = Button("Choose scale photo…", () =>
        {
            var dialog = new OpenFileDialog { Filter = "Images (JPEG, PNG)|*.jpg;*.jpeg;*.png" };
            if (dialog.ShowDialog(this) == true)
            {
                evidencePath = dialog.FileName;
                photoName.Text = $"📷  {System.IO.Path.GetFileName(dialog.FileName)}";
            }
            return Task.CompletedTask;
        }, "SecondaryButton");
        choose.Margin = new Thickness(0, 12, 0, 0);
        actions.Children.Add(choose);
        actions.Children.Add(photoName);

        actions.Children.Add(Wide(Button("Submit measured weight", () => RunAsync(actions, async () =>
        {
            decimal kg = Number(weight, positive: true);
            if (!donation && kg * rate < fee)
                throw new InvalidOperationException(
                    $"At {Kg(kg)} the material is worth {Rp(kg * rate)}, which is below the agreed pickup fee of {Rp(fee)}. " +
                    "Talk to the producer before submitting. ABAH can't record a negative payout.");
            var path = evidencePath ?? throw new InvalidOperationException("Choose a scale photo first.");
            await using var file = File.OpenRead(path);
            if (file.Length is < 8 or > 5_000_000)
                throw new InvalidOperationException("Choose a JPEG or PNG under 5 MB.");
            var image = new byte[(int)file.Length];
            await file.ReadExactlyAsync(image);
            if (!(image[0] == 255 && image[1] == 216)
                && !image.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
                throw new InvalidOperationException("Choose a valid JPEG or PNG.");
            await SaveAsync("""
                UPDATE workflow_offers SET status='Review',actual_kg=@p2,evidence=@p3
                WHERE id=@p0 AND collector_id=@p1 AND status IN ('Collected','Correction')
                  AND @p2 * rate >= fee
                """, id, Collector(), kg, image);
        }, "Weight submitted. The producer will review it.", id))));
    }

    private void AddWhatsApp(StackPanel actions, string collector)
    {
        var number = Environment.GetEnvironmentVariable("ABAH_DEMO_COLLECTOR_WHATSAPP")?.Trim();
        if (collector != "Melati Waste Bank" || number is null
            || !System.Text.RegularExpressions.Regex.IsMatch(number, @"\A[1-9][0-9]{7,14}\z"))
            return;
        var chat = Button("💬  Chat with Melati Waste Bank on WhatsApp", () =>
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo($"https://wa.me/{number}") { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                Notify("Could not open WhatsApp in the default browser.", Tone.Error);
            }
            return Task.CompletedTask;
        }, "SecondaryButton");
        chat.Margin = new Thickness(0, 10, 0, 0);
        actions.Children.Add(chat);
    }

    private async Task ShowPhotoAsync(int id)
    {
        try
        {
            if (await ScalarAsync("SELECT evidence FROM workflow_offers WHERE id=@p0 AND (@p1=0 OR collector_id=@p1)", id, _collector) is not byte[] bytes)
                throw new InvalidOperationException("No photo is available yet.");
            using var stream = new MemoryStream(bytes);
            var bitmap = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            new Window
            {
                Owner = this, Title = $"Scale photo — pickup #{id}", Width = 720, Height = 560,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = Hex("#FF1B2A24"),
                Content = new Image { Source = bitmap, Stretch = Stretch.Uniform, Margin = new Thickness(16) }
            }.ShowDialog();
        }
        catch (Exception ex) when (Handled(ex) || ex is NotSupportedException or FileFormatException)
        {
            Notify(ex is NotSupportedException or FileFormatException ? "The stored photo couldn't be opened." : Error(ex), Tone.Error);
        }
    }

    // ---- Impact

    private async Task<UIElement> BuildImpactAsync()
    {
        var rows = await QueryAsync(ImpactSql, _collector, ListingOwner);
        var root = new StackPanel();
        decimal total = rows.Cast<DataRowView>().Sum(r => Convert.ToDecimal(r["Completed kg"]));
        long pickups = rows.Cast<DataRowView>().Sum(r => Convert.ToInt64(r["Completed pickups"]));

        var tiles = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, -12, 10) };
        tiles.Children.Add(StatTile("♻", Kg(total), "Verified material recovered", "#22885F", "#E3F4EC", () => Task.CompletedTask));
        tiles.Children.Add(StatTile("✓", pickups.ToString(Inv), "Completed pickups", "#2563EB", "#E6F0FF", () => GoToAsync(3)));
        tiles.Children.Add(StatTile("▦", rows.Count.ToString(Inv), "Material types", "#6D4AFF", "#EFEAFF", () => Task.CompletedTask));
        root.Children.Add(tiles);

        root.Children.Add(SectionHeader("By material", "Counted after receipt (trade) or weight confirmation (donation)"));
        if (rows.Count == 0)
        {
            root.Children.Add(Card(EmptyState("★", "No completed collections yet", "Verified weight appears here after a pickup is completed.")));
            return root;
        }

        var bars = new StackPanel();
        decimal max = rows.Cast<DataRowView>().Max(r => Convert.ToDecimal(r["Completed kg"]));
        string[] colors = ["#2EA373", "#3B82F6", "#7C5CFF", "#E8A13A", "#EF5A78"];
        int i = 0;
        foreach (DataRowView row in rows)
        {
            decimal kg = Convert.ToDecimal(row["Completed kg"]);
            var line = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
            long count = Convert.ToInt64(row["Completed pickups"]);
            var value = new TextBlock { Text = $"{Kg(kg)}  ·  {count} {(count == 1 ? "pickup" : "pickups")}", Foreground = Res("MutedBrush"), FontSize = 12.5 };
            DockPanel.SetDock(value, Dock.Right);
            line.Children.Add(value);
            line.Children.Add(new TextBlock { Text = S(row, "Material"), FontWeight = FontWeights.SemiBold, Foreground = Res("InkBrush"), FontSize = 13.5 });
            bars.Children.Add(line);
            var track = new Grid { Height = 10, Margin = new Thickness(0, 0, 0, 16) };
            double share = max == 0 ? 0 : (double)(kg / max);
            track.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(share, 0.02), GridUnitType.Star) });
            track.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(1 - share, 0.0001), GridUnitType.Star) });
            var back = new Border { Background = Res("LineBrush"), CornerRadius = new CornerRadius(5) };
            Grid.SetColumnSpan(back, 2);
            track.Children.Add(back);
            track.Children.Add(new Border { Background = Hex(colors[i++ % colors.Length]), CornerRadius = new CornerRadius(5) });
            bars.Children.Add(track);
        }
        root.Children.Add(Card(bars));
        return root;
    }

    // ---- Settings

    private UIElement BuildSettings()
    {
        var root = new StackPanel { MaxWidth = 720, HorizontalAlignment = HorizontalAlignment.Left };

        var role = new StackPanel();
        if (_session.IsDemo)
        {
            role.Children.Add(Heading("Demo mode", $"You are acting as {RoleName}."));
            role.Children.Add(Hint("Switch roles with the “Acting as” selector at the top right. Producer publishes material and approves each step; a collector proposes pickups, collects, weighs and pays. Demo roles are shared by everyone, so use “Exit demo” and create an account to keep your own listings."));
        }
        else
        {
            role.Children.Add(Heading("Your account", $"Signed in as {_session.DisplayName} ({(_session.Role == Models.AccountRole.Collector ? "collector" : "producer")})."));
            role.Children.Add(Hint(_session.Role == Models.AccountRole.Collector
                ? "You can find material from every producer, propose pickups, collect, weigh and pay."
                : "Only you see your listings and approve their pickups. Collectors see the material, weight, mode and area."));
        }
        root.Children.Add(Card(role));
        root.Children.Add(Spacer(14));

        var db = new StackPanel();
        var resolved = Data.ConnectionConfig.Resolve();
        db.Children.Add(Heading("Database connection", $"Source: {Data.ConnectionConfig.Source}. The password is never shown."));
        try
        {
            var cs = new NpgsqlConnectionStringBuilder(resolved ?? "");
            db.Children.Add(Facts([("Host", Or(cs.Host ?? "", "Not set")), ("Port", cs.Port.ToString(Inv)), ("Database", Or(cs.Database ?? "", "Not set")), ("User", Or(cs.Username ?? "", "Not set")), ("SSL", cs.SslMode.ToString())]));
        }
        catch (ArgumentException)
        {
            db.Children.Add(Callout("The connection setting can't be read. Check the README.", Tone.Error));
        }
        root.Children.Add(Card(db));
        root.Children.Add(Spacer(14));

        var about = new StackPanel();
        about.Children.Add(Heading("About ABAH", "Aplikasi Penukar Limbah: recyclable material exchange."));
        about.Children.Add(Hint("Place search: Open-Meteo Geocoding API (GeoNames data). Map preview: © OpenStreetMap contributors."));
        root.Children.Add(Card(about));
        return root;
    }

    // ---------------------------------------------------------------- Layout building blocks

    /// <summary>List of selectable cards on the left, details for the selection on the right.</summary>
    private UIElement MasterDetail(DataView rows, Func<DataRowView, UIElement> card, Func<DataRowView?, UIElement> detail,
        string emptyTitle, string emptyBody, bool rebuildOnSelect = true, bool search = false,
        Func<DataRowView, bool>? prefer = null, FrameworkElement? emptyAction = null)
    {
        var empty = EmptyState("○", emptyTitle, emptyBody);
        if (emptyAction is not null)
        {
            var wrapped = new StackPanel();
            wrapped.Children.Add(empty);
            emptyAction.Margin = new Thickness(0, 12, 0, 0);
            emptyAction.HorizontalAlignment = HorizontalAlignment.Left;
            wrapped.Children.Add(emptyAction);
            empty = wrapped;
        }
        var grid = new Grid { Margin = new Thickness(28, 16, 28, 24) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 300 });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 360, MaxWidth = 460 });

        var left = new DockPanel();
        var list = new ListBox { Style = (Style)FindResource("CardList"), ItemContainerStyle = (Style)FindResource("CardItem") };
        var count = new TextBlock { Foreground = Res("MutedBrush"), FontSize = 12.5, Margin = new Thickness(2, 0, 0, 10) };
        void Count(int visible) => count.Text = $"{visible} {(visible == 1 ? "item" : "items")}";
        Count(rows.Count);

        if (search && rows.Count > 0)
        {
            var (box, input) = SearchBox("Search material or area…");
            box.Margin = new Thickness(0, 0, 8, 10);
            DockPanel.SetDock(box, Dock.Top);
            left.Children.Add(box);
            input.TextChanged += (_, _) =>
            {
                var term = input.Text.Trim();
                int visible = 0;
                foreach (ListBoxItem item in list.Items)
                {
                    var row = (DataRowView)item.Tag;
                    bool match = term.Length == 0
                        || S(row, "Material").Contains(term, StringComparison.OrdinalIgnoreCase)
                        || S(row, "Area").Contains(term, StringComparison.OrdinalIgnoreCase);
                    item.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
                    if (match) visible++;
                }
                Count(visible);
            };
        }
        DockPanel.SetDock(count, Dock.Top);
        left.Children.Add(count);

        foreach (DataRowView row in rows)
            list.Items.Add(new ListBoxItem { Tag = row, Content = card(row) });
        left.Children.Add(rows.Count == 0 ? Card(empty) : list);
        grid.Children.Add(left);

        var detailHost = new ContentControl { Focusable = false, Content = detail(null) };
        var right = new Border
        {
            Style = (Style)FindResource("Card"), VerticalAlignment = VerticalAlignment.Top, Padding = new Thickness(0),
            Child = new ScrollViewer { Content = new Border { Padding = new Thickness(22), Child = detailHost }, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        };
        Grid.SetColumn(right, 2);
        grid.Children.Add(right);

        if (rebuildOnSelect)
        {
            list.SelectionChanged += (_, _) =>
                detailHost.Content = detail(list.SelectedItem is ListBoxItem item ? (DataRowView)item.Tag : null);
            var items = list.Items.Cast<ListBoxItem>().ToList();
            var focus = items.FirstOrDefault(i => _focusId is int f && Convert.ToInt32(((DataRowView)i.Tag)["ID"]) == f)
                        ?? (prefer is null ? null : items.FirstOrDefault(i => prefer((DataRowView)i.Tag)))
                        ?? items.FirstOrDefault();
            if (focus is not null)
            {
                list.SelectedItem = focus;
                list.Loaded += (_, _) => list.ScrollIntoView(focus);
            }
        }
        return grid;
    }

    private UIElement Timeline(string status, bool donation)
    {
        string[] steps = donation
            ? ["Offer", "Scheduled", "Collected", "Weighed", "Done"]
            : ["Offer", "Scheduled", "Collected", "Weighed", "Verified", "Paid", "Done"];
        int current = status switch
        {
            "Scheduled" => 1, "Collected" => 2, "Review" or "Correction" => 3,
            "Verified" => 4, "Recorded" => 5, "Completed" => steps.Length - 1, _ => 0
        };
        bool finished = status == "Completed";
        var grid = new UniformGrid { Columns = steps.Length, Rows = 1, Margin = new Thickness(-6, 18, -6, 16) };
        for (int i = 0; i < steps.Length; i++)
        {
            bool done = i < current || finished;
            bool now = i == current && !finished;
            var cell = new Grid();
            cell.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
            cell.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            cell.ColumnDefinitions.Add(new ColumnDefinition());
            cell.ColumnDefinitions.Add(new ColumnDefinition());
            if (i > 0) cell.Children.Add(Line(0, i <= current || finished));
            if (i < steps.Length - 1) cell.Children.Add(Line(1, i < current || finished));

            var warn = now && status == "Correction";
            var dot = new Border
            {
                Width = 24, Height = 24, CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(2),
                Background = done ? Res("GreenBrush") : Brushes.White,
                BorderBrush = done ? Res("GreenBrush") : warn ? Hex("#E8A13A") : now ? Res("GreenBrush") : Hex("#D3DED8"),
                Child = new TextBlock
                {
                    Text = done ? "✓" : warn ? "!" : (i + 1).ToString(Inv), FontSize = 11, FontWeight = FontWeights.Bold,
                    Foreground = done ? Brushes.White : warn ? Hex("#B7791F") : now ? Res("Green600Brush") : Res("MutedBrush"),
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                }
            };
            Grid.SetColumnSpan(dot, 2);
            cell.Children.Add(dot);
            var label = new TextBlock
            {
                Text = steps[i], FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 5, 0, 0),
                Foreground = done || now ? Res("InkBrush") : Res("MutedBrush"), FontWeight = now ? FontWeights.SemiBold : FontWeights.Normal
            };
            Grid.SetRow(label, 1);
            Grid.SetColumnSpan(label, 2);
            cell.Children.Add(label);
            grid.Children.Add(cell);
        }
        return grid;

        UIElement Line(int column, bool active)
        {
            var line = new Rectangle { Height = 2, Fill = active ? Res("GreenBrush") : Hex("#D3DED8"), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(line, column);
            return line;
        }
    }

    private static readonly Dictionary<string, (string Fg, string Bg)> PillColors = new()
    {
        ["Pending"] = ("#8A6D00", "#FBF1D6"),
        ["Scheduled"] = ("#1D4ED8", "#E6F0FF"),
        ["Collected"] = ("#5B3FE0", "#EFEAFF"),
        ["Review"] = ("#B45309", "#FDEBD3"),
        ["Correction"] = ("#BE123C", "#FDE4EA"),
        ["Verified"] = ("#14633F", "#DDF3E8"),
        ["Recorded"] = ("#0F766E", "#DDF3F0"),
        ["Completed"] = ("#43524C", "#EAEFED"),
        ["Trade"] = ("#1D4ED8", "#E6F0FF"),
        ["Donation"] = ("#5B3FE0", "#EFEAFF")
    };

    private static readonly Dictionary<string, string> StatusLabels = new()
    {
        ["Review"] = "Weight review",
        ["Correction"] = "Correction requested",
        ["Recorded"] = "Payment recorded"
    };

    private static Border Pill(string value)
    {
        var (fg, bg) = PillColors.GetValueOrDefault(value, ("#43524C", "#EAEFED"));
        return Chip(StatusLabels.GetValueOrDefault(value, value), fg, bg);
    }

    private static Border Chip(string text, string fg, string bg) => new()
    {
        CornerRadius = new CornerRadius(999), Padding = new Thickness(10, 3, 10, 4), Background = Hex(bg),
        VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(8, 0, 0, 0),
        Child = new TextBlock { Text = text, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Hex(fg) }
    };

    private Border Callout(string text, Tone tone, string? lead = null)
    {
        var (fg, bg, border) = ToneColors(tone);
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Foreground = Hex(fg) };
        if (lead is not null) block.Inlines.Add(new System.Windows.Documents.Run(lead + ": ") { FontWeight = FontWeights.Bold });
        block.Inlines.Add(new System.Windows.Documents.Run(text));
        return new Border
        {
            Background = Hex(bg), BorderBrush = Hex(border), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 4), Child = block
        };
    }

    private static (string Fg, string Bg, string Border) ToneColors(Tone tone) => tone switch
    {
        Tone.Success => ("#14533B", "#E3F4EC", "#BFE5D2"),
        Tone.Warning => ("#6B4E16", "#FBF4E4", "#F0DDB4"),
        Tone.Error => ("#9F1239", "#FDE8ED", "#F5C2CF"),
        _ => ("#33433D", "#EEF3F1", "#DCE5E1")
    };

    private void Notify(string text, Tone tone)
    {
        var (fg, bg, border) = ToneColors(tone);
        Banner.Background = Hex(bg);
        Banner.BorderBrush = Hex(border);
        BannerText.Foreground = BannerIcon.Foreground = Hex(fg);
        BannerIcon.Text = tone switch { Tone.Success => "✓", Tone.Error => "!", Tone.Warning => "!", _ => "i" };
        BannerText.Text = text;
        Banner.Visibility = Visibility.Visible;
    }

    private UIElement Facts(IEnumerable<(string Label, string Value)> facts)
    {
        var grid = new Grid { Margin = new Thickness(0, 4, 0, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        int r = 0;
        foreach (var (label, value) in facts)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var l = new TextBlock { Text = label, Foreground = Res("MutedBrush"), FontSize = 12.5, Margin = new Thickness(0, 5, 12, 5), TextWrapping = TextWrapping.Wrap };
            var v = new TextBlock { Text = value, Foreground = Res("InkBrush"), FontSize = 13, Margin = new Thickness(0, 5, 0, 5), TextWrapping = TextWrapping.Wrap };
            Grid.SetRow(l, r);
            Grid.SetRow(v, r);
            Grid.SetColumn(v, 1);
            grid.Children.Add(l);
            grid.Children.Add(v);
            r++;
        }
        return grid;
    }

    private UIElement EmptyState(string glyph, string title, string body)
    {
        var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(16, 28, 16, 28), MaxWidth = 360 };
        panel.Children.Add(new Border
        {
            Width = 48, Height = 48, CornerRadius = new CornerRadius(24), Background = Res("Green100Brush"), HorizontalAlignment = HorizontalAlignment.Center,
            Child = new TextBlock { Text = glyph, FontSize = 20, Foreground = Res("Green600Brush"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        });
        panel.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Res("InkBrush"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 4) });
        panel.Children.Add(new TextBlock { Text = body, FontSize = 13, Foreground = Res("MutedBrush"), TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
        return panel;
    }

    private (Border Box, TextBox Input) SearchBox(string hint)
    {
        var input = new TextBox { Padding = new Thickness(30, 6, 8, 6) };
        var placeholder = new TextBlock { Text = hint, Foreground = Res("MutedBrush"), FontSize = 13, IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(32, 0, 0, 0) };
        var icon = new TextBlock { Text = "⌕", FontSize = 15, Foreground = Res("MutedBrush"), IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(11, 0, 0, 1) };
        input.TextChanged += (_, _) => placeholder.Visibility = input.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        var grid = new Grid();
        grid.Children.Add(input);
        grid.Children.Add(placeholder);
        grid.Children.Add(icon);
        return (new Border { Child = grid }, input);
    }

    private UIElement SectionHeader(string title, string note)
    {
        var dock = new DockPanel { Margin = new Thickness(2, 12, 0, 10) };
        var right = new TextBlock { Text = note, Foreground = Res("MutedBrush"), FontSize = 12.5, VerticalAlignment = VerticalAlignment.Bottom };
        DockPanel.SetDock(right, Dock.Right);
        dock.Children.Add(right);
        dock.Children.Add(new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Res("InkBrush") });
        return dock;
    }

    private UIElement SectionLabel(string text) => new TextBlock
    {
        Text = text.ToUpperInvariant(), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Res("MutedBrush"), Margin = new Thickness(0, 22, 0, 4)
    };

    private UIElement Heading(string title, string subtitle)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 2) };
        panel.Children.Add(new TextBlock { Text = title, Style = (Style)FindResource("CardTitle"), FontSize = 18 });
        panel.Children.Add(new TextBlock { Text = subtitle, Style = (Style)FindResource("CardSubtitle"), TextWrapping = TextWrapping.Wrap });
        return panel;
    }

    private TextBlock Muted(string text) => new()
    {
        Text = text, Foreground = Res("MutedBrush"), FontSize = 12.5, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.Wrap
    };

    private TextBlock Hint(string text) => new()
    {
        Text = text, Foreground = Res("MutedBrush"), FontSize = 12, Margin = new Thickness(0, 5, 0, 0), TextWrapping = TextWrapping.Wrap
    };

    private static FrameworkElement Spacer(double height) => new() { Height = height };

    private static Button Wide(Button button)
    {
        button.HorizontalAlignment = HorizontalAlignment.Stretch;
        button.Margin = new Thickness(0, 14, 0, 0);
        return button;
    }

    private Border Card(UIElement content)
    {
        var card = new Border { Style = (Style)FindResource("Card"), Child = content };
        return card;
    }

    private UIElement Scroll(UIElement content) => new ScrollViewer
    {
        Content = new Border { Padding = new Thickness(28, 18, 28, 28), Child = content },
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto
    };

    // ---- Shared helpers (also used by MainWindow.Geocoding.cs)

    private static TextBlock Label(Panel parent, string text)
    {
        var label = new TextBlock
        {
            Text = text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0), FontSize = 12,
            Foreground = (Brush)Application.Current.FindResource("MutedBrush")
        };
        parent.Children.Add(label);
        return label;
    }

    private TextBox Field(Panel parent, string label, string value = "")
    {
        parent.Children.Add(new TextBlock { Text = label, Style = (Style)FindResource("FieldLabel") });
        var field = new TextBox { Text = value, Tag = label, MaxLength = 200 };
        AutomationPropertiesName(field, label);
        // Select existing text on entry so a default such as "0" is replaced by typing.
        field.GotKeyboardFocus += (_, _) => field.SelectAll();
        field.PreviewMouseLeftButtonDown += (_, e) =>
        {
            if (field.IsKeyboardFocusWithin) return;
            e.Handled = true;
            field.Focus();
        };
        parent.Children.Add(field);
        return field;
    }

    private static void AutomationPropertiesName(DependencyObject element, string name) =>
        System.Windows.Automation.AutomationProperties.SetName(element, name);

    private Button AddButton(Panel parent, string title, Func<Task> action, string style = "PrimaryButton")
    {
        var button = Button(title, action, style);
        button.Margin = new Thickness(0, 10, 0, 0);
        parent.Children.Add(button);
        return button;
    }

    private Button Button(string title, Func<Task> action, string style = "PrimaryButton")
    {
        var button = new Button { Content = title, HorizontalAlignment = HorizontalAlignment.Left, Style = (Style)FindResource(style) };
        button.Click += async (_, _) => await action();
        return button;
    }

    private int Collector() => _collector > 0 ? _collector :
        throw new InvalidOperationException("Choose a collector from the “Acting as” selector at the top right.");

    private static string Required(TextBox field) => string.IsNullOrWhiteSpace(field.Text)
        ? throw new InvalidOperationException($"Enter {field.Tag}.") : field.Text.Trim();

    private static decimal Number(TextBox field, bool positive = false)
    {
        if (!TryNumber(field.Text, out var value) || (positive && value == 0))
            throw new InvalidOperationException($"Enter a valid {field.Tag} with up to two decimal places. Use a dot for decimals, for example 12.50.");
        return value;
    }

    private static bool TryNumber(string text, out decimal value) =>
        decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, Inv, out value)
        && value <= 99_999_999 && value == decimal.Round(value, 2);

    private Brush Res(string key) => (Brush)FindResource(key);

    private static SolidColorBrush Hex(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    private static string S(DataRowView row, string column) => row[column]?.ToString() ?? "";
    private static string Or(string value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static string Rp(object? value) => value is null or DBNull ? "—"
        : (Convert.ToDecimal(value) < 0 ? "−Rp " : "Rp ") + Math.Abs(Convert.ToDecimal(value)).ToString("#,0.##", Inv);

    private static string Kg(object? value) => value is null or DBNull ? "—"
        : $"{Convert.ToDecimal(value).ToString("#,0.##", Inv)} kg";

    private static string When(object? value) => value is DateTime time
        ? time.ToString("ddd d MMM yyyy, HH:mm", Inv) + " WIB" : "—";
}
