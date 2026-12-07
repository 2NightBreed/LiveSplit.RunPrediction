using LiveSplit.Model;
using LiveSplit.Model.Comparisons;
using LiveSplit.Model.Input;
using LiveSplit.Options;
using LiveSplit.TimeFormatters;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace LiveSplit.UI.Components;

public partial class RunPredictionSettings : UserControl
{
    public CompositeHook Hook { get; set; }
    public Color TextColor { get; set; }
    public bool OverrideTextColor { get; set; }
    public Color SumOfBestTextColor { get; set; }
    public bool OverrideSumOfBestTextColor { get; set; }
    public Color TimeColor { get; set; }
    public bool OverrideTimeColor { get; set; }
    public Color SumOfBestTimeColor { get; set; }
    public bool OverrideSumOfBestTimeColor { get; set; }
    public TimeAccuracy Accuracy { get; set; }

    public Color BackgroundColor { get; set; }
    public Color BackgroundColor2 { get; set; }
    public GradientType BackgroundGradient { get; set; }
    public string GradientString
    {
        get => BackgroundGradient.ToString();
        set => BackgroundGradient = (GradientType)Enum.Parse(typeof(GradientType), value);
    }

    public string Comparison { get; set; }
    public LiveSplitState CurrentState { get; set; }
    public bool Display2Rows { get; set; }

    public LayoutMode Mode { get; set; }
    public KeyOrButton ShowSumOfBestKey { get; set; }
    public event EventHandler ShowSumOfBestKeyChanged;

    public RunPredictionSettings(LiveSplitState state, bool allowGamepads)
    {
        InitializeComponent();

        CurrentState = state;

        Hook = new CompositeHook(allowGamepads);
        ShowSumOfBestKey = new KeyOrButton(Keys.Home); // To-do: Investigate why ShowSumOfBestKey is not set here from default value, but similar elements in CounterComponent are.

        TextColor = Color.FromArgb(255, 255, 255);
        OverrideTextColor = false;
        SumOfBestTextColor = Color.FromArgb(255, 255, 255);
        OverrideSumOfBestTextColor = false;
        TimeColor = Color.FromArgb(255, 255, 255);
        OverrideTimeColor = false;
        SumOfBestTimeColor = Color.FromArgb(255, 255, 255);
        OverrideSumOfBestTimeColor = false;
        Accuracy = TimeAccuracy.Seconds;
        BackgroundColor = Color.Transparent;
        BackgroundColor2 = Color.Transparent;
        BackgroundGradient = GradientType.Plain;
        Comparison = "Current Comparison";
        Display2Rows = false;

        chkOverrideTextColor.DataBindings.Add("Checked", this, "OverrideTextColor", false, DataSourceUpdateMode.OnPropertyChanged);
        btnTextColor.DataBindings.Add("BackColor", this, "TextColor", false, DataSourceUpdateMode.OnPropertyChanged);
        chkOverrideSumOfBestTextColor.DataBindings.Add("Checked", this, "OverrideSumOfBestTextColor", false, DataSourceUpdateMode.OnPropertyChanged);
        btnSumOfBestTextColor.DataBindings.Add("BackColor", this, "SumOfBestTextColor", false, DataSourceUpdateMode.OnPropertyChanged);
        chkOverrideTimeColor.DataBindings.Add("Checked", this, "OverrideTimeColor", false, DataSourceUpdateMode.OnPropertyChanged);
        btnTimeColor.DataBindings.Add("BackColor", this, "TimeColor", false, DataSourceUpdateMode.OnPropertyChanged);
        chkOverrideSumOfBestTimeColor.DataBindings.Add("Checked", this, "OverrideSumOfBestTimeColor", false, DataSourceUpdateMode.OnPropertyChanged);
        btnSumOfBestTimeColor.DataBindings.Add("BackColor", this, "SumOfBestTimeColor", false, DataSourceUpdateMode.OnPropertyChanged);

        cmbGradientType.SelectedIndexChanged += cmbGradientType_SelectedIndexChanged;
        cmbGradientType.DataBindings.Add("SelectedItem", this, "GradientString", false, DataSourceUpdateMode.OnPropertyChanged);
        btnColor1.DataBindings.Add("BackColor", this, "BackgroundColor", false, DataSourceUpdateMode.OnPropertyChanged);
        btnColor2.DataBindings.Add("BackColor", this, "BackgroundColor2", false, DataSourceUpdateMode.OnPropertyChanged);
        cmbComparison.SelectedIndexChanged += cmbComparison_SelectedIndexChanged;
        cmbComparison.DataBindings.Add("SelectedItem", this, "Comparison", false, DataSourceUpdateMode.OnPropertyChanged);

        rdoSeconds.CheckedChanged += rdoSeconds_CheckedChanged;
        rdoHundredths.CheckedChanged += rdoHundredths_CheckedChanged;

        chkOverrideTextColor.CheckedChanged += chkOverrideTextColor_CheckedChanged;
        chkOverrideSumOfBestTextColor.CheckedChanged += chkOverrideSumOfBestTextColor_CheckedChanged;
        chkOverrideTimeColor.CheckedChanged += chkOverrideTimeColor_CheckedChanged;
        chkOverrideSumOfBestTimeColor.CheckedChanged += chkOverrideSumOfBestTimeColor_CheckedChanged;

        RegisterHotKeys();
    }

    private void chkOverrideTimeColor_CheckedChanged(object sender, EventArgs e)
    {
        label2.Enabled = btnTimeColor.Enabled = chkOverrideTimeColor.Checked;
    }

    private void chkOverrideTextColor_CheckedChanged(object sender, EventArgs e)
    {
        label1.Enabled = btnTextColor.Enabled = chkOverrideTextColor.Checked;
    }

    private void chkOverrideSumOfBestTextColor_CheckedChanged(object sender, EventArgs e)
    {
        lblSumOfBestTextColor.Enabled = btnSumOfBestTextColor.Enabled = chkOverrideSumOfBestTextColor.Checked;
    }

    private void chkOverrideSumOfBestTimeColor_CheckedChanged(object sender, EventArgs e)
    {
        lblSumOfBestTimeColor.Enabled = btnSumOfBestTimeColor.Enabled = chkOverrideSumOfBestTimeColor.Checked;
    }

    private void cmbComparison_SelectedIndexChanged(object sender, EventArgs e)
    {
        Comparison = cmbComparison.SelectedItem.ToString();
        lblShowSoBHotkey.Enabled = txtShowSoBHotkey.Enabled = chkOverrideSumOfBestTextColor.Enabled = lblSumOfBestTextColor.Enabled = btnSumOfBestTextColor.Enabled = chkOverrideSumOfBestTimeColor.Enabled =btnSumOfBestTimeColor.Enabled = lblSumOfBestTimeColor.Enabled = (Comparison == "Current Comparison" && CurrentState.CurrentComparison.Equals(Run.PersonalBestComparisonName) || CurrentState.CurrentComparison.Equals(BestSegmentsComparisonGenerator.ComparisonName) || CurrentState.CurrentComparison.Equals(WorstSegmentsComparisonGenerator.ComparisonName) || CurrentState.CurrentComparison.Equals(AverageSegmentsComparisonGenerator.ComparisonName)) || Comparison == Run.PersonalBestComparisonName || Comparison == BestSegmentsComparisonGenerator.ComparisonName || Comparison == WorstSegmentsComparisonGenerator.ComparisonName || Comparison == AverageSegmentsComparisonGenerator.ComparisonName;
    }

    private void RunPredictionSettings_Load(object sender, EventArgs e)
    {
        chkOverrideTextColor_CheckedChanged(null, null);
        chkOverrideTimeColor_CheckedChanged(null, null);
        cmbComparison.Items.Clear();
        cmbComparison.Items.Add("Current Comparison");
        cmbComparison.Items.AddRange(CurrentState.Run.Comparisons.Where(x => x is not BestSplitTimesComparisonGenerator.ComparisonName and not NoneComparisonGenerator.ComparisonName).ToArray());
        if (!cmbComparison.Items.Contains(Comparison))
        {
            cmbComparison.Items.Add(Comparison);
        }

        rdoSeconds.Checked = Accuracy == TimeAccuracy.Seconds;
        rdoTenths.Checked = Accuracy == TimeAccuracy.Tenths;
        rdoHundredths.Checked = Accuracy == TimeAccuracy.Hundredths;
        rdoMilliseconds.Checked = Accuracy == TimeAccuracy.Milliseconds;
        if (Mode == LayoutMode.Horizontal)
        {
            chkTwoRows.Enabled = false;
            chkTwoRows.DataBindings.Clear();
            chkTwoRows.Checked = true;
        }
        else
        {
            chkTwoRows.Enabled = true;
            chkTwoRows.DataBindings.Clear();
            chkTwoRows.DataBindings.Add("Checked", this, "Display2Rows", false, DataSourceUpdateMode.OnPropertyChanged);
        }
    }

    private void cmbGradientType_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnColor1.Visible = cmbGradientType.SelectedItem.ToString() != "Plain";
        btnColor2.DataBindings.Clear();
        btnColor2.DataBindings.Add("BackColor", this, btnColor1.Visible ? "BackgroundColor2" : "BackgroundColor", false, DataSourceUpdateMode.OnPropertyChanged);
        GradientString = cmbGradientType.SelectedItem.ToString();
    }

    private void rdoHundredths_CheckedChanged(object sender, EventArgs e)
    {
        UpdateAccuracy();
    }

    private void rdoTenths_CheckedChanged(object sender, EventArgs e)
    {
        UpdateAccuracy();
    }

    private void rdoSeconds_CheckedChanged(object sender, EventArgs e)
    {
        UpdateAccuracy();
    }

    private void rdoMilliseconds_CheckedChanged(object sender, EventArgs e)
    {
        UpdateAccuracy();
    }

    private void UpdateAccuracy()
    {
        Accuracy =
            rdoSeconds.Checked ? TimeAccuracy.Seconds
            : rdoTenths.Checked ? TimeAccuracy.Tenths
            : rdoHundredths.Checked ? TimeAccuracy.Hundredths
            : TimeAccuracy.Milliseconds;
    }

    public void SetSettings(XmlNode node)
    {
        var element = (XmlElement)node;
        TextColor = SettingsHelper.ParseColor(element["TextColor"]);
        OverrideTextColor = SettingsHelper.ParseBool(element["OverrideTextColor"]);
        SumOfBestTextColor = SettingsHelper.ParseColor(element["SumOfBestTextColor"]);
        OverrideSumOfBestTextColor = SettingsHelper.ParseBool(element["OverrideSumOfBestTextColor"]);
        TimeColor = SettingsHelper.ParseColor(element["TimeColor"]);
        OverrideTimeColor = SettingsHelper.ParseBool(element["OverrideTimeColor"]);
        SumOfBestTimeColor = SettingsHelper.ParseColor(element["SumOfBestTimeColor"]);
        OverrideSumOfBestTimeColor = SettingsHelper.ParseBool(element["OverrideSumOfBestTimeColor"]);
        Accuracy = SettingsHelper.ParseEnum<TimeAccuracy>(element["Accuracy"]);
        BackgroundColor = SettingsHelper.ParseColor(element["BackgroundColor"]);
        BackgroundColor2 = SettingsHelper.ParseColor(element["BackgroundColor2"]);
        GradientString = SettingsHelper.ParseString(element["BackgroundGradient"]);
        Comparison = SettingsHelper.ParseString(element["Comparison"]);
        Display2Rows = SettingsHelper.ParseBool(element["Display2Rows"], false);
        XmlElement showSumOfBestElement = element["ShowSumOfBestKey"];
        ShowSumOfBestKey = string.IsNullOrEmpty(showSumOfBestElement?.InnerText)
            ? null
            : new KeyOrButton(showSumOfBestElement.InnerText); // To-do: Investigate why showSumOfBestElement is null here, but similar elements in CounterComponent are not.
        txtShowSoBHotkey.Text = FormatKey(ShowSumOfBestKey);

        RegisterHotKeys();
    }

    public XmlNode GetSettings(XmlDocument document)
    {
        XmlElement parent = document.CreateElement("Settings");
        CreateSettingsNode(document, parent);
        return parent;
    }

    public int GetSettingsHashCode()
    {
        return CreateSettingsNode(null, null);
    }

    private int CreateSettingsNode(XmlDocument document, XmlElement parent)
    {
        return SettingsHelper.CreateSetting(document, parent, "Version", "1.4") ^
        SettingsHelper.CreateSetting(document, parent, "TextColor", TextColor) ^
        SettingsHelper.CreateSetting(document, parent, "OverrideTextColor", OverrideTextColor) ^
        SettingsHelper.CreateSetting(document, parent, "SumOfBestTextColor", SumOfBestTextColor) ^
        SettingsHelper.CreateSetting(document, parent, "OverrideSumOfBestTextColor", OverrideSumOfBestTextColor) ^
        SettingsHelper.CreateSetting(document, parent, "TimeColor", TimeColor) ^
        SettingsHelper.CreateSetting(document, parent, "OverrideTimeColor", OverrideTimeColor) ^
        SettingsHelper.CreateSetting(document, parent, "OverrideSumOfBestTimeColor", OverrideSumOfBestTimeColor) ^
        SettingsHelper.CreateSetting(document, parent, "SumOfBestTimeColor", SumOfBestTimeColor) ^
        SettingsHelper.CreateSetting(document, parent, "Accuracy", Accuracy) ^
        SettingsHelper.CreateSetting(document, parent, "BackgroundColor", BackgroundColor) ^
        SettingsHelper.CreateSetting(document, parent, "BackgroundColor2", BackgroundColor2) ^
        SettingsHelper.CreateSetting(document, parent, "BackgroundGradient", BackgroundGradient) ^
        SettingsHelper.CreateSetting(document, parent, "Comparison", Comparison) ^
        SettingsHelper.CreateSetting(document, parent, "Display2Rows", Display2Rows) ^
        SettingsHelper.CreateSetting(document, parent, "ShowSumOfBestKey", ShowSumOfBestKey);
    }

    private void ColorButtonClick(object sender, EventArgs e)
    {
        SettingsHelper.ColorButtonClick((Button)sender, this);
    }

    private void txtShowSoBHotkey_Enter(object sender, EventArgs e)
    {
        SetHotkeyHandlers((TextBox)sender, x => ShowSumOfBestKey = x);
        ShowSumOfBestKeyChanged(this, EventArgs.Empty);
    }

    private void SetHotkeyHandlers(TextBox txtBox, Action<KeyOrButton> keySetCallback)
    {
        string oldText = txtBox.Text;
        txtBox.Text = "Set Hotkey...";
        txtBox.Select(0, 0);

        KeyEventHandler handlerDown = null;
        KeyEventHandler handlerUp = null;
        EventHandler leaveHandler = null;
        EventHandlerT<GamepadButton> gamepadButtonPressed = null;
        void unregisterEvents()
        {
            txtBox.KeyDown -= handlerDown;
            txtBox.KeyUp -= handlerUp;
            txtBox.Leave -= leaveHandler;
            Hook.AnyGamepadButtonPressed -= gamepadButtonPressed;
        }

        handlerDown = (s, x) =>
        {
            KeyOrButton keyOrButton = x.KeyCode == Keys.Escape ? null : new KeyOrButton(x.KeyCode | x.Modifiers);

            if (x.KeyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu)
            {
                return;
            }

            keySetCallback(keyOrButton);
            unregisterEvents();
            txtBox.Select(0, 0);
            txtBox.Text = FormatKey(keyOrButton);
            RegisterHotKeys();
        };

        handlerUp = (s, x) =>
        {
            KeyOrButton keyOrButton = x.KeyCode == Keys.Escape ? null : new KeyOrButton(x.KeyCode | x.Modifiers);

            if (x.KeyCode is not Keys.ControlKey and not Keys.ShiftKey and not Keys.Menu)
            {
                return;
            }

            keySetCallback(keyOrButton);
            unregisterEvents();
            txtBox.Select(0, 0);
            txtBox.Text = FormatKey(keyOrButton);
            RegisterHotKeys();
        };

        leaveHandler = (s, x) =>
        {
            unregisterEvents();
            txtBox.Text = oldText;
        };

        gamepadButtonPressed = (s, x) =>
        {
            var key = new KeyOrButton(x);
            keySetCallback(key);
            unregisterEvents();

            Action keyOrButton = () =>
            {
                txtBox.Select(0, 0);
                txtBox.Text = FormatKey(key);
                RegisterHotKeys();
            };

            if (InvokeRequired)
            {
                Invoke(keyOrButton);
            }
            else
            {
                keyOrButton();
            }
        };

        txtBox.KeyDown += handlerDown;
        txtBox.KeyUp += handlerUp;
        txtBox.Leave += leaveHandler;
        Hook.AnyGamepadButtonPressed += gamepadButtonPressed;
    }

    private void RegisterHotKeys()
    {
        txtShowSoBHotkey.Text = FormatKey(ShowSumOfBestKey);

        try
        {
            UnregisterAllHotkeys(Hook);

            if (ShowSumOfBestKey != null) // To-do: Investigate why ShowSumOfBestKey is null here, but similar elements in CounterComponent are not.
            {
                Hook.RegisterHotKey(ShowSumOfBestKey);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }

    public void UnregisterAllHotkeys(CompositeHook hook)
    {
        hook.UnregisterAllHotkeys();
        HotkeyHook.Instance.UnregisterAllHotkeys();
    }

    private string FormatKey(KeyOrButton key)
    {
        if (key == null)
        {
            return "None";
        }

        string str = key.ToString();
        if (key.IsButton)
        {
            int length = str.LastIndexOf(' ');
            if (length != -1)
            {
                str = str[..length];
            }
        }

        return str;
    }

    private void txtShowSoBHotkey_KeyDown(object sender, KeyEventArgs e)
    {
        e.SuppressKeyPress = true;
    }
}
