
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class GetHCMemberDetailsBasedonId
{

    private GetHCMemberDetailsBasedonIdData dataField;

    /// <remarks/>
    public GetHCMemberDetailsBasedonIdData Data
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
public partial class GetHCMemberDetailsBasedonIdData
{

    private string pOLICY_NUMBERField;

    private string mEMBER_IDField;

    private string lOSSDATEField;

    private string cERTIFICATE_NUMBERField;

    private GetHCMemberDetailsBasedonIdDataLOGIN_DETAILS lOGIN_DETAILSField;

    /// <remarks/>
    public string POLICY_NUMBER
    {
        get
        {
            return this.pOLICY_NUMBERField;
        }
        set
        {
            this.pOLICY_NUMBERField = value;
        }
    }

    /// <remarks/>
    public string MEMBER_ID
    {
        get
        {
            return this.mEMBER_IDField;
        }
        set
        {
            this.mEMBER_IDField = value;
        }
    }

    /// <remarks/>
    public string LOSSDATE
    {
        get
        {
            return this.lOSSDATEField;
        }
        set
        {
            this.lOSSDATEField = value;
        }
    }

    /// <remarks/>
    public string CERTIFICATE_NUMBER
    {
        get
        {
            return this.cERTIFICATE_NUMBERField;
        }
        set
        {
            this.cERTIFICATE_NUMBERField = value;
        }
    }

    /// <remarks/>
    public GetHCMemberDetailsBasedonIdDataLOGIN_DETAILS LOGIN_DETAILS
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
public partial class GetHCMemberDetailsBasedonIdDataLOGIN_DETAILS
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

