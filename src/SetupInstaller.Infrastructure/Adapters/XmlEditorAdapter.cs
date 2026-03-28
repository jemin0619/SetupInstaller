using System.Xml;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public class XmlEditorAdapter : IXmlEditor
{
    public void ModifyElement(string filePath, string xPath, string newValue)
    {
        var doc = new XmlDocument();
        doc.Load(filePath);
        var node = doc.SelectSingleNode(xPath) ?? throw new InvalidOperationException($"XPath '{xPath}' not found.");
        node.InnerText = newValue;
        doc.Save(filePath);
    }

    public string? GetElementValue(string filePath, string xPath)
    {
        var doc = new XmlDocument();
        doc.Load(filePath);
        return doc.SelectSingleNode(xPath)?.InnerText;
    }

    public void AddElement(string filePath, string parentXPath, string elementName, string elementValue)
    {
        var doc = new XmlDocument();
        doc.Load(filePath);
        var parent = doc.SelectSingleNode(parentXPath) ?? throw new InvalidOperationException($"Parent XPath '{parentXPath}' not found.");
        var child = doc.CreateElement(elementName);
        child.InnerText = elementValue;
        parent.AppendChild(child);
        doc.Save(filePath);
    }
}
