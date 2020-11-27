
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class HCEnhancementRequest
{

    private HCEnhancementRequestData dataField;

    /// <remarks/>
    public HCEnhancementRequestData Data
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
public partial class HCEnhancementRequestData
{

    private string tRANSACTION_FROMField;

    private ushort cLAIMREFNOField;

    private byte eNHANCMENTAMOUTField;

    private HCEnhancementRequestDataLOGIN_DETAILS lOGIN_DETAILSField;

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
    public byte ENHANCMENTAMOUT
    {
        get
        {
            return this.eNHANCMENTAMOUTField;
        }
        set
        {
            this.eNHANCMENTAMOUTField = value;
        }
    }

    /// <remarks/>
    public HCEnhancementRequestDataLOGIN_DETAILS LOGIN_DETAILS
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
public partial class HCEnhancementRequestDataLOGIN_DETAILS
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


