using CholaMS.Models.DashBoard;
using CholaMS.Models.HospitalDetails;
using CholaMS.Repositary;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CholaMS.Business
{
    public class MOMBusiness : IMOMBusiness
    {
        private IMOMRepositary _IMOMRepositary;
        public MOMBusiness(IMOMRepositary IMOMRepositary)
        {
            _IMOMRepositary = IMOMRepositary;
        }
        public async Task<IEnumerable<MasterListItem>> GetRoomCategory()
        {
            return await _IMOMRepositary.GetRoomCategory();
        }
        public async Task<IEnumerable<MasterListItem>> GetPed(string ped)
        {
            return await _IMOMRepositary.GetPed(ped);
        }
        public async Task<IEnumerable<MasterListItem>> GetDiagnosis(string diagnosis)
        {
            return await _IMOMRepositary.GetDiagnosis(diagnosis);
        }
        public async Task<IEnumerable<MasterListItem>> GetTreatmentType()
        {
            return await _IMOMRepositary.GetTreatmentType();
        }
        public async Task<IEnumerable<ICDDetails>> GetIcd(string icd)
        {
            return await _IMOMRepositary.GetIcd(icd);
        }
        public async Task<IEnumerable<CPTDetails>> GetCpt(string cpt)
        {
            return await _IMOMRepositary.GetCpt(cpt);
        }
        public async Task<IEnumerable<PCSDetails>> GetPcs(string pcs)
        {
            return await _IMOMRepositary.GetPcs(pcs);
        }
        public async Task<IEnumerable<MasterListItem>> GetQualification()
        {
            return await _IMOMRepositary.GetQualification();
        }
        public async Task<IEnumerable<MasterListItem>> GetStateRegistrationCouncil()
        {
            return await _IMOMRepositary.GetStateRegistrationCouncil();
        }

        public async Task<IEnumerable<MasterListItem>> GetDocumentList()
        {
            return await _IMOMRepositary.GetDocumentList();
        }

        public async Task<IEnumerable<MasterListItem>> GetClaimSubStages(string DashBoard, string ClaimStatus)
        {
            return await _IMOMRepositary.GetClaimSubStages(DashBoard, ClaimStatus);
        }
    }
}
