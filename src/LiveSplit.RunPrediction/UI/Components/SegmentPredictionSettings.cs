using LiveSplit.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LiveSplit.UI.Components;

public partial class SegmentPredictionSettings : UserControl
{
    private static readonly Regex _subsplitRegex = new(@"^{(.+)}\s*(.+)$", RegexOptions.Compiled);
    private bool _updatingSegmentPredictionItems;

    public string SegmentName
    {
        get
        {
            if (CurrentState?.Run == null || Data.SplitIndex < 0 || Data.SplitIndex >= CurrentState.Run.Count)
            {
                return "";
            }

            var segmentName = CurrentState.Run[Data.SplitIndex].Name;
            var subsplitMatch = _subsplitRegex.Match(segmentName);
            if (subsplitMatch.Success)
            {
                return subsplitMatch.Groups[2].Value;
            }

            return GetSegmentDisplayName(segmentName);
        }
        set => Data.SplitIndex = FindSplitIndex(CurrentState, value);
    }
    public string DisplayText
    {
        get => Data.DisplayText;
        set => Data.DisplayText = value;
    }

    public string SegmentDisplayText
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(DisplayText))
            {
                return DisplayText;
            }

            var segmentName = CurrentState.Run[Data.SplitIndex].Name;
            var lastSubsplitMatch = _subsplitRegex.Match(segmentName);
            if (lastSubsplitMatch.Success)
            {
                if (Settings.HeaderSplits)
                {
                    return lastSubsplitMatch.Groups[1].Value;
                }
                else
                {
                    return lastSubsplitMatch.Groups[2].Value;
                }
            }

            var trimmedSegment = segmentName.StartsWith("-") ? segmentName[1..].Trim() : segmentName;
            return trimmedSegment;
        }
    }

    public IEnumerable<string> SegmentDisplayTextAbbreviations
    {
        get
        {
            if (!Settings.UseAbbreviations || !string.IsNullOrWhiteSpace(DisplayText))
            {
                return [];
            }

            return SegmentDisplayText.GetAbbreviations();
        }
    }
    
    public int SplitIndex => Data.SplitIndex;
    public bool HasSelectedSegment => CurrentState?.Run != null && SplitIndex >= 0 && SplitIndex < CurrentState.Run.Count;

    public SegmentPredictionData Data;
    protected LiveSplitState CurrentState { get; set; }
    protected RunPredictionSettings Settings { get; set; }
    protected IList<SegmentPredictionSettings> SegmentPredictionList { get; set; }

    protected int PredictionIndex => SegmentPredictionList.IndexOf(this);
    protected int TotalPredictions => SegmentPredictionList.Count;

    public event EventHandler SegmentPredictionRemoved;
    public event EventHandler SegmentSelectionChanged;

    public SegmentPredictionSettings(LiveSplitState state, int splitIndex, string segmentDisplayText, IList<SegmentPredictionSettings> segmentPredictionsList, RunPredictionSettings settings)
    {
        InitializeComponent();

        Data = new SegmentPredictionData(splitIndex, segmentDisplayText);

        CurrentState = state;
        SegmentPredictionList = segmentPredictionsList;
        Settings = settings;
    }

    public static int FindSplitIndex(LiveSplitState state, string segmentName)
    {
        if (state?.Run == null)
        {
            return -1;
        }

        for (var i = 0; i < state.Run.Count; i++)
        {
            if (segmentName == GetSegmentDisplayName(state.Run[i].Name))
            {
                return i;
            }
        }

        return -1;
    }

    private static string GetSegmentDisplayName(string segmentName)
    {
        if (segmentName.StartsWith("-"))
        {
            segmentName = segmentName.Substring(1).TrimEnd();
        }

        var subsplitMatch = _subsplitRegex.Match(segmentName);
        if (subsplitMatch.Success)
        {
            segmentName = $"{subsplitMatch.Groups[1].Value} / {subsplitMatch.Groups[2].Value}";
        }

        return segmentName;
    }

    private void SegmentPredictionSettings_Load(object sender, EventArgs e)
    {
        UpdateSegmentPredictionItems();

        txtDisplayText.DataBindings.Clear();
        txtDisplayText.DataBindings.Add("Text", this, "DisplayText", false, DataSourceUpdateMode.OnPropertyChanged);
    }

    public void UpdateEnabledButtons()
    {
        btnRemoveSegment.Enabled = PredictionIndex == TotalPredictions - 1 && HasSelectedSegment;

        var nextPrediction = SegmentPredictionList.ElementAtOrDefault(PredictionIndex + 1);
        cmbSegment.Enabled = nextPrediction == null || !nextPrediction.HasSelectedSegment;
    }

    internal void UpdateSegmentPredictionItems()
    {
        _updatingSegmentPredictionItems = true;
        try
        {
            cmbSegment.DataBindings.Clear();
            cmbSegment.Items.Clear();

            if (CurrentState != null && TotalPredictions > 0)
            {
                var firstSegmentIndex = GetFirstSegmentIndex();

                for (var i = firstSegmentIndex; i < CurrentState.Run.Count; i++)
                {
                    cmbSegment.Items.Add(GetSegmentDisplayName(CurrentState.Run[i].Name));
                }

                var selectedIndex = SplitIndex - firstSegmentIndex;
                if (selectedIndex >= 0 && selectedIndex < cmbSegment.Items.Count)
                {
                    cmbSegment.SelectedIndex = selectedIndex;
                }
            }
        }
        finally
        {
            _updatingSegmentPredictionItems = false;
        }

        UpdateEnabledButtons();
    }

    private void cmbSegment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_updatingSegmentPredictionItems)
        {
            return;
        }

        var firstSegmentIndex = GetFirstSegmentIndex();
        Data.SplitIndex = cmbSegment.SelectedIndex < 0 ? -1 : firstSegmentIndex + cmbSegment.SelectedIndex;
        UpdateEnabledButtons();

        SegmentPredictionList.ElementAtOrDefault(PredictionIndex + 1)?.UpdateSegmentPredictionItems();

        if (PredictionIndex > 0)
        {
            SegmentPredictionList[PredictionIndex - 1].UpdateEnabledButtons();
        }

        SegmentSelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private int GetFirstSegmentIndex()
    {
        var previousPrediction = SegmentPredictionList.ElementAtOrDefault(PredictionIndex - 1);
        return previousPrediction?.HasSelectedSegment == true ? previousPrediction.SplitIndex + 1 : 0;
    }

    private void btnRemoveSegment_Click(object sender, EventArgs e)
    {
        SegmentPredictionRemoved?.Invoke(this, null);
    }

    public void SelectControl()
    {
        btnRemoveSegment.Select();
    }
}
