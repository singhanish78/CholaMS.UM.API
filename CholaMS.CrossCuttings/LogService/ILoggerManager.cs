
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.CrossCuttings.LogService
{
    public interface ILoggerManager
    {          
        string LogError(Exception exception,string ControllerName,string Action,string UserName);
        void CreateLog(string transactionId, string serviceName, string xml, string user, string input);
    }
}
