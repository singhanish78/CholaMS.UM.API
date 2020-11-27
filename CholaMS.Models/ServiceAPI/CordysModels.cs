using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Services.Models
{
   public class CordysModels
    {
        public class HOSPITALIZATION_DETAILS
        {
            public string TRANSACTION_FROM { get; set; }
            public string TRANSACTION_ID { get; set; }
            public string POLICY_NUMBER { get; set; }
            public string CERTIFICATE_NO { get; set; }
            public string MEMBER_ID { get; set; }
            public string DOB { get; set; }
            public string CLAIM_MODE { get; set; }
            public string LOSSDATE_TIME { get; set; }
            public string NOTIFYDATE { get; set; }
            public string NATUREOFLOSSCODE { get; set; }
            public string NATUREOFLOSSDESC { get; set; }
            public string DISCHARGEDATE { get; set; }
            public string TYPEOFLOSS { get; set; }
            public string TYPEOFLOSSDESC { get; set; }
            public string ISRTA { get; set; }
            public string TYPEOFCLAIM { get; set; }
            public string HOSPITALCODE { get; set; }
            public string HOSPITALANAMEOTHERS { get; set; }
            public string EMAILID { get; set; }
            public string MOBISD { get; set; }
            public string MOBNO { get; set; }
            public string TELISD { get; set; }
            public string TELSTD { get; set; }
            public string TELNO { get; set; }
            public string ACTUALDIAGNOSIS { get; set; }
            public string CLAIMEDAMOUNT { get; set; }
            public string DEATH_CASE { get; set; }
            public string IPD_NUMBER { get; set; }
            public string EMERGENCY_CONTACT_NAME { get; set; }
            public string EMERGENCY_CONTACT_NUMBER { get; set; }
            public string EMERGENCY_EMAIL { get; set; }
            public string FIRST_REPORTED_DATE { get; set; }
            public string ALCOHOL_CONSUMPTION { get; set; }
            public string MLC { get; set; }
            public string MLC_FIRNUMBER { get; set; }
            public string ADMISSION_TYPE { get; set; }
            public string ROOM_CATEGORY { get; set; }
            public string STAY_TOTAL_LENGTH { get; set; }
            public string REMARKS { get; set; }
        }

        public class TREATING_DOCTOR_DETAILS
        {
            public string TREATING_DOCTOR_NAME { get; set; }
            public string QUALIFICATION { get; set; }
            public string REGISTRATION_NUMBER { get; set; }
            public string STATE_REGISTRATION_COUNCIL { get; set; }
        }

        public class DIAGNOSIS_DETAILS
        {
            public string PACKAGE_NAME { get; set; }
            public string PACKAGE_AMOUNT { get; set; }
            public string PED { get; set; }
            public string ILLNESS_DURATION { get; set; }
            public string INITIAL_DIAGNOSIS { get; set; }
            public string MEDICAL_CONDITIONS_KNOWN { get; set; }
            public string CLINICAL_SYMPTOMS { get; set; }
            public string DIAGNOSIS { get; set; }
            public string TREATMENT_TYPE { get; set; }
            public string TREATMENT_LINE { get; set; }
            public string REMARKS { get; set; }
            public string ICD_10_CM { get; set; }
            public string CPT { get; set; }
            public string PCS { get; set; }
            public List<TREATING_DOCTOR_DETAILS> lstTREATING_DOCTOR_DETAILS { get; set; }
            public string ETIOLOGY { get; set; }
            public string GPLA { get; set; }
            public string NORMAL_LSCS { get; set; }
        }

        public class DOCUMENT_CHECKLIST
        {
            public string PREAUTH_CLAIM_FORM { get; set; }
            public string MEMBERSHIP_CARD { get; set; }
            public string POLICY_COPY { get; set; }
            public string INVESTIGATION_REPORT { get; set; }
            public string ADMISSION_ADVISE { get; set; }
            public string DOCTORS_PRESCRIPTION { get; set; }
            public string DISCHARGE_SUMMARY { get; set; }
            public string FINALBILL_CONSOLIDATED { get; set; }
            public string FINALBILL_DETAILED { get; set; }
            public string STICKER_IMPLANTSINVOICE { get; set; }
            public string SELF_DECLARATION { get; set; }
            public string OTHER { get; set; }
            public string ID_PROOF { get; set; }
            public string ADDRESS_PROOF { get; set; }
        }

        public class BILLING_DETAILS
        {
            public string ROOM_NURSING_CHARGES { get; set; }
            public string ICU_CHARGES { get; set; }
            public string OT_CHARGES { get; set; }
            public string MEDICINE_CONSUMABLE_CHARGES { get; set; }
            public string PROFESSIONAL_FEE_CHARGES { get; set; }
            public string INVESTIGATION_CHARGES { get; set; }
            public string AMBULANCE_CHARGES { get; set; }
            public string MISCELLANEOUS_CHARGES { get; set; }
            public string PACKAGE_CHARGES { get; set; }
            public string OTHERS { get; set; }
            public string TOTAL_CHARGES { get; set; }
        }

        public class LOGIN_DETAILS
        {
            public string USERID { get; set; }
            public string PASSWORD { get; set; }
        }

        public class InitiateHCClaimData
        {
            public HOSPITALIZATION_DETAILS HOSPITALIZATION_DETAILS { get; set; }
            public DIAGNOSIS_DETAILS DIAGNOSIS_DETAILS { get; set; }
            //public DOCUMENT_CHECKLIST DOCUMENT_CHECKLIST { get; set; }
            public DOCUMENT[] lstDOCUMENT { get; set; }
            public BILLING_DETAILS BILLING_DETAILS { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class DOCUMENT
        {
            //public string DOCUMENTCONTENT { get; set; }
            //public string DOCUMENTNAME { get; set; }
            //public string DOCUMENTTYPE { get; set; }
            //public string ISORIGINAL { get; set; }
            public string DOCUMENTCONTENT { get; set; }
            public string DOCUMENTNAME { get; set; }
            public string FILENAME { get; set; }
        }

        public class HCIntegrationForQCRData
        {
            public string TRANSACTION_FROM { get; set; }
            public string TYPE { get; set; }
            public string CLAIMREFNO { get; set; }
            public string REMARKS { get; set; }
            public DOCUMENT[] lstDOCUMENT { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class HCEnhancementRequestData
        {
            public string TRANSACTION_FROM { get; set; }
            public string CLAIMREFNO { get; set; }
            public string ENHANCMENTAMOUT { get; set; }
            public string REMARKS { get; set; }
            public DOCUMENT[] lstDOCUMENT { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class HCDocumentDownloadData
        {
            public string TRANSACTION_FROM { get; set; }
            public string DOCUMENTTYPE { get; set; }
            public string PROVIDERID { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class HCDischargeRequestData
        {
            public string CLAIMREFNO { get; set; }
            public DOCUMENT[] lstDOCUMENT { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class HCLetterGenerateandDownlaodData
        {
            public string CLAIMREFNO { get; set; }
            public string TYPE { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class GetHCMemberDetailsData
        {
            public string POLICY_NUMBER { get; set; }
            public string TRANSACTION_FROM { get; set; }
            public string CERTIFICATE_NUMBER { get; set; }
            public string CUSTOMER_TYPE { get; set; }
            public string EMPLOYEE_ID { get; set; }
            public string MEMBER_ID { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class GetHCMemberDetailsBasedonIdData
        {
            public string TRANSACTION_FROM { get; set; }
            public string POLICY_NUMBER { get; set; }
            public string MEMBER_ID { get; set; }
            public string LOSSDATE_TIME { get; set; }
            public string CERTIFICATE_NUMBER { get; set; }
            public LOGIN_DETAILS LOGIN_DETAILS { get; set; }
        }

        public class BaseResponse
        {
            public string ErrorMessage { get; set; }
            public string ErrorCode { get; set; }
            public string Status { get; set; }
            public string ResponseData { get; set; }
        }



    }
}
