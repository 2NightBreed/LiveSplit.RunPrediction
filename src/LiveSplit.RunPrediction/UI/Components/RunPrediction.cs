using LiveSplit.Localization;
using LiveSplit.Model;
using LiveSplit.Model.Comparisons;
using LiveSplit.Model.Input;
using LiveSplit.TimeFormatters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace LiveSplit.UI.Components;

[GlobalFontConsumer(GlobalFont.TimesFont | GlobalFont.TextFont)]
public class RunPrediction : IComponent
{
    private static string T(string source) => UiLocalizer.Translate(source, LanguageResolver.ResolveCurrentCultureLanguage());

    protected InfoTimeComponent InternalComponent { get; set; }
    public RunPredictionSettings Settings { get; set; }
    private SplitTimeFormatter Formatter { get; set; }
    private string PreviousInformationName { get; set; }

    public float PaddingTop => InternalComponent.PaddingTop;
    public float PaddingLeft => InternalComponent.PaddingLeft;
    public float PaddingBottom => InternalComponent.PaddingBottom;
    public float PaddingRight => InternalComponent.PaddingRight;

    public IDictionary<string, Action> ContextMenuControls => null;
    private bool ShowSumOfBest { get; set; }
    private LiveSplitState state;

    public RunPrediction(LiveSplitState state)
    {
        Settings = new RunPredictionSettings(state, state.Settings.HotkeyProfiles.First().Value.AllowGamepadsAsHotkeys);
        Formatter = new SplitTimeFormatter(Settings.Accuracy);
        InternalComponent = new InfoTimeComponent(null, null, Formatter);
        state.ComparisonRenamed += state_ComparisonRenamed;

        this.state = state;
        Settings.ShowSumOfBestKeyChanged += Settings_UpdateShowSumOfBest;
        Settings.Hook.KeyOrButtonPressed += hook_KeyOrButtonPressed;
    }

    private void state_ComparisonRenamed(object sender, EventArgs e)
    {
        var args = (RenameEventArgs)e;
        if (Settings.Comparison == args.OldName)
        {
            Settings.Comparison = args.NewName;
            ((LiveSplitState)sender).Layout.HasChanged = true;
        }
    }

    private void PrepareDraw(LiveSplitState state)
    {
        InternalComponent.DisplayTwoRows = Settings.Display2Rows;

        InternalComponent.NameLabel.HasShadow
            = InternalComponent.ValueLabel.HasShadow
            = state.LayoutSettings.DropShadows;

        Formatter.Accuracy = Settings.Accuracy;
    }

    private void DrawBackground(Graphics g, LiveSplitState state, float width, float height)
    {
        if (Settings.BackgroundColor.A > 0
            || (Settings.BackgroundGradient != GradientType.Plain
            && Settings.BackgroundColor2.A > 0))
        {
            var gradientBrush = new LinearGradientBrush(
                new PointF(0, 0),
                Settings.BackgroundGradient == GradientType.Horizontal ? new PointF(width, 0) : new PointF(0, height),
                Settings.BackgroundColor,
                Settings.BackgroundGradient == GradientType.Plain ? Settings.BackgroundColor : Settings.BackgroundColor2);
            g.FillRectangle(gradientBrush, 0, 0, width, height);
        }
    }

    public void DrawVertical(Graphics g, LiveSplitState state, float width, Region clipRegion)
    {
        DrawBackground(g, state, width, VerticalHeight);
        PrepareDraw(state);
        InternalComponent.DrawVertical(g, state, width, clipRegion);
    }

    public void DrawHorizontal(Graphics g, LiveSplitState state, float height, Region clipRegion)
    {
        DrawBackground(g, state, HorizontalWidth, height);
        PrepareDraw(state);
        InternalComponent.DrawHorizontal(g, state, height, clipRegion);
    }

    public float VerticalHeight => InternalComponent.VerticalHeight;

    public float MinimumWidth => InternalComponent.MinimumWidth;

    public float HorizontalWidth => InternalComponent.HorizontalWidth;

    public float MinimumHeight => InternalComponent.MinimumHeight;

    public string ComponentName => GetDisplayedName(Settings.Comparison);

    public Control GetSettingsControl(LayoutMode mode)
    {
        Settings.Mode = mode;
        return Settings;
    }

    public void SetSettings(System.Xml.XmlNode settings)
    {
        Settings.SetSettings(settings);
    }

    public System.Xml.XmlNode GetSettings(System.Xml.XmlDocument document)
    {
        return Settings.GetSettings(document);
    }

    protected string GetDisplayedName(string comparison)
    {
        return comparison switch
        {
            "Current Comparison" => T("Current Pace"),
            Run.PersonalBestComparisonName => T("Current Pace"),
            BestSegmentsComparisonGenerator.ComparisonName => T("Best Possible Time"),
            WorstSegmentsComparisonGenerator.ComparisonName => T("Worst Possible Time"),
            AverageSegmentsComparisonGenerator.ComparisonName => T("Predicted Time"),
            _ => T("Current Pace") + " (" + CompositeComparisons.GetShortComparisonName(comparison) + ")",
        };
    }

    protected string[] GetHelperDisplayText(string comparison)
    {
        return comparison switch
        {
            "Current Comparison" => [T("Current"), T("Pace")],
            Run.PersonalBestComparisonName => [T("Current"), T("Pace")],
            BestSegmentsComparisonGenerator.ComparisonName => [T("Best Possible"), T("Time")],
            WorstSegmentsComparisonGenerator.ComparisonName => [T("Worst Possible"), T("Time")],
            AverageSegmentsComparisonGenerator.ComparisonName => [T("Predicted"), T("Time")],
            _ => [T("Current"), T("Pace") + " (" + CompositeComparisons.GetShortComparisonName(comparison) + ")"],
        };
    }

    private void SetHelperDisplayText(string displayText, string comparison)
    {
        if (!Settings.UseHelperForDisplayText)
        {
            InternalComponent.InformationName = displayText;
            return;
        }

        var helperInformationName = GetHelperDisplayText(comparison);
        InternalComponent.InformationName = helperInformationName[0] + " " + displayText + " " + helperInformationName[1];

        var helperAlternativeNameText = GetAlternateHelperDisplayText(displayText, comparison);
        InternalComponent.AlternateNameText = helperAlternativeNameText;
    }

    protected void SetAlternateText(string comparison)
    {
        InternalComponent.AlternateNameText = comparison switch
        {
            "Current Comparison" =>
            [
                T("Cur. Pace"),
                T("Pace")
            ],
            Run.PersonalBestComparisonName =>
            [
                T("Cur. Pace"),
                T("Pace")
            ],
            BestSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Best Poss. Time"),
                T("Best Time"),
                "BPT"
            ],
            WorstSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Worst Poss. Time"),
                T("Worst Time")
            ],
            AverageSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Pred. Time"),
            ],
            _ =>
            [
                T("Current Pace"),
                T("Cur. Pace"),
                T("Pace")
            ],
        };
    }

    protected ICollection<string> GetAlternateHelperDisplayText(string displayText, string comparison)
    {
        return comparison switch
        {
            "Current Comparison" =>
            [
                T("Cur.") + " " + displayText + " " + T("Pace"),
                displayText + " " + T("Pace")
            ],
            Run.PersonalBestComparisonName =>
            [
                T("Cur.") + " " + displayText + " " + T("Pace"),
                displayText + " " + T("Pace")
            ],
            BestSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Best Poss.") + " " + displayText + " " + T("Time"),
                T("Best") + " " + displayText + " " + T("Time"),
                displayText + " " + T("(BPT)")
            ],
            WorstSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Worst Poss.") + " " + displayText + " " + T("Time"),
                T("Worst") + " " + displayText + " " + T("Time")
            ],
            AverageSegmentsComparisonGenerator.ComparisonName =>
            [
                T("Pred.") + " " + displayText + " " + T("Time"),
            ],
            _ =>
            [
                T("Current") + " " + displayText + " " + T("Pace"),
                T("Cur.") + " " + displayText + " " + T("Pace"),
                displayText + " " + T("Pace")
            ],
        };
    }

    public void Update(IInvalidator invalidator, LiveSplitState state, float width, float height, LayoutMode mode)
    {
        InternalComponent.NameLabel.ForeColor = Settings.OverrideTextColor ? Settings.TextColor : state.LayoutSettings.TextColor;
        InternalComponent.ValueLabel.ForeColor = Settings.OverrideTimeColor ? Settings.TimeColor : state.LayoutSettings.TextColor;

        string comparison = Settings.Comparison == "Current Comparison" ? state.CurrentComparison : Settings.Comparison;
        if (!state.Run.Comparisons.Contains(comparison))
        {
            comparison = state.CurrentComparison;
        }

        if (IsCompatibleAlternateComparison(comparison) && state.CurrentPhase == TimerPhase.Ended)
        {
            if (ShowSumOfBest)
            {
                InternalComponent.NameLabel.ForeColor = Settings.OverrideSumOfBestTextColor ? Settings.SumOfBestTextColor : state.LayoutSettings.BestSegmentColor;
                InternalComponent.ValueLabel.ForeColor = Settings.OverrideSumOfBestTimeColor ? Settings.SumOfBestTimeColor : state.LayoutSettings.BestSegmentColor;

                InternalComponent.InformationName = InternalComponent.LongestString = "Sum of Best Segments";
                SetAlternateText(BestSegmentsComparisonGenerator.ComparisonName);
                InternalComponent.TimeValue = SumOfBest.CalculateSumOfBest(state.Run, state.Settings.SimpleSumOfBest, true, state.CurrentTimingMethod);
            }
            else
            {
                InternalComponent.InformationName = InternalComponent.LongestString = GetDisplayedName(comparison);
                SetAlternateText(comparison);

                InternalComponent.TimeValue = state.Run[^1].SplitTime[state.CurrentTimingMethod];
            }

            return;
        }

        InternalComponent.InformationName = InternalComponent.LongestString = GetDisplayedName(comparison);

        if (InternalComponent.InformationName != PreviousInformationName)
        {
            SetAlternateText(comparison);
            PreviousInformationName = InternalComponent.InformationName;
        }

        var preRunSegmentPrediction = Settings.SegmentPredictionsList.FirstOrDefault(prediction => prediction.HasSelectedSegment);
        if (state.CurrentPhase == TimerPhase.NotRunning && preRunSegmentPrediction != null)
        {
            SetHelperDisplayText(preRunSegmentPrediction.SegmentDisplayText, comparison);

            InternalComponent.TimeValue = state.Run[preRunSegmentPrediction.SplitIndex]
                .Comparisons[comparison][state.CurrentTimingMethod];
        }
        else if (InternalComponent.InformationName.StartsWith(T("Current Pace")) && state.CurrentPhase == TimerPhase.NotRunning)
        {
            InternalComponent.TimeValue = null;
        }
        else if (state.CurrentPhase is TimerPhase.Running or TimerPhase.Paused)
        {
            var currentSplitIndex = state.CurrentSplitIndex;

            var currentTimingMethod = state.CurrentTimingMethod;

            TimeSpan? delta = LiveSplitStateHelper.GetLastDelta(state, currentSplitIndex, comparison, currentTimingMethod) ?? TimeSpan.Zero;
            TimeSpan? liveDelta = state.CurrentTime[currentTimingMethod] - state.CurrentSplit.Comparisons[comparison][currentTimingMethod];
            if (liveDelta > delta)
            {
                delta = liveDelta;
            }

            InternalComponent.TimeValue = delta + state.Run[^1].Comparisons[comparison][currentTimingMethod];

            if (Settings.SegmentPredictionsList.Count > 0)
            {
                var firstSegmentPrediction = Settings.SegmentPredictionsList[0];
                var firstSegmentPredictionIndex = firstSegmentPrediction.SplitIndex;
                if (currentSplitIndex <= firstSegmentPredictionIndex)
                {
                    SetHelperDisplayText(firstSegmentPrediction.SegmentDisplayText, comparison);

                    InternalComponent.TimeValue = delta + state.Run[firstSegmentPredictionIndex].Comparisons[comparison][currentTimingMethod];
                }
                else
                {
                    var segmentPrediction = GetSegmentPrediction(Settings.SegmentPredictionsList, currentSplitIndex);
                    if (segmentPrediction == null && !Settings.DisplayRunPrediction)
                    {
                        // split falls outside segment prediction range and run prediction is disabled
                        // so use the last segment prediction as a fallback
                        segmentPrediction = Settings.SegmentPredictionsList[^1];
                    }
                    else if (segmentPrediction == null && Settings.DisplayRunPrediction)
                    {
                        var lastPrediction = Settings.SegmentPredictionsList[^1];
                        var lastPredictionTime = GetSegmentPredictionTime(
                            state,
                            lastPrediction,
                            currentSplitIndex,
                            comparison,
                            currentTimingMethod,
                            delta);
                        var lastPredictionWasSkipped =
                            currentSplitIndex > lastPrediction.SplitIndex
                            && state.Run[lastPrediction.SplitIndex].SplitTime.RealTime == null
                            && state.Run[lastPrediction.SplitIndex].SplitTime.GameTime == null;
                        var buffer = TimeSpan.FromSeconds(Math.Max(0, Settings.PredictionTimeBuffer));

                        if (!lastPredictionWasSkipped
                            && lastPredictionTime.HasValue
                            && buffer > TimeSpan.Zero
                            && state.CurrentTime[currentTimingMethod] >= lastPredictionTime.Value
                            && state.CurrentTime[currentTimingMethod] < lastPredictionTime.Value + buffer)
                        {
                            SetHelperDisplayText(lastPrediction.SegmentDisplayText, comparison);
                            InternalComponent.TimeValue = lastPredictionTime;
                        }
                    }

                    if (segmentPrediction != null)
                    {
                        var displayText = segmentPrediction.SegmentDisplayText;
                        var isLastSegmentPrediction = segmentPrediction == Settings.SegmentPredictionsList[^1];
                        if (isLastSegmentPrediction && !Settings.DisplayRunPrediction)
                        {
                            SetHelperDisplayText(displayText, comparison);
                        }
                        else
                        {
                            InternalComponent.InformationName = displayText;
                        }

                        var segmentPredictionTime = GetSegmentPredictionTime(
                            state,
                            segmentPrediction,
                            currentSplitIndex,
                            comparison,
                            currentTimingMethod,
                            delta);
                        var predictionIndex = Settings.SegmentPredictionsList.IndexOf(segmentPrediction);
                        if (predictionIndex > 0)
                        {
                            var previousPrediction = Settings.SegmentPredictionsList[predictionIndex - 1];
                            var previousPredictionTime = GetSegmentPredictionTime(
                                state,
                                previousPrediction,
                                currentSplitIndex,
                                comparison,
                                currentTimingMethod,
                                delta);
                            var previousPredictionWasSkipped =
                                currentSplitIndex > previousPrediction.SplitIndex
                                && state.Run[previousPrediction.SplitIndex].SplitTime.RealTime == null
                                && state.Run[previousPrediction.SplitIndex].SplitTime.GameTime == null;

                            if (!previousPredictionWasSkipped
                                && previousPredictionTime.HasValue
                                && segmentPredictionTime.HasValue)
                            {
                                var buffer = TimeSpan.FromSeconds(Math.Max(0, Settings.PredictionTimeBuffer));
                                if (previousPredictionTime.Value + buffer >= segmentPredictionTime.Value)
                                {
                                    buffer = TimeSpan.Zero;
                                }

                                var previousDisplayEnd = previousPredictionTime.Value + buffer;
                                if (previousDisplayEnd > segmentPredictionTime.Value)
                                {
                                    previousDisplayEnd = segmentPredictionTime.Value;
                                }

                                if (state.CurrentTime[currentTimingMethod] < previousDisplayEnd)
                                {
                                    SetHelperDisplayText(previousPrediction.SegmentDisplayText, comparison);
                                    InternalComponent.TimeValue = previousPredictionTime;
                                }
                                else
                                {
                                    InternalComponent.TimeValue = segmentPredictionTime;
                                }
                            }
                            else
                            {
                                InternalComponent.TimeValue = segmentPredictionTime;
                            }
                        }
                        else
                        {
                            InternalComponent.TimeValue = segmentPredictionTime;
                        }
                    }
                }
            }
        }
        else
        {
            InternalComponent.TimeValue = state.CurrentPhase == TimerPhase.Ended
                ? state.Run[^1].SplitTime[state.CurrentTimingMethod]
                : state.Run[^1].Comparisons[comparison][state.CurrentTimingMethod];

            if (state.CurrentPhase == TimerPhase.Ended)
            {
                var lastSegmentPrediction = Settings.SegmentPredictionsList.LastOrDefault();
                if (lastSegmentPrediction != null
                    && lastSegmentPrediction.SplitIndex == state.Run.Count - 1
                    && !string.IsNullOrEmpty(lastSegmentPrediction.DisplayText))
                {
                    if (!Settings.DisplayRunPrediction)
                    {
                        SetHelperDisplayText(lastSegmentPrediction.DisplayText, comparison);
                    }
                    else if (Settings.DisplayRunPrediction)
                    {
                        var buffer = TimeSpan.FromSeconds(Math.Max(0, Settings.PredictionTimeBuffer));
                        var timeSinceRunEnded = TimeStamp.CurrentDateTime - state.AttemptEnded;

                        if (buffer > TimeSpan.Zero
                            && timeSinceRunEnded >= TimeSpan.Zero
                            && timeSinceRunEnded < buffer)
                        {
                            SetHelperDisplayText(lastSegmentPrediction.DisplayText, comparison);
                        }
                    }
                }
            }
        }

        InternalComponent.Update(invalidator, state, width, height, mode);
    }

    private bool IsCompatibleAlternateComparison(string comparison)
    {
        return comparison is Run.PersonalBestComparisonName
            or BestSegmentsComparisonGenerator.ComparisonName
            or WorstSegmentsComparisonGenerator.ComparisonName
            or AverageSegmentsComparisonGenerator.ComparisonName;
    }

    private void Settings_UpdateShowSumOfBest(object sender, EventArgs e)
    {
        if (Form.ActiveForm == state.Form)
        {
            ShowSumOfBest = !ShowSumOfBest;
        }
    }

    private void hook_KeyOrButtonPressed(object sender, KeyOrButton e)
    {
        if (Form.ActiveForm == state.Form)
        {
            if (e == Settings.ShowSumOfBestKey)
            {
                ShowSumOfBest = !ShowSumOfBest;
            }
        }
    }

    private SegmentPredictionSettings GetSegmentPrediction(IList<SegmentPredictionSettings> list, int splitIndex)
    {
        for (var i = 1; i < list.Count; i++)
        {
            var segmentPredictionIndex = list[i].SplitIndex;
            if (splitIndex <= segmentPredictionIndex)
            {
                return list[i];
            }
        }

        return null;
    }

    private TimeSpan? GetSegmentPredictionTime(
        LiveSplitState state,
        SegmentPredictionSettings segmentPrediction,
        int currentSplitIndex,
        string comparison,
        TimingMethod currentTimingMethod,
        TimeSpan? delta)
    {
        var segmentPredictionIndex = segmentPrediction.SplitIndex;
        var segmentDelta = currentSplitIndex > segmentPredictionIndex
            ? LiveSplitStateHelper.GetLastDelta(state, segmentPredictionIndex, comparison, currentTimingMethod) ?? TimeSpan.Zero
            : delta;

        return segmentDelta + state.Run[segmentPredictionIndex].Comparisons[comparison][currentTimingMethod];
    }

    public void Dispose()
    {
        Settings.Hook.KeyOrButtonPressed -= hook_KeyOrButtonPressed;
    }

    public int GetSettingsHashCode()
    {
        return Settings.GetSettingsHashCode();
    }
}
