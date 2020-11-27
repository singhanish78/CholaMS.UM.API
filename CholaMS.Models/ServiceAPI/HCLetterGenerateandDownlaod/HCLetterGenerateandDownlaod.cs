using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod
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

        private HPHCLetterGenerateandDownlaodResponse hPHCLetterGenerateandDownlaodResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.cordys.com/healthclaims")]
        public HPHCLetterGenerateandDownlaodResponse HPHCLetterGenerateandDownlaodResponse
        {
            get
            {
                return this.hPHCLetterGenerateandDownlaodResponseField;
            }
            set
            {
                this.hPHCLetterGenerateandDownlaodResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.cordys.com/healthclaims")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.cordys.com/healthclaims", IsNullable = false)]
    public partial class HPHCLetterGenerateandDownlaodResponse
    {

        private HPHCLetterGenerateandDownlaodResponseResponse responseField;

        private string preserveSpaceField;

        private byte qAccessField;

        private string qValuesField;

        /// <remarks/>
        public HPHCLetterGenerateandDownlaodResponseResponse Response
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
    public partial class HPHCLetterGenerateandDownlaodResponseResponse
    {

        private string sTATUSField;

        private string eRRMESSSAGEField;

        private HPHCLetterGenerateandDownlaodResponseResponseDOCUMENT[] dOCUMENTField;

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
        [System.Xml.Serialization.XmlElementAttribute("DOCUMENT")]
        public HPHCLetterGenerateandDownlaodResponseResponseDOCUMENT[] DOCUMENT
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
    public partial class HPHCLetterGenerateandDownlaodResponseResponseDOCUMENT
    {

        private string cLAIMREFNOField;

        private string dOCUMENTCONTENTField;

        private string sTAGEField;

        /// <remarks/>
        public string CLAIMREFNO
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
        public string STAGE
        {
            get
            {
                return this.sTAGEField;
            }
            set
            {
                this.sTAGEField = value;
            }
        }
    }

}