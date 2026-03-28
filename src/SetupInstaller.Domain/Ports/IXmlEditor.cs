namespace SetupInstaller.Domain.Ports;

public interface IXmlEditor
{
    void ModifyElement(string filePath, string xPath, string newValue);
    string? GetElementValue(string filePath, string xPath);
    void AddElement(string filePath, string parentXPath, string elementName, string elementValue);
}
