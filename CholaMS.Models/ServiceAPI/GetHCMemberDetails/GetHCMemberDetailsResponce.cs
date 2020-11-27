using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CholaMS.Services.Models.GetHCMemberDetails
{
    //    public class GetHCMemberDetailsResponce
    //    {
    //    }
    //}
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

        private GetHCMemberDetailsResponse getHCMemberDetailsResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.cordys.com/healthclaims")]
        public GetHCMemberDetailsResponse GetHCMemberDetailsResponse
        {
            get
            {
                return this.getHCMemberDetailsResponseField;
            }
            set
            {
                this.getHCMemberDetailsResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.cordys.com/healthclaims", IsNullable = false)]
    public partial class GetHCMemberDetailsResponse
    {

        private GetHCMemberDetailsResponseResponse responseField;

        private string preserveSpaceField;

        private byte qAccessField;

        private string qValuesField;

        /// <remarks/>
        public GetHCMemberDetailsResponseResponse Response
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
    public partial class GetHCMemberDetailsResponseResponse
    {

        private GetHCMemberDetailsResponseResponseMEMBER_DETAIL[] mEMBER_DETAILField;

        private string sTATUSField;

        private string eRRMESSSAGEField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("MEMBER_DETAIL")]
        public GetHCMemberDetailsResponseResponseMEMBER_DETAIL[] MEMBER_DETAIL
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
    public partial class GetHCMemberDetailsResponseResponseMEMBER_DETAIL
    {

        private string mEMBER_IDField;

        private string mEMBER_NAMEField;

        private string pOLICY_NUMBERField;

        private string cERTIFICATE_NUMBERField;

        private string rELATIONSHIPField;
        private string eMPLOYEE_IDField;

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
        public string EMPLOYEE_ID
        {
            get
            {
                return this.eMPLOYEE_IDField;
            }
            set
            {
                this.eMPLOYEE_IDField = value;
            }
        }
        
    }

}