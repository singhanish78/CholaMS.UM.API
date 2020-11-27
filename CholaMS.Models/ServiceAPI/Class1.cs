
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class Data
{

    private string tRANSACTION_FROMField;

    private ushort cLAIMREFNOField;

    private ushort eNHANCMENTAMOUTField;

    private string rEMARKSField;

    private DataDOCUMENT[] dOCUMENTField;

    private DataLOGIN_DETAILS lOGIN_DETAILSField;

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
    public ushort ENHANCMENTAMOUT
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
    public string REMARKS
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
    [System.Xml.Serialization.XmlElementAttribute("DOCUMENT")]
    public DataDOCUMENT[] DOCUMENT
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
    public DataLOGIN_DETAILS LOGIN_DETAILS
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
public partial class DataDOCUMENT
{

    private object dOCUMENTCONTENTField;

    private byte dOCUMENTNAMEField;

    private string fILENAMEField;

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
    public byte DOCUMENTNAME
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
    public string FILENAME
    {
        get
        {
            return this.fILENAMEField;
        }
        set
        {
            this.fILENAMEField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class DataLOGIN_DETAILS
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

