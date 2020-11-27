using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Models.ServiceAPI.HCDocumentDownload
{
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
public partial class Envelope
{

    private EnvelopeHeader headerField;

    private EnvelopeBody bodyField;

    /// <remarks/>
    public EnvelopeHeader Header
    {
        get
        {
            return this.headerField;
        }
        set
        {
            this.headerField = value;
        }
    }

    /// <remarks/>
    public EnvelopeBody Body
    {
        get
        {
            return this.bodyField;
        }
        set
        {
            this.bodyField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeHeader
{

    private header headerField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.cordys.com/General/1.0/")]
    public header header
    {
        get
        {
            return this.headerField;
        }
        set
        {
            this.headerField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/General/1.0/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.cordys.com/General/1.0/", IsNullable = false)]
public partial class header
{

    private string msgidField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("msg-id")]
    public string msgid
    {
        get
        {
            return this.msgidField;
        }
        set
        {
            this.msgidField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBody
{

    private HCDocumentDownloadResponse hCDocumentDownloadResponseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.cordys.com/healthclaims")]
    public HCDocumentDownloadResponse HCDocumentDownloadResponse
    {
        get
        {
            return this.hCDocumentDownloadResponseField;
        }
        set
        {
            this.hCDocumentDownloadResponseField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.cordys.com/healthclaims", IsNullable = false)]
public partial class HCDocumentDownloadResponse
{

    private HCDocumentDownloadResponseResponse responseField;

    private string preserveSpaceField;

    private byte qAccessField;

    private string qValuesField;

    /// <remarks/>
    public HCDocumentDownloadResponseResponse Response
    {
        get
        {
            return this.responseField;
        }
        set
        {
            this.responseField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string preserveSpace
    {
        get
        {
            return this.preserveSpaceField;
        }
        set
        {
            this.preserveSpaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public byte qAccess
    {
        get
        {
            return this.qAccessField;
        }
        set
        {
            this.qAccessField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string qValues
    {
        get
        {
            return this.qValuesField;
        }
        set
        {
            this.qValuesField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
public partial class HCDocumentDownloadResponseResponse
{

    private string sTATUSField;

    private string eRRMESSSAGEField;

    private HCDocumentDownloadResponseResponseDOCUMENT dOCUMENTField;

    /// <remarks/>
    public string STATUS
    {
        get
        {
            return this.sTATUSField;
        }
        set
        {
            this.sTATUSField = value;
        }
    }

    /// <remarks/>
    public string ERRMESSSAGE
    {
        get
        {
            return this.eRRMESSSAGEField;
        }
        set
        {
            this.eRRMESSSAGEField = value;
        }
    }

    /// <remarks/>
    public HCDocumentDownloadResponseResponseDOCUMENT DOCUMENT
    {
        get
        {
            return this.dOCUMENTField;
        }
        set
        {
            this.dOCUMENTField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
public partial class HCDocumentDownloadResponseResponseDOCUMENT
{

    private string dOCUMENTCONTENTField;

    private string dOCUMENTNAMEField;

    /// <remarks/>
    public string DOCUMENTCONTENT
    {
        get
        {
            return this.dOCUMENTCONTENTField;
        }
        set
        {
            this.dOCUMENTCONTENTField = value;
        }
    }

    /// <remarks/>
    public string DOCUMENTNAME
    {
        get
        {
            return this.dOCUMENTNAMEField;
        }
        set
        {
            this.dOCUMENTNAMEField = value;
        }
    }
}
}

