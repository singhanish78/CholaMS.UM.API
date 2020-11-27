
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class GetHCMemberDetails
{

    private GetHCMemberDetailsData dataField;

    /// <remarks/>
    public GetHCMemberDetailsData Data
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
public partial class GetHCMemberDetailsData
{

    private string pOLICY_NUMBERField;

    private string cERTIFICATE_NUMBERField;

    private GetHCMemberDetailsDataLOGIN_DETAILS lOGIN_DETAILSField;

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
    public GetHCMemberDetailsDataLOGIN_DETAILS LOGIN_DETAILS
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
public partial class GetHCMemberDetailsDataLOGIN_DETAILS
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

