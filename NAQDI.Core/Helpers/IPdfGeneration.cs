using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Helpers
{
    public interface IPdfGeneration
    {
        byte[] GenerateFileFromPolicyData(object data, string ReportType, CancellationToken token, out string ex);
        byte[] GenerateInvoiceFileFromPolicyData(object invoiceData, CancellationToken token, out string ex);
    }
}
