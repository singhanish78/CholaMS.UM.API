using AutoMapper;
using CholaMS.Models.DashBoard;
using CholaMS.Repositary.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using CholaMS.Models.HospitalDetails;

namespace CholaMS.Repositary
{
    public class MOMRepositary :IMOMRepositary
    {
        private CholaProviderPortalContext _db;
        private IMapper _Map;
        public MOMRepositary(CholaProviderPortalContext db, IMapper Map)
        {
            _db = db;
            _Map = Map;
        }
        public async Task<IEnumerable<MasterListItem>> GetRoomCategory()
        {
            return await (from obj in _db.TblmstRoomType
                          select new MasterListItem
                          {
                              ID = obj.RoomTypeId,
                              Name = obj.RoomType
                          }).ToListAsync();

        }
        public async Task<IEnumerable<MasterListItem>> GetPed(string ped)
        {
            //return await (from obj in _db.TblmstPed
            //              select new MasterListItem
            //              {
            //                  ID = obj.Pedid,
            //                  Name = obj.Ped
            //              }).ToListAsync();
            return (from obj in _db.TblmstPed
                    where obj.Ped.Contains(ped)
                    select new MasterListItem
                    {
                        ID = obj.Pedid,
                        Name = obj.Ped,
                    }).Take(10).DistinctByObject(e => new { e.ID, e.Name }).ToList();

        }
        public async Task<IEnumerable<MasterListItem>> GetDiagnosis(string diagnosis)
        {
            //return await (from obj in _db.TblmstDiagnosis
            //              select new MasterListItem
            //              {
            //                  ID = obj.DiagnosisId,
            //                  Name = obj.Diagnosis
            //              }).ToListAsync();
            return (from obj in _db.TblmstDiagnosis
                    where obj.Diagnosis.Contains(diagnosis)
                    select new MasterListItem
                    {
                        ID = obj.DiagnosisId,
                        Name = obj.Diagnosis,
                        Value= obj.IsEtiology
                    }).Take(10).DistinctByObject(e => new { e.ID, e.Name }).ToList();

        }
        public async Task<IEnumerable<MasterListItem>> GetTreatmentType()
        {
            return await (from obj in _db.TblmstTreatmentType
                          select new MasterListItem
                          {
                              ID = obj.TreatmentTypeId,
                              Name = obj.TreatmentType
                          }).ToListAsync();

        }
        public async Task<IEnumerable<ICDDetails>> GetIcd(string icd)
        {
            //return await (from obj in _db.TblmstIcd
            //              select new MasterListItem
            //              {
            //                  ID = obj.Icdid,
            //                  Name = obj.Icd10Code
            //              }).ToListAsync();
            return (from obj in _db.TblmstIcd
                    where obj.WhoFullDesc.Contains(icd)
                    select new ICDDetails
                    {
                        ICDID = obj.Icd10Code.ToString(),
                        Value = obj.WhoFullDesc
                    }).Take(10).DistinctByObject(e => new { e.ICDID, e.Value }).ToList();

        }
        public async Task<IEnumerable<CPTDetails>> GetCpt(string cpt)
        {
            //return await (from obj in _db.TblmstCpt
            //              select new MasterListItem
            //              {
            //                  ID = obj.Cptid,
            //                  Name = obj.CptCode
            //              }).ToListAsync();
            return (from obj in _db.TblmstCpt
                    where obj.CptDescription.Contains(cpt)
                    select new CPTDetails
                    {
                        CPTID = obj.CptCode.ToString(),
                        Value = obj.CptDescription
                    }).Take(10).DistinctByObject(e => new { e.CPTID, e.Value }).ToList();

        }
        public async Task<IEnumerable<PCSDetails>> GetPcs(string pcs)
        {
            //return await (from obj in _db.TblmstPcs
            //              select new MasterListItem
            //              {
            //                  ID = obj.Pcsid,
            //                  Name = obj.PcsCode
            //              }).ToListAsync();
            return (from obj in _db.TblmstPcs
                    where obj.PcsDescription.Contains(pcs)
                    select new PCSDetails
                    {
                        PCSID = obj.PcsCode.ToString(),
                        Value = obj.PcsDescription
                    }).Take(10).DistinctByObject(e => new { e.PCSID, e.Value }).ToList();

        }
        public async Task<IEnumerable<MasterListItem>> GetQualification()
        {
            return await (from obj in _db.TblmstDoctorQualification
                          select new MasterListItem
                          {
                              ID = obj.Dqid,
                              Name = obj.Qualification
                          }).ToListAsync();

        }
        public async Task<IEnumerable<MasterListItem>> GetStateRegistrationCouncil()
        {
            return await (from obj in _db.TblmstStateRegCouncil
                          select new MasterListItem
                          {
                              ID = obj.Srcid,
                              Name = obj.StateName
                          }).ToListAsync();

        }
        public async Task<IEnumerable<MasterListItem>> GetDocumentList()
        {
            return await (from obj in _db.Tblmstdocuments
                          where obj.Isactive == true
                          select new MasterListItem
                          {
                              ID = obj.Id,
                              Name = obj.DocumentName
                          }).ToListAsync();

        }

        public async Task<IEnumerable<MasterListItem>> GetClaimSubStages(string DashBoard, string ClaimStatus)
        {
            return await(from obj in _db.TblmstScreenValidator
                         where obj.DashBoard==DashBoard && obj.Stage== ClaimStatus &&  obj.Isactive == true
                         select new MasterListItem
                         {
                             ID = obj.Id,
                             Name = obj.Items,
                             Value= obj.Path
                         }).ToListAsync();
        }
    }
}
