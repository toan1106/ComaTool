using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        string xml = @"<?xml version="1.0" encoding="utf-8" standalone="yes"?>
<Fragment name="Settings">
  <items count="3">
    <item name="ItemData" type_name="gh_string" type_code="10">MASSIVE_DATA_HERE</item>
    <item name="ItemImage" type_name="gh_string" type_code="10">BASE64_IMAGE</item>
    <item name="description" type_name="gh_string" type_code="10">MY_DESC</item>
  </items>
</Fragment>";

        File.WriteAllText("test_xml.xml", xml);

        string imgStr = "";
        string desc = "";

        using (XmlReader reader = XmlReader.Create("test_xml.xml"))
        {
            if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "Fragment")
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "item")
                    {
                        string nameAttr = reader.GetAttribute("name");
                        if (nameAttr != null && nameAttr.EndsWith("Image"))
                        {
                            imgStr = reader.ReadElementContentAsString();
                        }
                        else if (nameAttr != null && nameAttr.EndsWith("description"))
                        {
                            desc = reader.ReadElementContentAsString();
                        }
                        else if (nameAttr != null)
                        {
                            reader.Skip();
                        }
                    }
                }
            }
        }
        Console.WriteLine($"Image: {imgStr}");
        Console.WriteLine($"Desc: {desc}");
    }
}
