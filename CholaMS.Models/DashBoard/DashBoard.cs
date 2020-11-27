using CholaMS.Models.HospitalDetails;
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Models.DashBoard
{
    public class DashBoard
    {
        List<DashBoardCount> lstDashBoardCount { get; set; }
        List<MemberDetails> lstMemberDetails { get; set; }
    }
    public class MemberDetails
    {
        public long? HospitalID { get; set; }
        public string MemberID { get; set; }
        public string ClaimNo { get; set; }
        public string PatientName { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public DateTime? DischangeDate { get; set; }
        public string ClaimStatus { get; set; }
        public bool islink { get; set; }
    }
    public class DashBoardCount
    {
        public int? DashBoardID { get; set; }
        public string DashBoardName { get; set; }
        public int? Count { get; set; }
        public string ImgPath { get; set; }
    }
    public class IntimatePreAuth
    {
        public string ClientType { get; set; }
        public string PolicyNo { get; set; }
        public string CretiticateNumber { get; set; }
        public string MemberID { get; set; }
        public string EmployeeID { get; set; }        
    }
    public class ClaimSearch
    {
        public string ProviderID { get; set; }
        public string ClaimNo { get; set; }
        public string UHID { get; set; }
        public string PolicyNo { get; set; }
        public string PatientName { get; set; }
        public string IPDNumber { get; set; }
        public DateTime? DOAFrom { get; set; }
        public DateTime? DOATo { get; set; }
        public DateTime? DODFrom { get; set; }
        public DateTime? DODTo { get; set; }
    }
    public class PaymentSearch
    {
       public string ProviderID { get; set; }
        public string Type { get; set; }
        public DateTime DOAFrom { get; set; }
        public DateTime DOATo { get; set; }
    }
        public class MasterListItem
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

    }
    public class IntimatePreAuthList
    {
        public bool Issucess { get; set; }
        public string Errormessage { get; set; }
        public List<IntimatePreAuthResponce> lstIntimatePreAuthResponce { get; set; }
    }
    public class IntimatePreAuthResponce
    {     
        public string MemberID { get; set; }
        public string MemberName { get; set; }
        public string CretiticateNumber { get; set; }
        public string Employeeid { get; set; }
        public string PolicyNo { get; set; }
        public string Relationship { get; set; }
        public DateTime? DateOFAdmission { get; set; }
    } 
    public class ClaimSearchResponce
    {
        public string MemberID { get; set; }
        public string Claimno { get; set; }
        public string Claimstatus { get; set; }
        public string PatientName { get; set; }        
        public DateTime? DOA { get; set; }
        public DateTime? DOD { get; set; }
    }
    public class PaymentSearchResponce
    {
        public string Claimtype { get; set; }
        public string Claimno { get; set; }
        public string Claimstatus { get; set; }
        public string PatientName { get; set; }
        public DateTime? Psd { get; set; }        
    }
    public class MemberSearchResponce
    {
        public bool Issucess { get; set; }
        public string Errormessage { get; set; }
        public HospitalDetaills hospitalDetaills { get; set; }
    }
    public static class DistinctByClass
    {
        public static IEnumerable<TSource> DistinctByObject<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }
    }
}
