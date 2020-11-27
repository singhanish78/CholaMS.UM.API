using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CholaMS.Services.Models.GetHCMemberDetailsBasedonId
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

        private GetHCMemberDetailsBasedonIdResponse getHCMemberDetailsBasedonIdResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.cordys.com/healthclaims")]
        public GetHCMemberDetailsBasedonIdResponse GetHCMemberDetailsBasedonIdResponse
        {
            get
            {
                return this.getHCMemberDetailsBasedonIdResponseField;
            }
            set
            {
                this.getHCMemberDetailsBasedonIdResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.cordys.com/healthclaims", IsNullable = false)]
    public partial class GetHCMemberDetailsBasedonIdResponse
    {

        private GetHCMemberDetailsBasedonIdResponseResponse responseField;

        private string preserveSpaceField;

        private byte qAccessField;

        private string qValuesField;

        /// <remarks/>
        public GetHCMemberDetailsBasedonIdResponseResponse Response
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
    public partial class GetHCMemberDetailsBasedonIdResponseResponse
    {

        private string sTATUSField;

        private string eRRMESSSAGEField;

        private string mEMBER_IDField;

        private string mEMBER_NAMEField;

        private string aGEField;

        private System.DateTime dATE_OF_BIRTHField;

        private string rELATIONSHIPField;

        private string gENDERField;

        private string pOLICY_NUMBERField;

        private ulong rEFERENCE_NUMBERField;

        private string cERTIFICATE_NUMBERField;

        private System.DateTime pOLICY_START_DATEField;

        private System.DateTime pOLICY_END_DATEField;

        private string nAME_OF_INSUREDField;

        private string mEMBER_INCLUSION_DATEField;

        private string cLIENT_NAMEField;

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
        public string AGE
        {
            get
            {
                return this.aGEField;
            }
            set
            {
                this.aGEField = value;
            }
        }

        /// <remarks/>
        public System.DateTime DATE_OF_BIRTH
        {
            get
            {
                return this.dATE_OF_BIRTHField;
            }
            set
            {
                this.dATE_OF_BIRTHField = value;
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

        /// <remarks/>
        public string GENDER
        {
            get
            {
                return this.gENDERField;
            }
            set
            {
                this.gENDERField = value;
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
        public ulong REFERENCE_NUMBER
        {
            get
            {
                return this.rEFERENCE_NUMBERField;
            }
            set
            {
                this.rEFERENCE_NUMBERField = value;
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
        public System.DateTime POLICY_START_DATE
        {
            get
            {
                return this.pOLICY_START_DATEField;
            }
            set
            {
                this.pOLICY_START_DATEField = value;
            }
        }

        /// <remarks/>
        public System.DateTime POLICY_END_DATE
        {
            get
            {
                return this.pOLICY_END_DATEField;
            }
            set
            {
                this.pOLICY_END_DATEField = value;
            }
        }

        /// <remarks/>
        public string NAME_OF_INSURED
        {
            get
            {
                return this.nAME_OF_INSUREDField;
            }
            set
            {
                this.nAME_OF_INSUREDField = value;
            }
        }

        /// <remarks/>
        public string MEMBER_INCLUSION_DATE
        {
            get
            {
                return this.mEMBER_INCLUSION_DATEField;
            }
            set
            {
                this.mEMBER_INCLUSION_DATEField = value;
            }
        }

        /// <remarks/>
        public string CLIENT_NAME
        {
            get
            {
                return this.cLIENT_NAMEField;
            }
            set
            {
                this.cLIENT_NAMEField = value;
            }
        }
    }

}