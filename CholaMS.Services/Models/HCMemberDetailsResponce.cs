
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
//[System.SerializableAttribute()]
//[System.ComponentModel.DesignerCategoryAttribute("code")]
//[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
//[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class GetHCMemberDetails
{

    private GetHCMemberDetailsResponse responseField;

    /// <remarks/>
    public GetHCMemberDetailsResponse Response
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
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class GetHCMemberDetailsResponse
{

    private object eRRMESSSAGEField;

    private object sTATUSField;

    private GetHCMemberDetailsResponseMEMBER_DETAIL mEMBER_DETAILField;

    /// <remarks/>
    public object ERRMESSSAGE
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
    public object STATUS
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
    public GetHCMemberDetailsResponseMEMBER_DETAIL MEMBER_DETAIL
    {
        get
        {
            return this.mEMBER_DETAILField;
        }
        set
        {
            this.mEMBER_DETAILField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class GetHCMemberDetailsResponseMEMBER_DETAIL
{

    private string mEMBER_IDField;

    private string mEMBER_NAMEField;

    private string pOLICY_NUMBERField;

    private string cERTIFICATE_NUMBERField;

    private string rELATIONSHIPField;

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
    public string MEMBER_NAME
    {
        get
        {
            return this.mEMBER_NAMEField;
        }
        set
        {
            this.mEMBER_NAMEField = value;
        }
    }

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
    public string RELATIONSHIP
    {
        get
        {
            return this.rELATIONSHIPField;
        }
        set
        {
            this.rELATIONSHIPField = value;
        }
    }
}

