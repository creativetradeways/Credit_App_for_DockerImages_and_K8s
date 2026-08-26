using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;
using Serilog;
using System;

namespace CREDIT.PropertyLoan.API.Middlewares
{
    public class HangFireLogFailureAttribute : JobFilterAttribute, IApplyStateFilter
    {
        
        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            var failedState = context.NewState as FailedState;
            if (failedState != null)
            {
                Log.Error(
                    String.Format("Hangfire Background job #{0} was failed with an exception.", context.BackgroundJob),
                    failedState.Exception);
            }
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
        }
    }
}
