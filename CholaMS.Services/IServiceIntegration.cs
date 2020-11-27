using System;
using System.Collections.Generic;
using System.Text;
using static CholaMS.Services.Models.CordysModels;

namespace CholaMS.Services
{
    public interface IServiceIntegration
    {
        public CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope InitiateHCClaimService(InitiateHCClaimData data, string Providerid);
        public CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope HCIntegrationForQCR(HCIntegrationForQCRData data, string Providerid);
        public cholams.models.serviceapi.HCEnhancementRequest.Envelope HCEnhancementRequest(HCEnhancementRequestData data, string Providerid);
        public CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope HCDocumentDownload(HCDocumentDownloadData data, string Providerid);
        public CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope HCDischargeRequest(HCDischargeRequestData data, string Providerid);
        public CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope HCLetterGenerateandDownlaod(HCLetterGenerateandDownlaodData Data, string Providerid);
        public CholaMS.Services.Models.GetHCMemberDetails.Envelope GetHCMemberDetails(GetHCMemberDetailsData data, string Providerid);
        public CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope GetHCMemberDetailsBasedonId(GetHCMemberDetailsBasedonIdData data, string Providerid);
    }
}
