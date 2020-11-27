
using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using CholaMS.CrossCuttings.AuditEntity;

namespace CholaMS.CrossCuttings.LogService
{
    public class LoggerManager : ILoggerManager
    {        
        public readonly AuditTrailContext _dbAuditTrail;
        public LoggerManager(AuditTrailContext Context)
        {
           _dbAuditTrail = Context;
        }

        public LoggerManager()
        {
        }

        public string LogError(Exception exception,string ControllerName, string Action, string UserName)
        {
            string errorCode = GenerateErrorCode("Error", ControllerName, Action);            
          
                TbllogException objTbllogException = new TbllogException();
                objTbllogException.Action = Action;
                objTbllogException.Controller = ControllerName;
                objTbllogException.Createddate = DateTime.Now;
                objTbllogException.ErrorCode = errorCode;
                objTbllogException.Exception = exception.InnerException == null ? Convert.ToString(exception.Message) : Convert.ToString(exception.InnerException); 
                _dbAuditTrail.Add(objTbllogException);
                _dbAuditTrail.SaveChanges();           
            return errorCode;
        }
        public string GenerateErrorCode(string Type,string controller,string action)
        {
            
            
            var details = _dbAuditTrail.VwUspGetNextQuoteNumber.FromSqlRaw("dbo.usp_GetNextQuoteNumber @Numberingtype = {0}", Type).ToListAsync().Result.FirstOrDefault();
            return controller.Substring(0, 2).ToUpper() + action.Substring(0, 2).ToUpper() +
                DateTime.Now.Day.ToString().PadLeft(2, '0') +
                DateTime.Now.Month.ToString().PadLeft(2, '0') +
                DateTime.Now.Year.ToString().Substring(2, 2) +           
                Convert.ToString(details.Nextnumber).PadLeft(6, '0'); 

        }

        public void CreateLog(string transactionId, string serviceName, string xml, string user, string input)
        {
            TblServiceLogs serviceLog = new TblServiceLogs();
            serviceLog.ServiceName = serviceName;
            serviceLog.TransactionId = transactionId;
            serviceLog.LogXml = xml;
            serviceLog.CreatedBy = user;
            serviceLog.InputOutput = input;
            serviceLog.CreatedDate = DateTime.Now;
            _dbAuditTrail.TblServiceLogs.Add(serviceLog);
            _dbAuditTrail.SaveChanges();
        }
    }
}
