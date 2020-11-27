using AutoMapper;
using CholaMS.Models.ServiceAPI;
using CholaMS.Repositary.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using CholaMS.Models.HospitalDetails;
using CholaMS.Models.DashBoard;
using static CholaMS.Services.Models.CordysModels;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace CholaMS.Repositary
{
    public class HospitalRepositary : IHospitalRepositary
    {
        private CholaProviderPortalContext _db;
        private IMapper _Map;
        private IConfiguration _Configuration;
        public HospitalRepositary(CholaProviderPortalContext db, IMapper Map, IConfiguration Configuration)
        {
            _db = db;
            _Map = Map;
            _Configuration = Configuration;
        }
        public Responce UpdateClaimStatus(IntimationUpdate objIntimationUpdate)
        {
            Responce objResponce = new Responce();
            objResponce.objFault = new Fault();

            var Claimdetails = _db.TblClaimStatus.Where(x => x.ClaimNo == objIntimationUpdate.ClaimNo).FirstOrDefault();
            if (Claimdetails != null)
            {
                Claimdetails.Status = objIntimationUpdate.ClaimStatus;
                Claimdetails.Updateddate = DateTime.Now;
                TblmstClaimstatus tblmstClaimstatus = GetStatusMapping(objIntimationUpdate.ClaimStatus);
                if (tblmstClaimstatus != null)
                {
                    Claimdetails.DashBoardId = Convert.ToInt32(tblmstClaimstatus.DashboardId);
                    Claimdetails.StatusId = Convert.ToInt32(tblmstClaimstatus.StatusId);
                }
                if (objIntimationUpdate.ClaimStatus == CrossCuttings.CrossCuttings_Constants.Status_QueryRaised)
                {
                    InsertQueryRaised(objIntimationUpdate, Claimdetails, _db);
                }
                if (objIntimationUpdate.ClaimStatus == CrossCuttings.CrossCuttings_Constants.Status_ClaimPaid)
                {
                    InsertPaymentDetails(objIntimationUpdate, Claimdetails, _db);
                }
                InsertClaimAuditTrail(Claimdetails, _db);
                _db.SaveChanges();
                objResponce.objFault.Status = true;
            }
            else
            {
                objResponce.objFault.Status = true;
                objResponce.objFault.ErrorMessage = "No Record Found";
            }
            return objResponce;
        }
        internal void InsertQueryRaised(IntimationUpdate objIntimationUpdate, TblClaimStatus objClaimStatus, CholaProviderPortalContext entity)
        {
            if (objIntimationUpdate.lstQuery != null && objIntimationUpdate.lstQuery.Count() > 0)
            {
                foreach (var item in objIntimationUpdate.lstQuery)
                {
                    TblHospitalQuery objQuery = new TblHospitalQuery();
                    objQuery.Query = item.Query;
                    objQuery.HospitalDetailsId = objClaimStatus.HospitalDetailsId;
                    objQuery.Createddate = DateTime.Now;
                    entity.TblHospitalQuery.Add(objQuery);
                }
            }
        }
        internal void InsertPaymentDetails(IntimationUpdate objIntimationUpdate, TblClaimStatus objClaimStatus, CholaProviderPortalContext entity)
        {
            if (objIntimationUpdate.objPaidDetails != null)
            {
                TblHospitalPaymentDetails objPaymentDetails = new TblHospitalPaymentDetails();
                objPaymentDetails = _Map.Map<TblHospitalPaymentDetails>(objIntimationUpdate.objPaidDetails);
                objPaymentDetails.HospitalDetailsId = objClaimStatus.HospitalDetailsId;
                objPaymentDetails.CreatedDate = DateTime.Now;
                entity.TblHospitalPaymentDetails.Add(objPaymentDetails);
            }
        }
        internal void InsertClaimAuditTrail( TblClaimStatus objClaimStatus, CholaProviderPortalContext entity)
        {
            TblClaimAudittrail objAudit = new TblClaimAudittrail();
            objAudit.ClaimNo = objClaimStatus.ClaimNo;
            objAudit.DashBoardId = objClaimStatus.DashBoardId;
            objAudit.Status = objClaimStatus.Status;
            objAudit.StatusId = objClaimStatus.StatusId;
            objAudit.Createddate = DateTime.Now;
            objAudit.HospitalDetailsId = objClaimStatus.HospitalDetailsId;
            entity.TblClaimAudittrail.Add(objAudit);
        }
        public Responce UploadOfflineClaims(Servicedetails objServicedetails)
        {
            Responce objResponce = new Responce();
            objResponce.objFault = new Fault();
            var Claimdetails = _db.TblClaimStatus.Where(x => x.ClaimNo == objServicedetails.ClaimNo).FirstOrDefault();
            if (Claimdetails == null)
            {
                TblHospitalDetails objHospitaldetails = new TblHospitalDetails();
                TblDiagnosis objTblDiagnosis = new TblDiagnosis();
                TblBilling objTblBilling = new TblBilling();
                TblClaimStatus objTblClaimStatus = new TblClaimStatus();
                objHospitaldetails = _Map.Map<TblHospitalDetails>(objServicedetails.objHospitalDetaills);
                objTblDiagnosis = _Map.Map<TblDiagnosis>(objServicedetails.objDiagnosisDetails);
                objTblDiagnosis.Isvalid = true;
                if (objServicedetails.objDiagnosisDetails != null)
                {
                    if (objServicedetails.objDiagnosisDetails.lstDoctorDetails != null && objServicedetails.objDiagnosisDetails.lstDoctorDetails.Count() > 0)
                    {
                        foreach (var item in objServicedetails.objDiagnosisDetails.lstDoctorDetails)
                        {
                            TblDoctorDetails objTblDoctorDetails = new TblDoctorDetails();
                            objTblDoctorDetails = _Map.Map<TblDoctorDetails>(item);
                            objTblDoctorDetails.Diagnosis = objTblDiagnosis;
                            objTblDiagnosis.TblDoctorDetails.Add(objTblDoctorDetails);
                        }
                    }
                    if (objServicedetails.objDiagnosisDetails.lstCPT != null && objServicedetails.objDiagnosisDetails.lstCPT.Count() > 0)
                    {
                        foreach (var item in objServicedetails.objDiagnosisDetails.lstCPT)
                        {
                            TblCpt objTblCpt = new TblCpt();
                            objTblCpt.Cpt = item.CPTID;
                            objTblCpt.Diagnosis = objTblDiagnosis;
                            objTblDiagnosis.TblCpt.Add(objTblCpt);
                        }
                    }
                    if (objServicedetails.objDiagnosisDetails.lstICD != null && objServicedetails.objDiagnosisDetails.lstICD.Count() > 0)
                    {
                        foreach (var item in objServicedetails.objDiagnosisDetails.lstICD)
                        {
                            TblIcd objTblICD = new TblIcd();
                            objTblICD.Icd = item.ICDID;
                            objTblICD.Diagnosis = objTblDiagnosis;
                            objTblDiagnosis.TblIcd.Add(objTblICD);
                        }
                    }
                    if (objServicedetails.objDiagnosisDetails.lstPCS != null && objServicedetails.objDiagnosisDetails.lstPCS.Count() > 0)
                    {
                        foreach (var item in objServicedetails.objDiagnosisDetails.lstPCS)
                        {
                            TblPcs objTblpcs = new TblPcs();
                            objTblpcs.Pcs = item.PCSID;
                            objTblpcs.Diagnosis = objTblDiagnosis;
                            objTblDiagnosis.TblPcs.Add(objTblpcs);
                        }
                    }
                }
                objTblBilling = _Map.Map<TblBilling>(objServicedetails.objBillingDetails);
                objTblBilling.HospitalDetails = objHospitaldetails;
                objTblDiagnosis.HospitalDetails = objHospitaldetails;
                objTblClaimStatus.Status = objServicedetails.ClaimStatus;
                objTblClaimStatus.ClaimNo = objServicedetails.ClaimNo;
                objTblClaimStatus.Createddate = DateTime.Now;
                objHospitaldetails.ClaimNo = objServicedetails.ClaimNo;
                objTblClaimStatus.ProviderId = objServicedetails.objHospitalDetaills.ProviderId;
                TblmstClaimstatus tblmstClaimstatus = GetStatusMapping(objServicedetails.ClaimStatus);
                if (tblmstClaimstatus != null)
                {
                    objTblClaimStatus.DashBoardId = Convert.ToInt32(tblmstClaimstatus.DashboardId);
                    objTblClaimStatus.StatusId = Convert.ToInt32(tblmstClaimstatus.StatusId);
                    TblClaimAudittrail objAudit = new TblClaimAudittrail();
                    objAudit.ClaimNo = objServicedetails.ClaimNo;
                    objAudit.DashBoardId = objTblClaimStatus.DashBoardId;
                    objAudit.Status = objServicedetails.ClaimStatus;
                    objAudit.StatusId = objTblClaimStatus.StatusId;
                    objAudit.Createddate = DateTime.Now;
                    objAudit.HospitalDetails = objHospitaldetails;
                    _db.TblClaimAudittrail.Add(objAudit);
                }
                objTblClaimStatus.HospitalDetails = objHospitaldetails;
                //InsertClaimAuditTrail(Claimdetails, _db);
                _db.TblBilling.Add(objTblBilling);
                _db.TblDiagnosis.Add(objTblDiagnosis);
                _db.TblClaimStatus.Add(objTblClaimStatus);
                _db.TblHospitalDetails.Add(objHospitaldetails);
                _db.SaveChanges();
                objResponce.objFault.Status = true;
            }
            else
            {
                objResponce.objFault.Status = false;
                objResponce.objFault.ErrorMessage = "Record Already Available for Claim No-" + objServicedetails.ClaimNo;
            }
            return objResponce;
        }

        public IEnumerable<DashBoardCount> LoadDashBoardCount(string ProviderID)
        {
            IEnumerable<DashBoardCount> lstDashBoardCount = Enumerable.Empty<DashBoardCount>();
            var DashBoardCount = _db.VmGetDashBoardCount.FromSqlRaw("dbo.USP_GetDashBoardCount @ProviderName = {0} ", ProviderID).ToListAsync().Result.ToList();
            var Maspermission = _db.TblMasPermission.Where(x => x.ItemDescription == "DashBoard").ToList();
            if (DashBoardCount != null)
            {
                lstDashBoardCount = (from item in Maspermission
                                     join item1 in DashBoardCount on item.PermissionId equals item1.DashBoardid into ml
                                     from item1 in ml.DefaultIfEmpty()
                                     select new DashBoardCount
                                     {
                                         Count = item1 != null ? item1.Count : 0,
                                         DashBoardName = item.ItemType,
                                         DashBoardID = item.PermissionId,
                                         ImgPath = item.ImagePath
                                     }).ToList();
            }


            return lstDashBoardCount;
        }

        public IEnumerable<MemberDetails> LoadDashBoard(string ProviderID, string DashBoardType)
        {
            IEnumerable<MemberDetails> lstMemberDetails = Enumerable.Empty<MemberDetails>();
            var DashBoard = _db.VmGetDashBoardDetails.FromSqlRaw("dbo.USP_GetDashBoardDetails @ProviderName = {0} ,@DashBoardType={1}", ProviderID, DashBoardType).ToListAsync().Result.ToList();
            if (DashBoard != null)
            {
                lstMemberDetails = (from item in DashBoard
                                    select new MemberDetails
                                    {
                                        AdmissionDate = item.AdmissionDate,
                                        ClaimNo = item.ClaimNo,
                                        ClaimStatus = item.ClaimStatus,
                                        DischangeDate = item.Dischargedate,
                                        HospitalID = item.HospitalDetailsId,
                                        MemberID = item.MemberId,
                                        PatientName = item.PatientName,
                                        //row.claimStatus === 'Pre-Auth Approved' || row.claimStatus === 'Query Raised' || row.claimStatus === 'Claim Paid' || row.claimStatus === 'Pre-Auth Denied' || row.claimStatus === 'Claim Approved' || row.claimStatus === 'Claim Rejected'"
                                        islink = item.ClaimStatus == "Pre-Auth Approved" || item.ClaimStatus == "Query Raised" || item.ClaimStatus == "Claim Paid" || item.ClaimStatus == "Pre-Auth Denied" || item.ClaimStatus == "Claim Approved" || item.ClaimStatus == "Claim Rejected" ? true : false
                                    }).ToList();
            }
            return lstMemberDetails;
        }
        public TblmstClaimstatus GetStatusMapping(string Status)
        {
            return _db.TblmstClaimstatus.Where(x => x.INubeProviderPortalStatus == Status.Trim()).FirstOrDefault();
        }
        public InitiateHCClaimData MapInitiateHCClaimService(BillingDetails objBillingDetails)
        {
            Servicedetails objServicedetails = new Servicedetails();
            objServicedetails.objHospitalDetaills = FetchHospitalDetaillsByID(objBillingDetails.ClaimNo);
            objServicedetails.objDiagnosisDetails = FetchDiagnosisDetails(objBillingDetails.ClaimNo);
            var doclist = MapUploadedDoc(objServicedetails.objHospitalDetaills.HospitalDetailsID);
            objServicedetails.objBillingDetails = objBillingDetails;
            InitiateHCClaimData objInitiateHCClaimData = new InitiateHCClaimData();
            objInitiateHCClaimData.BILLING_DETAILS = new BILLING_DETAILS();
            objInitiateHCClaimData.DIAGNOSIS_DETAILS = new DIAGNOSIS_DETAILS();
            if (doclist.Item1)
            {
                objInitiateHCClaimData.lstDOCUMENT = doclist.Item2;
            }
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS = new HOSPITALIZATION_DETAILS();
            objInitiateHCClaimData.LOGIN_DETAILS = new LOGIN_DETAILS();
            #region Billing
            if (objServicedetails.objBillingDetails != null)
            {
                objInitiateHCClaimData.BILLING_DETAILS.AMBULANCE_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.AmbulanceCharges);
                objInitiateHCClaimData.BILLING_DETAILS.MISCELLANEOUS_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.MiscellaneousCharges);
                objInitiateHCClaimData.BILLING_DETAILS.MEDICINE_CONSUMABLE_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.MedicineConsumableCharges);
                objInitiateHCClaimData.BILLING_DETAILS.INVESTIGATION_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.InvestigationCharges);
                objInitiateHCClaimData.BILLING_DETAILS.ICU_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.Icucharges);
                objInitiateHCClaimData.BILLING_DETAILS.ROOM_NURSING_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.RoomNursingCharges);
                objInitiateHCClaimData.BILLING_DETAILS.OT_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.Otcharges);
                objInitiateHCClaimData.BILLING_DETAILS.OTHERS = Convert.ToString(objServicedetails.objBillingDetails.Others);
                objInitiateHCClaimData.BILLING_DETAILS.PROFESSIONAL_FEE_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.ProfessionalFeeCharges);
                objInitiateHCClaimData.BILLING_DETAILS.PACKAGE_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.PackageCharges);
                objInitiateHCClaimData.BILLING_DETAILS.TOTAL_CHARGES = Convert.ToString(objServicedetails.objBillingDetails.TotalCharges);
            }
            #endregion
            #region Diagnosis
            if (objServicedetails.objDiagnosisDetails != null)
            {
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.lstTREATING_DOCTOR_DETAILS = new List<TREATING_DOCTOR_DETAILS>();
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.PACKAGE_NAME = objServicedetails.objDiagnosisDetails.PackageName;
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.PACKAGE_AMOUNT = Convert.ToString(objServicedetails.objDiagnosisDetails.PackageAmount);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.PED = Convert.ToString(objServicedetails.objDiagnosisDetails.Ped);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.ILLNESS_DURATION = Convert.ToString(objServicedetails.objDiagnosisDetails.DurationofIllness);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.INITIAL_DIAGNOSIS = Convert.ToString(objServicedetails.objDiagnosisDetails.InitialDiagnosis);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.MEDICAL_CONDITIONS_KNOWN = Convert.ToString(objServicedetails.objDiagnosisDetails.MedicalConditionsKnown);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.CLINICAL_SYMPTOMS = Convert.ToString(objServicedetails.objDiagnosisDetails.ClinicalSymptoms);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.DIAGNOSIS = Convert.ToString(objServicedetails.objDiagnosisDetails.Diagnosis);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.TREATMENT_TYPE = Convert.ToString(objServicedetails.objDiagnosisDetails.TreatmentType);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.TREATMENT_LINE = Convert.ToString(objServicedetails.objDiagnosisDetails.LineOfTreatment);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.REMARKS = Convert.ToString(objServicedetails.objDiagnosisDetails.Remarks);
                if(objServicedetails.objDiagnosisDetails!=null && objServicedetails.objDiagnosisDetails.lstICD.Count() > 0)
                {
                    string text = string.Empty;
                    foreach(var item in objServicedetails.objDiagnosisDetails.lstICD)
                    {
                        if (string.IsNullOrEmpty(text))
                            text = item.ICDID;
                        else
                            text = text + "," + item.ICDID;
                    }
                    objInitiateHCClaimData.DIAGNOSIS_DETAILS.ICD_10_CM = text;
                }
                if (objServicedetails.objDiagnosisDetails != null && objServicedetails.objDiagnosisDetails.lstCPT.Count() > 0)
                {
                    string text = string.Empty;
                    foreach (var item in objServicedetails.objDiagnosisDetails.lstCPT)
                    {
                        if (string.IsNullOrEmpty(text))
                            text = item.CPTID;
                        else
                            text = text + "," + item.CPTID;
                    }
                    objInitiateHCClaimData.DIAGNOSIS_DETAILS.CPT = text;
                }
                if (objServicedetails.objDiagnosisDetails != null && objServicedetails.objDiagnosisDetails.lstPCS.Count() > 0)
                {
                    string text = string.Empty;
                    foreach (var item in objServicedetails.objDiagnosisDetails.lstPCS)
                    {
                        if (string.IsNullOrEmpty(text))
                            text = item.PCSID;
                        else
                            text = text + "," + item.PCSID;
                    }
                    objInitiateHCClaimData.DIAGNOSIS_DETAILS.PCS = text;
                }
                //objInitiateHCClaimData.DIAGNOSIS_DETAILS.ICD_10_CM = "Q65.2,Q65.3,Q65.4";//string.Join(",", objServicedetails.objDiagnosisDetails.lstICD);
                //objInitiateHCClaimData.DIAGNOSIS_DETAILS.CPT = "99201,99499,99498"; //string.Join(",", objServicedetails.objDiagnosisDetails.lstCPT);
                //objInitiateHCClaimData.DIAGNOSIS_DETAILS.PCS = "001607A,001707B,001707B";//string.Join(",", objServicedetails.objDiagnosisDetails.lstPCS);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.ETIOLOGY = Convert.ToString(objServicedetails.objDiagnosisDetails.Etiology);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.GPLA = Convert.ToString(objServicedetails.objDiagnosisDetails.Gpla);
                objInitiateHCClaimData.DIAGNOSIS_DETAILS.NORMAL_LSCS = Convert.ToString(objServicedetails.objDiagnosisDetails.NormalLscs);
                if (objServicedetails.objDiagnosisDetails.lstDoctorDetails != null)
                {
                    foreach (var item in objServicedetails.objDiagnosisDetails.lstDoctorDetails)
                    {
                        TREATING_DOCTOR_DETAILS obj = new TREATING_DOCTOR_DETAILS();
                        obj.QUALIFICATION = item.Qualification;
                        obj.TREATING_DOCTOR_NAME = item.TreatingDoctorName;
                        obj.REGISTRATION_NUMBER = item.RegistrationNumber;
                        obj.STATE_REGISTRATION_COUNCIL = item.StateRegistrationCouncil;
                        objInitiateHCClaimData.DIAGNOSIS_DETAILS.lstTREATING_DOCTOR_DETAILS.Add(obj);
                    }
                }
            }
            #endregion
            #region Hospitaldetails
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TRANSACTION_FROM = "INUBE";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TRANSACTION_ID = objBillingDetails.ClaimNo;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.POLICY_NUMBER = objServicedetails.objHospitalDetaills.PolicyNumber;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.CERTIFICATE_NO = objServicedetails.objHospitalDetaills.CertificateNumber;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.MEMBER_ID = objServicedetails.objHospitalDetaills.MemberId;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.DOB = objServicedetails.objHospitalDetaills.DateOFBirth.ToString();
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.CLAIM_MODE = "101";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.LOSSDATE_TIME = Convert.ToString(objServicedetails.objHospitalDetaills.LossDateTime);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.ACTUALDIAGNOSIS = "";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.NOTIFYDATE = DateTime.Now.ToString();
            var PolicySplit = objServicedetails.objHospitalDetaills.PolicyNumber.Split('/');
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.NATUREOFLOSSCODE = GetNolCode(PolicySplit[0]);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.NATUREOFLOSSDESC = "NULL";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.DISCHARGEDATE = Convert.ToString(objServicedetails.objHospitalDetaills.Dod);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TYPEOFLOSS = objServicedetails.objHospitalDetaills.LossType;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TYPEOFLOSSDESC = "NULL";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.ISRTA = objServicedetails.objHospitalDetaills.Rta;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TYPEOFCLAIM = "Hospitalization";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.HOSPITALCODE = objServicedetails.objHospitalDetaills.ProviderId;
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.HOSPITALANAMEOTHERS = "NULL";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.CLAIMEDAMOUNT = Convert.ToString(objBillingDetails.TotalCharges);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.EMAILID = Convert.ToString(objServicedetails.objHospitalDetaills.EmergencyEmail);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.MOBISD = "91";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.MOBNO = Convert.ToString(objServicedetails.objHospitalDetaills.EmergencyContactNumber);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TELISD = "";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TELSTD = "";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.TELNO = "";
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.DEATH_CASE = Convert.ToString(objServicedetails.objHospitalDetaills.DeathCase);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.IPD_NUMBER = Convert.ToString(objServicedetails.objHospitalDetaills.Ipdnumber);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.EMERGENCY_CONTACT_NAME = Convert.ToString(objServicedetails.objHospitalDetaills.EmergencyContactName);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.EMERGENCY_CONTACT_NUMBER = Convert.ToString(objServicedetails.objHospitalDetaills.EmergencyContactNumber);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.EMERGENCY_EMAIL = Convert.ToString(objServicedetails.objHospitalDetaills.EmergencyEmail);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.FIRST_REPORTED_DATE = Convert.ToString(objServicedetails.objHospitalDetaills.FirstReportedDate);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.REMARKS = Convert.ToString(objServicedetails.objHospitalDetaills.Remarks);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.ALCOHOL_CONSUMPTION = Convert.ToString(objServicedetails.objHospitalDetaills.AlcoholConsumption);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.MLC = Convert.ToString(objServicedetails.objHospitalDetaills.Mlcradio);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.MLC_FIRNUMBER = Convert.ToString(objServicedetails.objHospitalDetaills.MlcFirnumber);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.ADMISSION_TYPE = Convert.ToString(objServicedetails.objHospitalDetaills.AdmissionType);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.ROOM_CATEGORY = Convert.ToString(objServicedetails.objHospitalDetaills.RoomCategory);
            objInitiateHCClaimData.HOSPITALIZATION_DETAILS.STAY_TOTAL_LENGTH = Convert.ToString(objServicedetails.objHospitalDetaills.TotalLengthOfStay);

            #endregion
            #region Login
            objInitiateHCClaimData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objInitiateHCClaimData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            #endregion
            return objInitiateHCClaimData;

        }
        public GetHCMemberDetailsData MapGetHCMemberDetailsData(IntimatePreAuth objIntimatePreAuth)
        {
            GetHCMemberDetailsData objGetHCMemberDetailsData = new GetHCMemberDetailsData();
            objGetHCMemberDetailsData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objGetHCMemberDetailsData.POLICY_NUMBER = objIntimatePreAuth.PolicyNo;
            objGetHCMemberDetailsData.MEMBER_ID = objIntimatePreAuth.MemberID;
            objGetHCMemberDetailsData.CUSTOMER_TYPE = objIntimatePreAuth.ClientType;
            objGetHCMemberDetailsData.EMPLOYEE_ID = objIntimatePreAuth.EmployeeID;
            objGetHCMemberDetailsData.TRANSACTION_FROM = "INUBE";
            objGetHCMemberDetailsData.CERTIFICATE_NUMBER = objIntimatePreAuth.CretiticateNumber;
            #region Login
            objGetHCMemberDetailsData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objGetHCMemberDetailsData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            #endregion
            return objGetHCMemberDetailsData;
        }
        public GetHCMemberDetailsBasedonIdData MapGetHCMemberDetailsBasedonId(IntimatePreAuthResponce objIntimatePreAuth)
        {
            GetHCMemberDetailsBasedonIdData objGetHCMemberDetailsData = new GetHCMemberDetailsBasedonIdData();
            objGetHCMemberDetailsData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objGetHCMemberDetailsData.POLICY_NUMBER = objIntimatePreAuth.PolicyNo;
            objGetHCMemberDetailsData.CERTIFICATE_NUMBER = objIntimatePreAuth.CretiticateNumber;
            objGetHCMemberDetailsData.MEMBER_ID = objIntimatePreAuth.MemberID;
            objGetHCMemberDetailsData.LOSSDATE_TIME = Convert.ToString(objIntimatePreAuth.DateOFAdmission);
            objGetHCMemberDetailsData.TRANSACTION_FROM = "INUBE";
            #region Login
            objGetHCMemberDetailsData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objGetHCMemberDetailsData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            #endregion
            return objGetHCMemberDetailsData;
        }
        public HCIntegrationForQCRData MapHCIntegrationForQCR(QueryRequest objQueryRequest)
        {
            HCIntegrationForQCRData objHCIntegrationForQCRData = new HCIntegrationForQCRData();
            objHCIntegrationForQCRData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objHCIntegrationForQCRData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objHCIntegrationForQCRData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            int TotalDoc = 0;
            foreach (var item in objQueryRequest.lstDocList.Where(x => x.IsRequiredFile == "true"))
            {
                foreach (var item1 in item.lstFile)
                {
                    TotalDoc++;
                }
            }
            objHCIntegrationForQCRData.lstDOCUMENT = new DOCUMENT[TotalDoc];
            int count = 0;
            foreach (var item in objQueryRequest.lstDocList)
            {
                foreach (var item1 in item.lstFile)
                {


                    objHCIntegrationForQCRData.lstDOCUMENT[count] = new DOCUMENT();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTCONTENT = item1.FilePath.Trim();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTNAME = item.ID.ToString();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].FILENAME = item1.FileName;
                    count++;
                }

            }
            objHCIntegrationForQCRData.REMARKS = objQueryRequest.Remarks;
            objHCIntegrationForQCRData.CLAIMREFNO = objQueryRequest.Claimrefno;
            objHCIntegrationForQCRData.TYPE = objQueryRequest.Type;
            objHCIntegrationForQCRData.TRANSACTION_FROM = "INUBE";
            return objHCIntegrationForQCRData;
        }
        public HCEnhancementRequestData MapHCEnhancementRequest(QueryRequest objQueryRequest)
        {
            HCEnhancementRequestData objHCIntegrationForQCRData = new HCEnhancementRequestData();
            objHCIntegrationForQCRData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objHCIntegrationForQCRData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objHCIntegrationForQCRData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            objHCIntegrationForQCRData.ENHANCMENTAMOUT = objQueryRequest.EnAmount;
            objHCIntegrationForQCRData.CLAIMREFNO = objQueryRequest.Claimrefno;
            objHCIntegrationForQCRData.REMARKS = objQueryRequest.Remarks;
            int TotalDoc = 0;
            foreach (var item in objQueryRequest.lstDocList.Where(x => x.IsRequiredFile == "true"))
            {
                foreach (var item1 in item.lstFile)
                {
                    TotalDoc++;
                }
            }
            objHCIntegrationForQCRData.lstDOCUMENT = new DOCUMENT[TotalDoc];
            int count = 0;
            foreach (var item in objQueryRequest.lstDocList)
            {
                foreach (var item1 in item.lstFile)
                {


                    objHCIntegrationForQCRData.lstDOCUMENT[count] = new DOCUMENT();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTCONTENT = item1.FilePath.Trim();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTNAME = item.ID.ToString();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].FILENAME = item1.FileName;
                    count++;
                }

            }
            objHCIntegrationForQCRData.TRANSACTION_FROM = "INUBE";
            return objHCIntegrationForQCRData;
        }
        public HCDocumentDownloadData MapHCDocumentDownload(QueryRequest objQueryRequest)
        {
            HCDocumentDownloadData objHCIntegrationForQCRData = new HCDocumentDownloadData();
            objHCIntegrationForQCRData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objHCIntegrationForQCRData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objHCIntegrationForQCRData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            objHCIntegrationForQCRData.DOCUMENTTYPE = objQueryRequest.lstDocList[0].DocumentName;
            objHCIntegrationForQCRData.PROVIDERID = objQueryRequest.Claimrefno;
            objHCIntegrationForQCRData.TRANSACTION_FROM = "INUBE";
            return objHCIntegrationForQCRData;
        }
        public HCDischargeRequestData MapHCDischargeRequest(QueryRequest objQueryRequest)
        {
            HCDischargeRequestData objHCIntegrationForQCRData = new HCDischargeRequestData();
            objHCIntegrationForQCRData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objHCIntegrationForQCRData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objHCIntegrationForQCRData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            objHCIntegrationForQCRData.CLAIMREFNO = objQueryRequest.Claimrefno;
            int TotalDoc = 0;
            foreach (var item in objQueryRequest.lstDocList.Where(x => x.IsRequiredFile == "true"))
            {
                foreach (var item1 in item.lstFile)
                {
                    TotalDoc++;
                }
            }
            objHCIntegrationForQCRData.lstDOCUMENT = new DOCUMENT[TotalDoc];
            int count = 0;
            foreach (var item in objQueryRequest.lstDocList)
            {
                foreach (var item1 in item.lstFile)
                {


                    objHCIntegrationForQCRData.lstDOCUMENT[count] = new DOCUMENT();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTCONTENT = item1.FilePath.Trim();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].DOCUMENTNAME = item.ID.ToString();
                    objHCIntegrationForQCRData.lstDOCUMENT[count].FILENAME = item1.FileName;
                    count++;
                }

            }
            return objHCIntegrationForQCRData;
        }
        public HCLetterGenerateandDownlaodData MapHCLetterGenerateandDownlaod(GenerateLetter objGenerateLetter)
        {
            string ClaimNo = string.Empty;
            if (!string.IsNullOrEmpty(objGenerateLetter.GenerateLetterClaimOrDate))
            {
                if (objGenerateLetter.GenerateLetterClaimOrDate == "0")
                {
                    var ListClaim = objGenerateLetter.ClaimNo.Split(',');
                    if (ListClaim != null)
                    {
                        foreach (var item in ListClaim)
                        {
                            var details = _db.TblClaimStatus.Where(x => x.ClaimNo == item && x.ProviderId == objGenerateLetter.ProviderID).FirstOrDefault();
                            if (details != null)
                            {
                                if (string.IsNullOrEmpty(ClaimNo))
                                    ClaimNo = item;
                                else
                                    ClaimNo = ClaimNo + "," + item;
                            }
                        }
                    }

                }
                else
                {

                    var details = (from obj in _db.TblClaimStatus
                                   where obj.Createddate >= objGenerateLetter.FromDate && obj.Createddate <= objGenerateLetter.ToDate
                                   && obj.ProviderId == objGenerateLetter.ProviderID
                                   select obj.ClaimNo).ToList();
                    if (details != null && details.Count() > 0)
                    {
                        ClaimNo = string.Join(",", details);
                    }

                }
            }
            else
            {
                ClaimNo = objGenerateLetter.ClaimNo;
            }
            HCLetterGenerateandDownlaodData objHCIntegrationForQCRData = new HCLetterGenerateandDownlaodData();
            objHCIntegrationForQCRData.LOGIN_DETAILS = new LOGIN_DETAILS();
            objHCIntegrationForQCRData.LOGIN_DETAILS.USERID = _Configuration.GetSection("AppSettings:USERID").Value;
            objHCIntegrationForQCRData.LOGIN_DETAILS.PASSWORD = _Configuration.GetSection("AppSettings:PASSWORD").Value;
            objHCIntegrationForQCRData.CLAIMREFNO = ClaimNo;
            var ListClaim1 = ClaimNo.Split(',');
            if (ListClaim1.Length > 1)
                objHCIntegrationForQCRData.TYPE = "DL";
            else
                objHCIntegrationForQCRData.TYPE = "GL";
            return objHCIntegrationForQCRData;
        }
        public IEnumerable<ClaimSearchResponce> ClaimSearch(ClaimSearch claimSearch)
        {
            IEnumerable<ClaimSearchResponce> lstClaimSearch = Enumerable.Empty<ClaimSearchResponce>();
            var ClaimSearch = _db.VmUspClaimSearch.FromSqlRaw("dbo.USP_ClaimSearch @ClaimNo = {0} ,@UHID={1},@PolicyNo={2},@PatientName={3},@IPDNumber={4},@DOAFrom={5},@DOATo={6},@DODFrom={7},@DODTo={8},@ProviderID={9}",
                claimSearch.ClaimNo, claimSearch.UHID, claimSearch.PolicyNo, claimSearch.PatientName, claimSearch.IPDNumber, claimSearch.DOAFrom, claimSearch.DOATo, claimSearch.DODFrom, claimSearch.DODTo,claimSearch.ProviderID).ToListAsync().Result.ToList();
            if (ClaimSearch != null)
            {
                lstClaimSearch = (from item in ClaimSearch
                                  select new ClaimSearchResponce
                                  {
                                      Claimno = item.ClaimNo,
                                      Claimstatus = item.Status,
                                      DOA = item.Doa,
                                      DOD = item.Dod,
                                      MemberID = item.MemberId,
                                      PatientName = item.PatientName
                                  }).ToList();
            }
            return lstClaimSearch;
        }
        public IEnumerable<PaymentSearchResponce> PaymentSearch(PaymentSearch objPaymentSearch)
        {
            IEnumerable<PaymentSearchResponce> lstPaymentSearch = Enumerable.Empty<PaymentSearchResponce>();
            var PaymentSearch = _db.VmUspPaymentSearch.FromSqlRaw("dbo.USP_PaymentSearch @PaymentStatus = {0} ,@DOAFrom={1},@DOATo={2},@ProviderID={3}",
               objPaymentSearch.Type, objPaymentSearch.DOAFrom, objPaymentSearch.DOATo, objPaymentSearch.ProviderID).ToListAsync().Result.ToList();
            if (PaymentSearch != null)
            {
                lstPaymentSearch = (from item in PaymentSearch
                                    select new PaymentSearchResponce
                                    {
                                        Claimno = item.ClaimNo,
                                        PatientName = item.PatientName,
                                        Claimstatus = item.Status,
                                        Claimtype = item.ClaimType,
                                        Psd = item.PolicyEndDate
                                    }).ToList();
            }
            return lstPaymentSearch;
        }
        public Tuple<bool, string> SaveHospitalDetaills(HospitalDetaills objHospitalDetaills)
        {
            var HospitalDetaills = _db.TblHospitalDetails.Where(x => x.HospitalDetailsId == objHospitalDetaills.HospitalDetailsID).FirstOrDefault();
            if (HospitalDetaills == null)
            {
                HospitalDetaills = _Map.Map<TblHospitalDetails>(objHospitalDetaills);
                TblClaimStatus objTblClaimStatus = new TblClaimStatus();
                objTblClaimStatus.Status = "Draft Pre-Auth";
                objTblClaimStatus.Createddate = DateTime.Now;
                objTblClaimStatus.ClaimNo = HospitalDetaills.ClaimNo = GeneratenextNumber("ClaimNo");
                objTblClaimStatus.ProviderId = objHospitalDetaills.ProviderId;
                objTblClaimStatus.DashBoardId = 1;
                objTblClaimStatus.StatusId = 112;
                objTblClaimStatus.HospitalDetails = HospitalDetaills;
                _db.TblHospitalDetails.Add(HospitalDetaills);
                _db.TblClaimStatus.Add(objTblClaimStatus);
                _db.SaveChanges();
            }
            else
            {
                HospitalDetaills.DeathCase = objHospitalDetaills.DeathCase;
                HospitalDetaills.TotalLengthOfStay = objHospitalDetaills.TotalLengthOfStay;
                HospitalDetaills.LossType = objHospitalDetaills.LossType;
                HospitalDetaills.Ipdnumber = objHospitalDetaills.Ipdnumber;
                HospitalDetaills.EmergencyContactName = objHospitalDetaills.EmergencyContactName;
                HospitalDetaills.EmergencyContactNumber = objHospitalDetaills.EmergencyContactNumber;
                HospitalDetaills.EmergencyEmail = objHospitalDetaills.EmergencyEmail;
                HospitalDetaills.FirstReportedDate = objHospitalDetaills.FirstReportedDate;
                HospitalDetaills.Remarks = objHospitalDetaills.EmergencyContactName;
                HospitalDetaills.Rta = objHospitalDetaills.Rta;
                HospitalDetaills.AlcoholConsumption = objHospitalDetaills.AlcoholConsumption;
                HospitalDetaills.Mlcradio = objHospitalDetaills.Mlcradio;
                HospitalDetaills.MlcFirnumber = objHospitalDetaills.MlcFirnumber;
                HospitalDetaills.AdmissionType = objHospitalDetaills.AdmissionType;
                HospitalDetaills.Doa = objHospitalDetaills.Doa;
                HospitalDetaills.Dod = objHospitalDetaills.Dod;
                //HospitalDetaills.TimeOfDischarge = objHospitalDetaills.TimeOfDischarge;
                //HospitalDetaills.RequestAmount = objHospitalDetaills.RequestAmount;
                HospitalDetaills.RoomCategory = objHospitalDetaills.RoomCategory;
                HospitalDetaills.LossDateTime = objHospitalDetaills.LossDateTime;
                _db.SaveChanges();
            }
            return new Tuple<bool, string>(true, HospitalDetaills.ClaimNo);
        }
        public string GeneratenextNumber(string Type)
        {


            var details = _db.VwUspGetNextQuoteNumber.FromSqlRaw("dbo.usp_GetNextQuoteNumber @Numberingtype = {0}", Type).ToListAsync().Result.FirstOrDefault();
            return
                DateTime.Now.Day.ToString().PadLeft(2, '0') +
                DateTime.Now.Month.ToString().PadLeft(2, '0') +
                DateTime.Now.Year.ToString().Substring(2, 2) +
                Convert.ToString(details.Nextnumber).PadLeft(6, '0');

        }
        public HospitalDetaills FetchHospitalDetaills(string ClaimNo)
        {
            HospitalDetaills objHospitalDetaills = new HospitalDetaills();
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).FirstOrDefault();
            if (Hospital != null)
            {
                objHospitalDetaills = _Map.Map<HospitalDetaills>(Hospital);
            }
            return objHospitalDetaills;
        }
        public HospitalDetaills FetchHospitalDetaillsByID(string ClaimNo)
        {
            HospitalDetaills objHospitalDetaills = new HospitalDetaills();
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).FirstOrDefault();
            if (Hospital != null)
            {
                objHospitalDetaills = _Map.Map<HospitalDetaills>(Hospital);
            }
            return objHospitalDetaills;
        }
        public Tuple<bool, string> SaveDiagnosisDetails(DiagnosisDetails objDiagnosisDetails)
        {
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == objDiagnosisDetails.ClaimNo).Include(x => x.TblDiagnosis).FirstOrDefault();
            if (Hospital != null)
            {
                if (Hospital.TblDiagnosis.FirstOrDefault() != null)
                {
                    var Existingdetails = Hospital.TblDiagnosis.Where(x => x.Isvalid == true).FirstOrDefault();
                    if (Existingdetails != null)
                    {
                        Existingdetails.Isvalid = false;
                    }
                }

                TblDiagnosis objTblDiagnosis = _Map.Map<TblDiagnosis>(objDiagnosisDetails);
                if (objDiagnosisDetails.lstDoctorDetails != null && objDiagnosisDetails.lstDoctorDetails.Count() > 0)
                {
                    foreach (var item in objDiagnosisDetails.lstDoctorDetails)
                    {
                        TblDoctorDetails objTblDoctorDetails = _Map.Map<TblDoctorDetails>(item);
                        objTblDoctorDetails.Diagnosis = objTblDiagnosis;
                        _db.TblDoctorDetails.Add(objTblDoctorDetails);
                    }
                }
                #region ICD,PCS,ICD
                if (objDiagnosisDetails.lstCPT != null && objDiagnosisDetails.lstCPT.Count() > 0)
                {
                    foreach (var item in objDiagnosisDetails.lstCPT)
                    {
                        TblCpt objTblCpt = new TblCpt();
                        objTblCpt.Cpt = item.CPTID;
                        objTblCpt.Value = item.Value;
                        objTblCpt.Diagnosis = objTblDiagnosis;
                        _db.TblCpt.Add(objTblCpt);
                    }
                }
                if (objDiagnosisDetails.lstICD != null && objDiagnosisDetails.lstICD.Count() > 0)
                {
                    foreach (var item in objDiagnosisDetails.lstICD)
                    {
                        TblIcd objTblIcd = new TblIcd();
                        objTblIcd.Icd = item.ICDID;
                        objTblIcd.Value = item.Value;
                        objTblIcd.Diagnosis = objTblDiagnosis;
                        _db.TblIcd.Add(objTblIcd);
                    }
                }
                if (objDiagnosisDetails.lstPCS != null && objDiagnosisDetails.lstPCS.Count() > 0)
                {
                    foreach (var item in objDiagnosisDetails.lstPCS)
                    {
                        TblPcs objTblCpt = new TblPcs();
                        objTblCpt.Pcs = item.PCSID;
                        objTblCpt.Value = item.Value;
                        objTblCpt.Diagnosis = objTblDiagnosis;
                        _db.TblPcs.Add(objTblCpt);
                    }
                }
                #endregion
                objTblDiagnosis.Isvalid = true;
                objTblDiagnosis.HospitalDetails = Hospital;
                _db.TblDiagnosis.Add(objTblDiagnosis);
                _db.SaveChanges();
                return new Tuple<bool, string>(true, "Success");
            }
            return new Tuple<bool, string>(false, "Failure");

        }
        public DiagnosisDetails FetchDiagnosisDetails(string ClaimNo)
        {
            DiagnosisDetails objDiagnosisDetails = new DiagnosisDetails();
            objDiagnosisDetails.lstCPT = new List<CPTDetails>();
            objDiagnosisDetails.lstDoctorDetails = new List<DoctorDetails>();
            objDiagnosisDetails.lstICD = new List<ICDDetails>();
            objDiagnosisDetails.lstPCS = new List<PCSDetails>();
            var tblHospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).Include("TblDiagnosis.TblDoctorDetails").Include("TblDiagnosis.TblIcd").Include("TblDiagnosis.TblPcs").Include("TblDiagnosis.TblCpt").FirstOrDefault();
            var tblDiagnosis = tblHospital.TblDiagnosis.Where(x => x.Isvalid == true).FirstOrDefault();
            if (tblDiagnosis != null)
            {
                objDiagnosisDetails = _Map.Map<DiagnosisDetails>(tblDiagnosis);
                objDiagnosisDetails.lstCPT = new List<CPTDetails>();
                objDiagnosisDetails.lstDoctorDetails = new List<DoctorDetails>();
                objDiagnosisDetails.lstICD = new List<ICDDetails>();
                objDiagnosisDetails.lstPCS = new List<PCSDetails>();
                objDiagnosisDetails.ClaimNo = ClaimNo;
                if (tblDiagnosis.TblDoctorDetails != null && tblDiagnosis.TblDoctorDetails.Count() > 0)
                {
                    foreach (var item in tblDiagnosis.TblDoctorDetails)
                    {
                        DoctorDetails DoctorDetails = new DoctorDetails();
                        DoctorDetails = _Map.Map<DoctorDetails>(item);
                        objDiagnosisDetails.lstDoctorDetails.Add(DoctorDetails);
                    }
                }
                #region PCS,ICD,CPT
                if (tblDiagnosis.TblCpt != null && tblDiagnosis.TblCpt.Count() > 0)
                {
                    foreach (var item in tblDiagnosis.TblCpt)
                    {
                        CPTDetails objCPTDetails = new CPTDetails();
                        objCPTDetails.CPTID = item.Cpt;
                        objCPTDetails.Value = item.Value;
                        objDiagnosisDetails.lstCPT.Add(objCPTDetails);
                    }
                }
                if (tblDiagnosis.TblIcd != null && tblDiagnosis.TblIcd.Count() > 0)
                {
                    foreach (var item in tblDiagnosis.TblIcd)
                    {
                        ICDDetails objCPTDetails = new ICDDetails();
                        objCPTDetails.ICDID = item.Icd;
                        objCPTDetails.Value = item.Value;
                        objDiagnosisDetails.lstICD.Add(objCPTDetails);
                    }
                }
                if (tblDiagnosis.TblPcs != null && tblDiagnosis.TblPcs.Count() > 0)
                {
                    foreach (var item in tblDiagnosis.TblPcs)
                    {
                        PCSDetails objPCSDetails = new PCSDetails();
                        objPCSDetails.PCSID = item.Pcs;
                        objPCSDetails.Value = item.Value;
                        objDiagnosisDetails.lstPCS.Add(objPCSDetails);
                    }
                }
                #endregion
            }
            else
            {
                DoctorDetails DoctorDetails = new DoctorDetails();
                objDiagnosisDetails.lstDoctorDetails.Add(DoctorDetails);
            }
            return objDiagnosisDetails;
        }
        public Tuple<bool, string> SaveDocumentDetails(Documentlist objDocumentlist)
        {
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == objDocumentlist.ClaimNo).Include(x => x.TblDocuments).FirstOrDefault();
            if (Hospital != null)
            {
                if (Hospital.TblDocuments != null && Hospital.TblDocuments.Count() > 0)
                {
                    var Existingdetails = Hospital.TblDocuments.Where(x => x.IsValid == true).ToList();
                    foreach (var item in Existingdetails)
                    {
                        item.IsValid = false;
                    }
                }
                if (objDocumentlist.lstDocument != null && objDocumentlist.lstDocument.Where(x => x.IsRequiredFile == "true").Count() > 0)
                {
                    foreach (var item in objDocumentlist.lstDocument.Where(x => x.IsRequiredFile == "true"))
                    {
                        foreach (var item1 in item.lstFile)
                        {
                            TblDocuments objTblDocuments = new TblDocuments();
                            objTblDocuments.DocumentMasterId = item.ID;
                            objTblDocuments.Document = item.DocumentName;
                            objTblDocuments.DocumentPath = item1.FilePath;
                            objTblDocuments.Filename = item1.FileName;
                            objTblDocuments.IsValid = true;
                            objTblDocuments.HospitalDetails = Hospital;
                            _db.TblDocuments.Add(objTblDocuments);
                        }

                    }
                    _db.SaveChanges();
                }

                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(false, "");
        }
        public Documentlist FetchDocumentDetails(string ClaimNo)
        {
            Documentlist objDocumentlist = new Documentlist();
            objDocumentlist.ClaimNo = ClaimNo;
            objDocumentlist.lstDocument = new List<Document>();
            var Tblmstdocuments = _db.Tblmstdocuments.ToList();
            if (Tblmstdocuments != null)
            {
                foreach (var item in Tblmstdocuments)
                {
                    Document obj = new Document();
                    obj.ID = item.Id;
                    obj.DocumentName = item.DocumentName;
                    obj.IsRequiredFile = "false";
                    obj.lstFile = new List<FileList>();
                    objDocumentlist.lstDocument.Add(obj);
                }

            }
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).Include(x => x.TblDocuments).FirstOrDefault();
            if (Hospital != null && Hospital.TblDocuments != null && Hospital.TblDocuments.Where(x => x.IsValid == true).Count() > 0)
            {
                foreach (var item in Hospital.TblDocuments.Where(x => x.IsValid == true))
                {
                    var details = objDocumentlist.lstDocument.Where(x => x.ID == item.DocumentMasterId).FirstOrDefault();
                    if (details != null)
                    {
                        details.IsRequiredFile = "true";
                        FileList objfile = new FileList();
                        objfile.FileName = item.Filename;
                        objfile.FilePath = item.DocumentPath;
                        details.lstFile.Add(objfile);
                    }
                }
            }


            return objDocumentlist;
        }
        public Tuple<bool, string> SaveBillingDetails(BillingDetails objBillingDetails, string ClaimNo, string ClaimStatus)
        {
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == objBillingDetails.ClaimNo).Include(x => x.TblClaimStatus).FirstOrDefault();
            if (Hospital != null)
            {
                TblBilling objTblBilling = _Map.Map<TblBilling>(objBillingDetails);
                objTblBilling.HospitalDetails = Hospital;
                Hospital.TblClaimStatus.FirstOrDefault().ClaimNo = ClaimNo;
                Hospital.ClaimNo = ClaimNo;
                Hospital.RequestAmount = objBillingDetails.TotalCharges;
                Hospital.TblClaimStatus.FirstOrDefault().Status = ClaimStatus;
                TblmstClaimstatus tblmstClaimstatus = GetStatusMapping(ClaimStatus);
                if (tblmstClaimstatus != null)
                {
                    Hospital.TblClaimStatus.FirstOrDefault().DashBoardId = Convert.ToInt32(tblmstClaimstatus.DashboardId);
                    Hospital.TblClaimStatus.FirstOrDefault().StatusId = Convert.ToInt32(tblmstClaimstatus.StatusId);
                }
                _db.TblBilling.Add(objTblBilling);
                InsertClaimAuditTrail(Hospital.TblClaimStatus.FirstOrDefault(), _db);
                _db.SaveChanges();
                return new Tuple<bool, string>(true, ClaimNo);
            }
            else
            {
                return new Tuple<bool, string>(false, "Details Not Available in Provider portal DB.");
            }



        }

        public QueryRequest FetchExistingClaims(string ClaimNo, string Type, string DashBoard)
        {
            QueryRequest objQueryRequest = new QueryRequest();
            objQueryRequest.lstDocList = new List<Document>();
            var details = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).Include(x => x.TblClaimStatus).FirstOrDefault();
            if (details != null)
            {
                objQueryRequest.Claimrefno = ClaimNo;
                objQueryRequest.ClaimStatus = details.TblClaimStatus.FirstOrDefault().Status;
                objQueryRequest.Patinetname = details.PatientName;
                objQueryRequest.DateofAdmission = details.Doa;
            }
            if (Type == "Dischange-Final-Bill")
            {
                objQueryRequest.Query = "Hi Hello Bye";
                var Tblmstdocuments = _db.Tblmstdocuments.Where(x => x.Isdoc == 1).ToList();
                if (Tblmstdocuments != null)
                {
                    foreach (var item in Tblmstdocuments)
                    {
                        Document obj = new Document();
                        obj.ID = item.Id;
                        obj.DocumentName = item.DocumentName;
                        obj.IsRequiredFile = "true";
                        obj.lstFile = new List<FileList>();
                        objQueryRequest.lstDocList.Add(obj);
                    }

                }

            }
            else if (Type == "RaiseSettelment")
            {
                var Tblmstdocuments = _db.Tblmstdocuments.ToList();
                if (Tblmstdocuments != null)
                {
                    foreach (var item in Tblmstdocuments)
                    {
                        Document obj = new Document();
                        obj.ID = item.Id;
                        obj.DocumentName = item.DocumentName;
                        obj.IsRequiredFile = "false";
                        obj.lstFile = new List<FileList>();
                        objQueryRequest.lstDocList.Add(obj);
                    }

                }
            }
            else
            {
                Document objdoc = new Document();
                objdoc.DocumentName = "Others";
                objdoc.ID = 11;
                objdoc.IsRequiredFile = "true";
                objdoc.lstFile = new List<FileList>();
                objQueryRequest.lstDocList.Add(objdoc);
            }
            if(Type== "Query")
            {
                var query = _db.TblHospitalQuery.Where(x => x.HospitalDetailsId == details.HospitalDetailsId).OrderByDescending(x => x.QueryId).FirstOrDefault();
                if(query!=null)
                {
                    objQueryRequest.Query = query.Query;
                }
            }
            objQueryRequest.Type = Type;
            return objQueryRequest;
        }
        public bool UpdateClaimStatusOnline(string Claimno, string Status, QueryRequest objQueryRequest)
        {
            var Claimdetails = _db.TblClaimStatus.Where(x => x.ClaimNo == Claimno).FirstOrDefault();
            if (Claimdetails != null)
            {
                TblClaimServiceResponce objService = new TblClaimServiceResponce();
                objService.OldStatus = Claimdetails.Status;
                objService.Status = Status;
                objService.Type = objQueryRequest.Type;
                objService.Remarks = objQueryRequest.Remarks;
                objService.Amount =Convert.ToDecimal(objQueryRequest.EnAmount);
                objService.ClaimNo = objService.ClaimNo;
                objService.Createddate = DateTime.Now;
                objService.HospitalDetails = Claimdetails.HospitalDetails;
                Claimdetails.Status = Status;
                Claimdetails.Updateddate = DateTime.Now;
                TblmstClaimstatus tblmstClaimstatus = GetStatusMapping(Status);
                if (tblmstClaimstatus != null)
                {
                    Claimdetails.DashBoardId = Convert.ToInt32(tblmstClaimstatus.DashboardId);
                    Claimdetails.StatusId = Convert.ToInt32(tblmstClaimstatus.StatusId);
                }
                _db.TblClaimServiceResponce.Add(objService);
                InsertClaimAuditTrail(Claimdetails, _db);
                _db.SaveChanges();
                return true;
            }
            return false;
        }

        public BillingDetails FetchBillingDetails(string ClaimNo)
        {
            BillingDetails objbilling = new BillingDetails();
            var Hospital = _db.TblHospitalDetails.Where(x => x.ClaimNo == ClaimNo).FirstOrDefault();
            if (Hospital != null)
            {
                objbilling.ClaimNo = ClaimNo;
            }
            return objbilling;
        }
        internal Tuple<bool, DOCUMENT[]> MapUploadedDoc(long? HospitalID)
        {

            var HospitalDoc = _db.TblDocuments.Where(x => x.HospitalDetailsId == HospitalID).ToList();
            if (HospitalDoc != null && HospitalDoc.Count() > 0)
            {
                DOCUMENT[] objlist = new DOCUMENT[HospitalDoc.Count()];
                int count = 0;
                string RepoPath = _Configuration.GetSection("AppSettings:FilePathRepositary").Value;
                foreach (var item in HospitalDoc)
                {
                    objlist[count] = new DOCUMENT();
                    RepoPath = RepoPath + item.DocumentPath;
                    var mybytearray = System.IO.File.ReadAllBytes(RepoPath);
                    objlist[count].DOCUMENTCONTENT = Convert.ToBase64String(mybytearray);
                    objlist[count].DOCUMENTNAME = item.DocumentMasterId.ToString();
                    objlist[count].FILENAME = item.Filename;
                    RepoPath = _Configuration.GetSection("AppSettings:FilePathRepositary").Value;
                    count++;
                }
                return new Tuple<bool, DOCUMENT[]>(true, objlist);
            }
            return new Tuple<bool, DOCUMENT[]>(false, null);
        }
        public IEnumerable<VmUspPaymentSearchpaidDownload> PaidPaymentSearch(PaymentSearch objPaymentSearch)
        {
            IEnumerable<VmUspPaymentSearchpaidDownload> lstPaymentSearch = Enumerable.Empty<VmUspPaymentSearchpaidDownload>();
            var PaymentSearch = _db.VmUspPaymentSearchpaidDownload.FromSqlRaw("dbo.USP_PaymentSearchpaidDownload @PaymentStatus = {0} ,@DOAFrom={1},@DOATo={2},@ProviderID={3}",
               objPaymentSearch.Type, objPaymentSearch.DOAFrom, objPaymentSearch.DOATo, objPaymentSearch.ProviderID).ToListAsync().Result.ToList();
            if (PaymentSearch != null)
            {
                lstPaymentSearch = (from item in PaymentSearch
                                    select new VmUspPaymentSearchpaidDownload
                                    {
                                        Age = item.Age,
                                        AilmentCode = item.AilmentCode,
                                        AilmentInfo = item.AilmentInfo,
                                        ClaimantName = item.ClaimantName,
                                        ClaimNo = item.ClaimNo,
                                        ClaimType = item.ClaimType,
                                        Doa = item.Doa,
                                        Dod = item.Dod,
                                        EmployeeCode = item.EmployeeCode,
                                        EmployeeName = item.EmployeeName,
                                        HospitalId = item.HospitalId,
                                        MemberId = item.MemberId,
                                        PaidDate = item.PaidDate,
                                        PolicyEndDate = item.PolicyEndDate,
                                        PolicyHolderName = item.PolicyHolderName,
                                        PolicyNumber = item.PolicyNumber,
                                        PolicyStartDate = item.PolicyStartDate,
                                        ProviderName = item.ProviderName,
                                        ReceivedDate = item.ReceivedDate,
                                        RelationShip = item.RelationShip,
                                        SettledAmount = item.SettledAmount,
                                        SettledDate = item.SettledDate,
                                        SlNo = item.SlNo,
                                        TotalRequestedAmount = item.TotalRequestedAmount,
                                        Utrnumber = item.Utrnumber,
                                    }).ToList();
            }
            return lstPaymentSearch;
        }
        public IEnumerable<VmUspPaymentSearchPendingDownload> PendingPaymentSearch(PaymentSearch objPaymentSearch)
        {
            IEnumerable<VmUspPaymentSearchPendingDownload> lstPaymentSearch = Enumerable.Empty<VmUspPaymentSearchPendingDownload>();
            var PaymentSearch = _db.VmUspPaymentSearchPendingDownload.FromSqlRaw("dbo.USP_PaymentSearchPendingDownload @PaymentStatus = {0} ,@DOAFrom={1},@DOATo={2},@ProviderID={3}",
               objPaymentSearch.Type, objPaymentSearch.DOAFrom, objPaymentSearch.DOATo, objPaymentSearch.ProviderID).ToListAsync().Result.ToList();
            if (PaymentSearch != null)
            {
                lstPaymentSearch = (from item in PaymentSearch
                                    select new VmUspPaymentSearchPendingDownload
                                    {

                                        ClaimantName = item.ClaimantName,
                                        ClaimNo = item.ClaimNo,
                                        ClaimType = item.ClaimType,
                                        Doa = item.Doa,
                                        Dod = item.Dod,
                                        MemberId = item.MemberId,
                                        PolicyEndDate = item.PolicyEndDate,
                                        PolicyHolderName = item.PolicyHolderName,
                                        PolicyNumber = item.PolicyNumber,
                                        PolicyStartDate = item.PolicyStartDate,
                                        ProviderName = item.ProviderName,
                                        SlNo = item.SlNo,
                                        ClaimedAmount = item.ClaimedAmount,
                                        ClaimReceiptDate = item.ClaimReceiptDate,
                                        EmployeeId = item.EmployeeId,
                                        Status = item.Status

                                    }).ToList();
            }
            return lstPaymentSearch;
        }
        public IEnumerable<VmUspPaymentSearchReconciliationDownload> ReconcilationPaymentSearch(PaymentSearch objPaymentSearch)
        {
            IEnumerable<VmUspPaymentSearchReconciliationDownload> lstPaymentSearch = Enumerable.Empty<VmUspPaymentSearchReconciliationDownload>();
            var PaymentSearch = _db.VmUspPaymentSearchReconciliationDownload.FromSqlRaw("dbo.USP_PaymentSearchReconciliationDownload @PaymentStatus = {0} ,@DOAFrom={1},@DOATo={2},@ProviderID={3}",
               objPaymentSearch.Type, objPaymentSearch.DOAFrom, objPaymentSearch.DOATo, objPaymentSearch.ProviderID).ToListAsync().Result.ToList();
            if (PaymentSearch != null)
            {
                lstPaymentSearch = (from item in PaymentSearch
                                    select new VmUspPaymentSearchReconciliationDownload
                                    {
                                        Age = item.Age,
                                        AilmentCode = item.AilmentCode,
                                        AilmentInfo = item.AilmentInfo,
                                        ClaimNo = item.ClaimNo,
                                        ClaimType = item.ClaimType,
                                        Doa = item.Doa,
                                        Dod = item.Dod,
                                        EmployeeCode = item.EmployeeCode,
                                        EmployeeName = item.EmployeeName,
                                        MemberId = item.MemberId,
                                        PolicyEndDate = item.PolicyEndDate,
                                        PolicyHolderName = item.PolicyHolderName,
                                        PolicyNumber = item.PolicyNumber,
                                        PolicyStartDate = item.PolicyStartDate,
                                        ProviderName = item.ProviderName,
                                        ReceivedDate = item.ReceivedDate,
                                        RelationShip = item.RelationShip,
                                        SlNo = item.SlNo,
                                        TotalRequestedAmount = item.TotalRequestedAmount,
                                        Status = item.Status,
                                        ApprovedAmount = item.ApprovedAmount,
                                        PatientName = item.PatientName
                                    }).ToList();
            }
            return lstPaymentSearch;
        }
        public string GetNolCode(string productcode)
        {
            string result = string.Empty;
            var details = _db.Tblmstotcproducts.Where(x => x.ProductCode == productcode && x.Type == "NOL").FirstOrDefault();
            if (details != null)
                result = details.Value;
            else
                result = "9999";
            return result;
        }
        public bool ValidateOCTProduct(string productcode)
        {
            bool result = false;
            var details = _db.Tblmstotcproducts.Where(x => x.ProductCode == productcode && x.Type == "OTC").FirstOrDefault();
            if (details != null)
                result = true;
            else
                result = false;
            return result;
        }
    }
}


