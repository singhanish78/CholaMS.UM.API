using AutoMapper;
using CholaMS.Models.HospitalDetails;
using CholaMS.Repositary.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Repositary.AutoMapper
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<TblBilling, BillingDetails>();
            CreateMap<BillingDetails, TblBilling>();
            CreateMap<TblDiagnosis, DiagnosisDetails>();
            CreateMap<DiagnosisDetails, TblDiagnosis>();
            CreateMap<TblDoctorDetails, DoctorDetails>();
            CreateMap<DoctorDetails, TblDoctorDetails>();
            CreateMap<TblHospitalDetails, HospitalDetaills>();
            CreateMap<HospitalDetaills, TblHospitalDetails>();
            CreateMap<TblHospitalDetails, HospitalDetaills>();
            CreateMap<HospitalDetaills, TblHospitalDetails>();
            CreateMap<TblHospitalPaymentDetails, PaidDetails>();
            CreateMap<PaidDetails, TblHospitalPaymentDetails>();

        }
    }
}
