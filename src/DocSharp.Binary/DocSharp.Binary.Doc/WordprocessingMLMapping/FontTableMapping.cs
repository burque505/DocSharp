using System;
using DocSharp.Binary.CommonTranslatorLib;
using System.Xml;
using DocSharp.Binary.DocFileFormat;
using DocSharp.Binary.OpenXmlLib;

namespace DocSharp.Binary.WordprocessingMLMapping
{
    public class FontTableMapping : AbstractOpenXmlMapping,
        IMapping<StringTable>
    {
        /// <summary>FFID.ff (the Windows FF_ values) as ST_FontFamily.</summary>
        protected static string FontFamilyValue(byte ff)
        {
            switch (ff)
            {
                case 1: return "roman";
                case 2: return "swiss";
                case 3: return "modern";
                case 4: return "script";
                case 5: return "decorative";
                default: return "auto";
            }
        }

        public FontTableMapping(ConversionContext ctx, OpenXmlPart targetPart)
            : base(XmlWriter.Create(targetPart.GetStream(), ctx.WriterSettings))
        {
        }

        public void Apply(StringTable table)
        {
            this._writer.WriteStartElement("w", "fonts", OpenXmlNamespaces.WordprocessingML);

            foreach (FontFamilyName font in table.Data)
            {
                this._writer.WriteStartElement("w", "font", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteAttributeString("w", "name", OpenXmlNamespaces.WordprocessingML, font.xszFtn);

                //alternative name
                if (font.xszAlt!= null && font.xszAlt.Length > 0)
                {
                    this._writer.WriteStartElement("w", "altName", OpenXmlNamespaces.WordprocessingML);
                    this._writer.WriteAttributeString("w", "val", OpenXmlNamespaces.WordprocessingML, font.xszAlt);
                    this._writer.WriteEndElement();
                }

                // CT_Font order: altName, panose1, charset, family, notTrueType, pitch, sig

                //panose
                this._writer.WriteStartElement("w", "panose1", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteStartAttribute("w", "val", OpenXmlNamespaces.WordprocessingML);
                foreach (byte b in font.panose)
                {
                    this._writer.WriteString(string.Format("{0:x2}", b));
                }
                this._writer.WriteEndAttribute();
                this._writer.WriteEndElement();

                //charset
                this._writer.WriteStartElement("w", "charset", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteAttributeString("w", "val", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x2}", font.chs));
                this._writer.WriteEndElement();

                //font family
                this._writer.WriteStartElement("w", "family", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteAttributeString("w", "val", OpenXmlNamespaces.WordprocessingML, FontFamilyValue(font.ff));
                this._writer.WriteEndElement();

                //truetype
                if (!font.fTrueType)
                {
                    this._writer.WriteStartElement("w", "notTrueType", OpenXmlNamespaces.WordprocessingML);
                    this._writer.WriteAttributeString("w", "val", OpenXmlNamespaces.WordprocessingML, "true");
                    this._writer.WriteEndElement();
                }

                //pitch (prq: 0 default, 1 fixed, 2 variable)
                this._writer.WriteStartElement("w", "pitch", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteAttributeString("w", "val", OpenXmlNamespaces.WordprocessingML, font.prq == 1 ? "fixed" : font.prq == 2 ? "variable" : "default");
                this._writer.WriteEndElement();

                //font signature
                this._writer.WriteStartElement("w", "sig", OpenXmlNamespaces.WordprocessingML);
                this._writer.WriteAttributeString("w", "usb0", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.UnicodeSubsetBitfield0));
                this._writer.WriteAttributeString("w", "usb1", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.UnicodeSubsetBitfield1));
                this._writer.WriteAttributeString("w", "usb2", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.UnicodeSubsetBitfield2));
                this._writer.WriteAttributeString("w", "usb3", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.UnicodeSubsetBitfield3));
                this._writer.WriteAttributeString("w", "csb0", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.CodePageBitfield0));
                this._writer.WriteAttributeString("w", "csb1", OpenXmlNamespaces.WordprocessingML, string.Format("{0:x8}", font.fs.CodePageBitfield1));
                this._writer.WriteEndElement();

                this._writer.WriteEndElement();
            }

            this._writer.WriteEndElement();

            this._writer.Flush();
        }
    }
}
