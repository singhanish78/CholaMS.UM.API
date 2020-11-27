using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CholaMS.CrossCuttings
{
    public static class Extension
    {
        public static string ConvertToXML(this object obj)
        {
            XmlSerializer formatter = new XmlSerializer(obj.GetType());
            XDocument document = new XDocument();

            using (XmlWriter xmlWriter = document.CreateWriter())
            {
                formatter.Serialize(xmlWriter, obj);
            }
            if (document.Root != null) return document.Root.ToString();
            else return "";

        }
        public static string ConvertObjectToXml<T>(T obj) where T : class
        {

            XmlSerializerNamespaces emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            XmlSerializer serializer = new XmlSerializer(obj.GetType());
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.OmitXmlDeclaration = true;

            using (StringWriter stream = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(stream, settings))
                {
                    serializer.Serialize(writer, obj, emptyNamespaces);
                    return stream.ToString();
                }
            }
        }
        public static int ConvertDateTimeToYYYYMMDD(DateTime value)
        {
            string result = value.Year.ToString() + value.Month.ToString().PadLeft(2, '0') + value.Day.ToString().PadLeft(2, '0');
            return Convert.ToInt32(result);
        }
        public static string ConvertDateTimeToYYYYMMDDString(DateTime value)
        {
            return value.Year.ToString() + value.Month.ToString().PadLeft(2, '0') + value.Day.ToString().PadLeft(2, '0');
        }
    }
}
