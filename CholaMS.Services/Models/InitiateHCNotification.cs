//using System;
//using System.Collections.Generic;
//using System.Text;

namespace CholaMS.Services.Models
{
    //    class InitiateHCNotification
    //    {
    //    }
    //}

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class InitiateHCNotification
    {

        private DataHOSPITALIZATION_DETAILS hOSPITALIZATION_DETAILSField;

        private DataDIAGNOSIS_DETAILS dIAGNOSIS_DETAILSField;

        private DataDOCUMENT_CHECKLIST dOCUMENT_CHECKLISTField;

        private DataBILLING_DETAILS bILLING_DETAILSField;

        private DataLOGIN_DETAILS lOGIN_DETAILSField;

        /// <remarks/>
        public DataHOSPITALIZATION_DETAILS HOSPITALIZATION_DETAILS
        {
            get
            {
                return this.hOSPITALIZATION_DETAILSField;
            }
            set
            {
                this.hOSPITALIZATION_DETAILSField = value;
            }
        }

        /// <remarks/>
        public DataDIAGNOSIS_DETAILS DIAGNOSIS_DETAILS
        {
            get
            {
                return this.dIAGNOSIS_DETAILSField;
            }
            set
            {
                this.dIAGNOSIS_DETAILSField = value;
            }
        }

        /// <remarks/>
        public DataDOCUMENT_CHECKLIST DOCUMENT_CHECKLIST
        {
            get
            {
                return this.dOCUMENT_CHECKLISTField;
            }
            set
            {
                this.dOCUMENT_CHECKLISTField = value;
            }
        }

        /// <remarks/>
        public DataBILLING_DETAILS BILLING_DETAILS
        {
            get
            {
                return this.bILLING_DETAILSField;
            }
            set
            {
                this.bILLING_DETAILSField = value;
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
    public partial class DataHOSPITALIZATION_DETAILS
    {

        private string tRANSACTION_FROMField;

        private byte tRANSACTION_IDField;

        private string pOLICY_NUMBERField;

        private object cERTIFICATE_NOField;

        private string mEMBER_IDField;

        private string dOBField;

        private byte cLAIMMODEField;

        private string lOSSDATEField;

        private string nOTIFYDATEField;

        private ushort nATUREOFLOSSCODEField;

        private string nATUREOFLOSSDESCField;

        private string dISCHARGEDATEField;

        private byte tYPEOFLOSSField;

        private string tYPEOFLOSSDESCField;

        private string iSRTAField;

        private string tYPEOFCLAIMField;

        private ulong hOSPITALCODEField;

        private object hOSPITALANAMEOTHERSField;

        private string eMAILIDField;

        private byte mOBISDField;

        private ulong mOBNOField;

        private object tELISDField;

        private object tELSTDField;

        private object tELNOField;

        private string aCTUALDIAGNOSISField;

        private ushort cLAIMEDAMOUNTField;

        private object dEATH_CASEField;

        private object iPD_NUMBERField;

        private object eMERGENCY_CONTACT_NAMEField;

        private object eMERGENCY_CONTACT_NUMBERField;

        private object eMERGENCY_EMAILField;

        private object fIRST_REPORTED_DATEField;

        private object rEMARKSField;

        private object aLCOHOL_CONSUMPTIONField;

        private object mLCField;

        private object mLC_FIRNUMBERField;

        private object aDMISSION_TYPEField;

        private object rOOM_CATEGORYField;

        private object sTAY_TOTAL_LENGTHField;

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
        public byte TRANSACTION_ID
        {
            get
            {
                return this.tRANSACTION_IDField;
            }
            set
            {
                this.tRANSACTION_IDField = value;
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
        public object CERTIFICATE_NO
        {
            get
            {
                return this.cERTIFICATE_NOField;
            }
            set
            {
                this.cERTIFICATE_NOField = value;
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
        public string DOB
        {
            get
            {
                return this.dOBField;
            }
            set
            {
                this.dOBField = value;
            }
        }

        /// <remarks/>
        public byte CLAIMMODE
        {
            get
            {
                return this.cLAIMMODEField;
            }
            set
            {
                this.cLAIMMODEField = value;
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
        public string NOTIFYDATE
        {
            get
            {
                return this.nOTIFYDATEField;
            }
            set
            {
                this.nOTIFYDATEField = value;
            }
        }

        /// <remarks/>
        public ushort NATUREOFLOSSCODE
        {
            get
            {
                return this.nATUREOFLOSSCODEField;
            }
            set
            {
                this.nATUREOFLOSSCODEField = value;
            }
        }

        /// <remarks/>
        public string NATUREOFLOSSDESC
        {
            get
            {
                return this.nATUREOFLOSSDESCField;
            }
            set
            {
                this.nATUREOFLOSSDESCField = value;
            }
        }

        /// <remarks/>
        public string DISCHARGEDATE
        {
            get
            {
                return this.dISCHARGEDATEField;
            }
            set
            {
                this.dISCHARGEDATEField = value;
            }
        }

        /// <remarks/>
        public byte TYPEOFLOSS
        {
            get
            {
                return this.tYPEOFLOSSField;
            }
            set
            {
                this.tYPEOFLOSSField = value;
            }
        }

        /// <remarks/>
        public string TYPEOFLOSSDESC
        {
            get
            {
                return this.tYPEOFLOSSDESCField;
            }
            set
            {
                this.tYPEOFLOSSDESCField = value;
            }
        }

        /// <remarks/>
        public string ISRTA
        {
            get
            {
                return this.iSRTAField;
            }
            set
            {
                this.iSRTAField = value;
            }
        }

        /// <remarks/>
        public string TYPEOFCLAIM
        {
            get
            {
                return this.tYPEOFCLAIMField;
            }
            set
            {
                this.tYPEOFCLAIMField = value;
            }
        }

        /// <remarks/>
        public ulong HOSPITALCODE
        {
            get
            {
                return this.hOSPITALCODEField;
            }
            set
            {
                this.hOSPITALCODEField = value;
            }
        }

        /// <remarks/>
        public object HOSPITALANAMEOTHERS
        {
            get
            {
                return this.hOSPITALANAMEOTHERSField;
            }
            set
            {
                this.hOSPITALANAMEOTHERSField = value;
            }
        }

        /// <remarks/>
        public string EMAILID
        {
            get
            {
                return this.eMAILIDField;
            }
            set
            {
                this.eMAILIDField = value;
            }
        }

        /// <remarks/>
        public byte MOBISD
        {
            get
            {
                return this.mOBISDField;
            }
            set
            {
                this.mOBISDField = value;
            }
        }

        /// <remarks/>
        public ulong MOBNO
        {
            get
            {
                return this.mOBNOField;
            }
            set
            {
                this.mOBNOField = value;
            }
        }

        /// <remarks/>
        public object TELISD
        {
            get
            {
                return this.tELISDField;
            }
            set
            {
                this.tELISDField = value;
            }
        }

        /// <remarks/>
        public object TELSTD
        {
            get
            {
                return this.tELSTDField;
            }
            set
            {
                this.tELSTDField = value;
            }
        }

        /// <remarks/>
        public object TELNO
        {
            get
            {
                return this.tELNOField;
            }
            set
            {
                this.tELNOField = value;
            }
        }

        /// <remarks/>
        public string ACTUALDIAGNOSIS
        {
            get
            {
                return this.aCTUALDIAGNOSISField;
            }
            set
            {
                this.aCTUALDIAGNOSISField = value;
            }
        }

        /// <remarks/>
        public ushort CLAIMEDAMOUNT
        {
            get
            {
                return this.cLAIMEDAMOUNTField;
            }
            set
            {
                this.cLAIMEDAMOUNTField = value;
            }
        }

        /// <remarks/>
        public object DEATH_CASE
        {
            get
            {
                return this.dEATH_CASEField;
            }
            set
            {
                this.dEATH_CASEField = value;
            }
        }

        /// <remarks/>
        public object IPD_NUMBER
        {
            get
            {
                return this.iPD_NUMBERField;
            }
            set
            {
                this.iPD_NUMBERField = value;
            }
        }

        /// <remarks/>
        public object EMERGENCY_CONTACT_NAME
        {
            get
            {
                return this.eMERGENCY_CONTACT_NAMEField;
            }
            set
            {
                this.eMERGENCY_CONTACT_NAMEField = value;
            }
        }

        /// <remarks/>
        public object EMERGENCY_CONTACT_NUMBER
        {
            get
            {
                return this.eMERGENCY_CONTACT_NUMBERField;
            }
            set
            {
                this.eMERGENCY_CONTACT_NUMBERField = value;
            }
        }

        /// <remarks/>
        public object EMERGENCY_EMAIL
        {
            get
            {
                return this.eMERGENCY_EMAILField;
            }
            set
            {
                this.eMERGENCY_EMAILField = value;
            }
        }

        /// <remarks/>
        public object FIRST_REPORTED_DATE
        {
            get
            {
                return this.fIRST_REPORTED_DATEField;
            }
            set
            {
                this.fIRST_REPORTED_DATEField = value;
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
        public object ALCOHOL_CONSUMPTION
        {
            get
            {
                return this.aLCOHOL_CONSUMPTIONField;
            }
            set
            {
                this.aLCOHOL_CONSUMPTIONField = value;
            }
        }

        /// <remarks/>
        public object MLC
        {
            get
            {
                return this.mLCField;
            }
            set
            {
                this.mLCField = value;
            }
        }

        /// <remarks/>
        public object MLC_FIRNUMBER
        {
            get
            {
                return this.mLC_FIRNUMBERField;
            }
            set
            {
                this.mLC_FIRNUMBERField = value;
            }
        }

        /// <remarks/>
        public object ADMISSION_TYPE
        {
            get
            {
                return this.aDMISSION_TYPEField;
            }
            set
            {
                this.aDMISSION_TYPEField = value;
            }
        }

        /// <remarks/>
        public object ROOM_CATEGORY
        {
            get
            {
                return this.rOOM_CATEGORYField;
            }
            set
            {
                this.rOOM_CATEGORYField = value;
            }
        }

        /// <remarks/>
        public object STAY_TOTAL_LENGTH
        {
            get
            {
                return this.sTAY_TOTAL_LENGTHField;
            }
            set
            {
                this.sTAY_TOTAL_LENGTHField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DataDIAGNOSIS_DETAILS
    {

        private object pACKAGE_NAMEField;

        private object pACKAGE_AMOUNTField;

        private object pEDField;

        private object iLLNESS_DURATIONField;

        private object iNITIAL_DIAGNOSISField;

        private object mEDICAL_CONDITIONS_KNOWNField;

        private object cLINICAL_SYMPTOMSField;

        private object dIAGNOSISField;

        private object tREATMENT_TYPEField;

        private object tREATMENT_LINEField;

        private object rEMARKSField;

        private object iCD_10_CMField;

        private object cPTField;

        private object pCSField;

        private DataDIAGNOSIS_DETAILSTREATING_DOCTOR_DETAILS[] tREATING_DOCTOR_DETAILSField;

        private object eTIOLOGYField;

        private object gPLAField;

        private object nORMAL_LSCSField;

        /// <remarks/>
        public object PACKAGE_NAME
        {
            get
            {
                return this.pACKAGE_NAMEField;
            }
            set
            {
                this.pACKAGE_NAMEField = value;
            }
        }

        /// <remarks/>
        public object PACKAGE_AMOUNT
        {
            get
            {
                return this.pACKAGE_AMOUNTField;
            }
            set
            {
                this.pACKAGE_AMOUNTField = value;
            }
        }

        /// <remarks/>
        public object PED
        {
            get
            {
                return this.pEDField;
            }
            set
            {
                this.pEDField = value;
            }
        }

        /// <remarks/>
        public object ILLNESS_DURATION
        {
            get
            {
                return this.iLLNESS_DURATIONField;
            }
            set
            {
                this.iLLNESS_DURATIONField = value;
            }
        }

        /// <remarks/>
        public object INITIAL_DIAGNOSIS
        {
            get
            {
                return this.iNITIAL_DIAGNOSISField;
            }
            set
            {
                this.iNITIAL_DIAGNOSISField = value;
            }
        }

        /// <remarks/>
        public object MEDICAL_CONDITIONS_KNOWN
        {
            get
            {
                return this.mEDICAL_CONDITIONS_KNOWNField;
            }
            set
            {
                this.mEDICAL_CONDITIONS_KNOWNField = value;
            }
        }

        /// <remarks/>
        public object CLINICAL_SYMPTOMS
        {
            get
            {
                return this.cLINICAL_SYMPTOMSField;
            }
            set
            {
                this.cLINICAL_SYMPTOMSField = value;
            }
        }

        /// <remarks/>
        public object DIAGNOSIS
        {
            get
            {
                return this.dIAGNOSISField;
            }
            set
            {
                this.dIAGNOSISField = value;
            }
        }

        /// <remarks/>
        public object TREATMENT_TYPE
        {
            get
            {
                return this.tREATMENT_TYPEField;
            }
            set
            {
                this.tREATMENT_TYPEField = value;
            }
        }

        /// <remarks/>
        public object TREATMENT_LINE
        {
            get
            {
                return this.tREATMENT_LINEField;
            }
            set
            {
                this.tREATMENT_LINEField = value;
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
        public object ICD_10_CM
        {
            get
            {
                return this.iCD_10_CMField;
            }
            set
            {
                this.iCD_10_CMField = value;
            }
        }

        /// <remarks/>
        public object CPT
        {
            get
            {
                return this.cPTField;
            }
            set
            {
                this.cPTField = value;
            }
        }

        /// <remarks/>
        public object PCS
        {
            get
            {
                return this.pCSField;
            }
            set
            {
                this.pCSField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("TREATING_DOCTOR_DETAILS")]
        public DataDIAGNOSIS_DETAILSTREATING_DOCTOR_DETAILS[] TREATING_DOCTOR_DETAILS
        {
            get
            {
                return this.tREATING_DOCTOR_DETAILSField;
            }
            set
            {
                this.tREATING_DOCTOR_DETAILSField = value;
            }
        }

        /// <remarks/>
        public object ETIOLOGY
        {
            get
            {
                return this.eTIOLOGYField;
            }
            set
            {
                this.eTIOLOGYField = value;
            }
        }

        /// <remarks/>
        public object GPLA
        {
            get
            {
                return this.gPLAField;
            }
            set
            {
                this.gPLAField = value;
            }
        }

        /// <remarks/>
        public object NORMAL_LSCS
        {
            get
            {
                return this.nORMAL_LSCSField;
            }
            set
            {
                this.nORMAL_LSCSField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DataDIAGNOSIS_DETAILSTREATING_DOCTOR_DETAILS
    {

        private object tREATING_DOCTOR_NAMEField;

        private object qUALIFICATIONField;

        private object rEGISTRATION_NUMBERField;

        private object sTATE_REGISTRATION_COUNCILField;

        /// <remarks/>
        public object TREATING_DOCTOR_NAME
        {
            get
            {
                return this.tREATING_DOCTOR_NAMEField;
            }
            set
            {
                this.tREATING_DOCTOR_NAMEField = value;
            }
        }

        /// <remarks/>
        public object QUALIFICATION
        {
            get
            {
                return this.qUALIFICATIONField;
            }
            set
            {
                this.qUALIFICATIONField = value;
            }
        }

        /// <remarks/>
        public object REGISTRATION_NUMBER
        {
            get
            {
                return this.rEGISTRATION_NUMBERField;
            }
            set
            {
                this.rEGISTRATION_NUMBERField = value;
            }
        }

        /// <remarks/>
        public object STATE_REGISTRATION_COUNCIL
        {
            get
            {
                return this.sTATE_REGISTRATION_COUNCILField;
            }
            set
            {
                this.sTATE_REGISTRATION_COUNCILField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DataDOCUMENT_CHECKLIST
    {

        private object pREAUTH_CLAIM_FORMField;

        private object mEMBERSHIP_CARDField;

        private object pOLICY_COPYField;

        private object iNVESTIGATION_REPORTField;

        private object aDMISSION_ADVISEField;

        private object dOCTORS_PRESCRIPTIONField;

        private object dISCHARGE_SUMMARYField;

        private object fINALBILL_CONSOLIDATEDField;

        private object fINALBILL_DETAILEDField;

        private object sTICKER_IMPLANTSINVOICEField;

        private object sELF_DECLARATIONField;

        private object oTHERField;

        private object iD_PROOFField;

        private object aDDRESS_PROOFField;

        /// <remarks/>
        public object PREAUTH_CLAIM_FORM
        {
            get
            {
                return this.pREAUTH_CLAIM_FORMField;
            }
            set
            {
                this.pREAUTH_CLAIM_FORMField = value;
            }
        }

        /// <remarks/>
        public object MEMBERSHIP_CARD
        {
            get
            {
                return this.mEMBERSHIP_CARDField;
            }
            set
            {
                this.mEMBERSHIP_CARDField = value;
            }
        }

        /// <remarks/>
        public object POLICY_COPY
        {
            get
            {
                return this.pOLICY_COPYField;
            }
            set
            {
                this.pOLICY_COPYField = value;
            }
        }

        /// <remarks/>
        public object INVESTIGATION_REPORT
        {
            get
            {
                return this.iNVESTIGATION_REPORTField;
            }
            set
            {
                this.iNVESTIGATION_REPORTField = value;
            }
        }

        /// <remarks/>
        public object ADMISSION_ADVISE
        {
            get
            {
                return this.aDMISSION_ADVISEField;
            }
            set
            {
                this.aDMISSION_ADVISEField = value;
            }
        }

        /// <remarks/>
        public object DOCTORS_PRESCRIPTION
        {
            get
            {
                return this.dOCTORS_PRESCRIPTIONField;
            }
            set
            {
                this.dOCTORS_PRESCRIPTIONField = value;
            }
        }

        /// <remarks/>
        public object DISCHARGE_SUMMARY
        {
            get
            {
                return this.dISCHARGE_SUMMARYField;
            }
            set
            {
                this.dISCHARGE_SUMMARYField = value;
            }
        }

        /// <remarks/>
        public object FINALBILL_CONSOLIDATED
        {
            get
            {
                return this.fINALBILL_CONSOLIDATEDField;
            }
            set
            {
                this.fINALBILL_CONSOLIDATEDField = value;
            }
        }

        /// <remarks/>
        public object FINALBILL_DETAILED
        {
            get
            {
                return this.fINALBILL_DETAILEDField;
            }
            set
            {
                this.fINALBILL_DETAILEDField = value;
            }
        }

        /// <remarks/>
        public object STICKER_IMPLANTSINVOICE
        {
            get
            {
                return this.sTICKER_IMPLANTSINVOICEField;
            }
            set
            {
                this.sTICKER_IMPLANTSINVOICEField = value;
            }
        }

        /// <remarks/>
        public object SELF_DECLARATION
        {
            get
            {
                return this.sELF_DECLARATIONField;
            }
            set
            {
                this.sELF_DECLARATIONField = value;
            }
        }

        /// <remarks/>
        public object OTHER
        {
            get
            {
                return this.oTHERField;
            }
            set
            {
                this.oTHERField = value;
            }
        }

        /// <remarks/>
        public object ID_PROOF
        {
            get
            {
                return this.iD_PROOFField;
            }
            set
            {
                this.iD_PROOFField = value;
            }
        }

        /// <remarks/>
        public object ADDRESS_PROOF
        {
            get
            {
                return this.aDDRESS_PROOFField;
            }
            set
            {
                this.aDDRESS_PROOFField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DataBILLING_DETAILS
    {

        private object rOOM_NURSING_CHARGESField;

        private object iCU_CHARGESField;

        private object oT_CHARGESField;

        private object mEDICINE_CONSUMABLE_CHARGESField;

        private object pROFESSIONAL_FEE_CHARGESField;

        private object iNVESTIGATION_CHARGESField;

        private object aMBULANCE_CHARGESField;

        private object mISCELLANEOUS_CHARGESField;

        private object pACKAGE_CHARGESField;

        private object oTHERSField;

        private object tOTAL_CHARGESField;

        /// <remarks/>
        public object ROOM_NURSING_CHARGES
        {
            get
            {
                return this.rOOM_NURSING_CHARGESField;
            }
            set
            {
                this.rOOM_NURSING_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object ICU_CHARGES
        {
            get
            {
                return this.iCU_CHARGESField;
            }
            set
            {
                this.iCU_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object OT_CHARGES
        {
            get
            {
                return this.oT_CHARGESField;
            }
            set
            {
                this.oT_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object MEDICINE_CONSUMABLE_CHARGES
        {
            get
            {
                return this.mEDICINE_CONSUMABLE_CHARGESField;
            }
            set
            {
                this.mEDICINE_CONSUMABLE_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object PROFESSIONAL_FEE_CHARGES
        {
            get
            {
                return this.pROFESSIONAL_FEE_CHARGESField;
            }
            set
            {
                this.pROFESSIONAL_FEE_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object INVESTIGATION_CHARGES
        {
            get
            {
                return this.iNVESTIGATION_CHARGESField;
            }
            set
            {
                this.iNVESTIGATION_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object AMBULANCE_CHARGES
        {
            get
            {
                return this.aMBULANCE_CHARGESField;
            }
            set
            {
                this.aMBULANCE_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object MISCELLANEOUS_CHARGES
        {
            get
            {
                return this.mISCELLANEOUS_CHARGESField;
            }
            set
            {
                this.mISCELLANEOUS_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object PACKAGE_CHARGES
        {
            get
            {
                return this.pACKAGE_CHARGESField;
            }
            set
            {
                this.pACKAGE_CHARGESField = value;
            }
        }

        /// <remarks/>
        public object OTHERS
        {
            get
            {
                return this.oTHERSField;
            }
            set
            {
                this.oTHERSField = value;
            }
        }

        /// <remarks/>
        public object TOTAL_CHARGES
        {
            get
            {
                return this.tOTAL_CHARGESField;
            }
            set
            {
                this.tOTAL_CHARGESField = value;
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

}