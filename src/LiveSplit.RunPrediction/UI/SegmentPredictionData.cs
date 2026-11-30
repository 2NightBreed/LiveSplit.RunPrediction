using System.Xml;

namespace LiveSplit.UI;

public class SegmentPredictionData
{
    public int SplitIndex { get; set; }
    public string DisplayText { get; set; }

    public SegmentPredictionData(int splitIndex, string displayText)
    {
        SplitIndex = splitIndex;
        DisplayText = displayText;
    }

    public static SegmentPredictionData FromXml(XmlNode node)
    {
        var element = (XmlElement)node;
        return new SegmentPredictionData(SettingsHelper.ParseInt(element["SplitIndex"], -1),
            element["DisplayText"].InnerText);
    }

    public int CreateElement(XmlDocument document, XmlElement element)
    {
        return SettingsHelper.CreateSetting(document, element, "SplitIndex", SplitIndex) ^
            SettingsHelper.CreateSetting(document, element, "DisplayText", DisplayText);
    }
}
