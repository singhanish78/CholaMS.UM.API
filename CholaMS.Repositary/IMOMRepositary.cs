using CholaMS.Models.DashBoard;
using CholaMS.Models.HospitalDetails;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CholaMS.Repositary
{
    public interface IMOMRepositary
    {
        Task<IEnumerable<MasterListItem>> GetRoomCategory();
        Task<IEnumerable<MasterListItem>> GetPed(string ped);
        Task<IEnumerable<MasterListItem>> GetDiagnosis(string diagnosis);
        Task<IEnumerable<MasterListItem>> GetTreatmentType();
        Task<IEnumerable<ICDDetails>> GetIcd(string icd);
        Task<IEnumerable<CPTDetails>> GetCpt(string cpt);
        Task<IEnumerable<PCSDetails>> GetPcs(string pcs);
        Task<IEnumerable<MasterListItem>> GetQualification();
        Task<IEnumerable<MasterListItem>> GetStateRegistrationCouncil();
        Task<IEnumerable<MasterListItem>> GetDocumentList();
        Task<IEnumerable<MasterListItem>> GetClaimSubStages(string DashBoard, string ClaimStatus);

    }
}
