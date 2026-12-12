namespace LogixTagger;

public class GridRow
{
    public string TagName { get; set; } = string.Empty;
    public string TagType { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public List<PropertyItem> Properties { get; set; } = new();
}
