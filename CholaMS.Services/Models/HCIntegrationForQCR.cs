//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace CholaMS.Services.Models
//{
//    class HCIntegrationForQCR
//    {
//    }
//}

// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class HCIntegrationForQCR
{

    private HCIntegrationForQCRData dataField;

    /// <remarks/>
    public HCIntegrationForQCRData Data
    {
        get
        {
            return this.dataField;
        }
        set
        {
            this.dataField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class HCIntegrationForQCRData
{

    private string tRANSACTION_FROMField;

    private string tYPEField;

    private ushort cLAIMREFNOField;

    private object rEMARKSField;

    private HCIntegrationForQCRDataDOCUMENT dOCUMENTField;

    private HCIntegrationForQCRDataLOGIN_DETAILS lOGIN_DETAILSField;

    /// <remarks/>
    public string TRANSACTION_FROM
    {
        get
        {
            return this.tRANSACTION_FROMField;
        }
        set
        {
            this.tRANSACTION_FROMField = value;
        }
    }

    /// <remarks/>
    public string TYPE
    {
        get
        {
            return this.tYPEField;
        }
        set
        {
            this.tYPEField = value;
        }
    }

    /// <remarks/>
    public ushort CLAIMREFNO
    {
        get
        {
            return this.cLAIMREFNOField;
        }
        set
        {
            this.cLAIMREFNOField = value;
        }
    }

    /// <remarks/>
    public object REMARKS
    {
        get
        {
            return this.rEMARKSField;
        }
        set
        {
            this.rEMARKSField = value;
        }
    }

    /// <remarks/>
    public HCIntegrationForQCRDataDOCUMENT DOCUMENT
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

    /// <remarks/>
    public HCIntegrationForQCRDataLOGIN_DETAILS LOGIN_DETAILS
    {
        get
        {
            return this.lOGIN_DETAILSField;
        }
        set
        {
            this.lOGIN_DETAILSField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class HCIntegrationForQCRDataDOCUMENT
{

    private object dOCUMENTCONTENTField;

    private object dOCUMENTNAMEField;

    /// <remarks/>
    public object DOCUMENTCONTENT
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
    public object DOCUMENTNAME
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

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class HCIntegrationForQCRDataLOGIN_DETAILS
{

    private string uSERIDField;

    private string pASSWORDField;

    /// <remarks/>
    public string USERID
    {
        get
        {
            return this.uSERIDField;
        }
        set
        {
            this.uSERIDField = value;
        }
    }

    /// <remarks/>
    public string PASSWORD
    {
        get
        {
            return this.pASSWORDField;
        }
        set
        {
            this.pASSWORDField = value;
        }
    }
}

