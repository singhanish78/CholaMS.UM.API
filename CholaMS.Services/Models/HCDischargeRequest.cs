
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class HCDischargeRequest
{

    private HCDischargeRequestData dataField;

    /// <remarks/>
    public HCDischargeRequestData Data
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
public partial class HCDischargeRequestData
{

    private ushort cLAIMREFNOField;

    private HCDischargeRequestDataDOCUMENTS dOCUMENTSField;

    private HCDischargeRequestDataLOGIN_DETAILS lOGIN_DETAILSField;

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
    public HCDischargeRequestDataDOCUMENTS DOCUMENTS
    {
        get
        {
            return this.dOCUMENTSField;
        }
        set
        {
            this.dOCUMENTSField = value;
        }
    }

    /// <remarks/>
    public HCDischargeRequestDataLOGIN_DETAILS LOGIN_DETAILS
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
public partial class HCDischargeRequestDataDOCUMENTS
{

    private string dOCUMENTCONTENTField;

    private string dOCUMENTNAMEField;

    private byte dOCUMENTTYPEField;

    private string iSORIGINALField;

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

    /// <remarks/>
    public byte DOCUMENTTYPE
    {
        get
        {
            return this.dOCUMENTTYPEField;
        }
        set
        {
            this.dOCUMENTTYPEField = value;
        }
    }

    /// <remarks/>
    public string ISORIGINAL
    {
        get
        {
            return this.iSORIGINALField;
        }
        set
        {
            this.iSORIGINALField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class HCDischargeRequestDataLOGIN_DETAILS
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

