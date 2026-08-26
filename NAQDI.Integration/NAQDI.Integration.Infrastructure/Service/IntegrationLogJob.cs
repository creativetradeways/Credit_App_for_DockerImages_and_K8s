using CREDIT.Integration.Core.Entities.Logging;
using Microsoft.Extensions.Hosting;
using Nest;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LogBase = CREDIT.Integration.Core.Entities.Logging.Log;

namespace CREDIT.Integration.Infrastructure.Service
{
    public class IntegrationLogJob : IIntegrationLogJob
    {
        private readonly InMemoryMessageQueue _queue;
        private readonly IElasticClient _client;

        public IntegrationLogJob(InMemoryMessageQueue queue, IElasticClient client)
        {
            _queue = queue;
            _client = client;
        }
        public async Task ExecuteAsync()
        {
            List<LogBase> logs = new();

            while (_queue.Reader.TryRead(out LogBase log))
            {
                logs.Add(log);
                Serilog.Log.Information("IntegrationLogJob: {@Log}", log);
                // By Mahmoud

                //if (logs.Count > 500)//batch size = 500
                //    break;
            }

            try
            {
                var bulkAllObservable = await _client.BulkAsync(b => b
                .IndexMany(logs, (descriptor, log) => descriptor
                .Index(GetIndexName(log))
                ));
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("elasticsearch logging error: {@Log}", ex.ToString());

            }
            //For clearing Memory now we are clearing the logs even if there is an error to avoid infinite loop
            finally
            {
                logs.Clear();
            }
        }

        private string GetIndexName(LogBase log)
        {
            return log switch
            {
                YakeenIntegration => "yakeen-integration",
                DakhleeIntegration => "dakhlee-integration",
                ElmIntegration => "elm-integration",
                SimahIntegration => "simah-integration",
                MobileVerificationIntegration => "mobile-verification-integration",
                SMSIntegeration => "sms-integeration",
                NafathIntegration => "nafath-integration",
                BlackListIntegration => "blacklist-integration",
                HyperPayIntegration => "hyperpay-integration",
                RiyadBankIntegration => "riyadbank-integration",
                LeanIntegration => "lean-integration",
                _ => throw new NotSupportedException($"Log type {log.GetType().Name} is not supported.")
            };
        }

        //async Task LogEvent(LogBase log, CancellationToken stoppingToken)
        //{
        //    if (log is YakeenIntegration)
        //    {
        //        Serilog.Log.Information("YakeenIntegration Log: {@Log}", log);
        //        //await _unitOfWork.YakeenIntegration.AddAsync(notification.Log as YakeenIntegration, cancellationToken);

        //        var response = await _client.Index<LogBase>(log, idx => idx.Index("yakeen-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));
        //    }
        //    else if (logog is DakhleeIntegration)
        //    {
        //        //await _unitOfWork.DakhleeIntegration.AddAsync(log as DakhleeIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("dakhlee-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));
        //    }
        //    else if (log is ElmIntegration)
        //    {
        //        //await _unitOfWork.ElmIntegration.AddAsync(log as ElmIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("elm-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));
        //    }
        //    else if (log is SimahIntegration)
        //    {
        //        //await _unitOfWork.SimahIntegration.AddAsync(log as SimahIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("simah-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));

        //    }
        //    else if (log is MobileVerificationIntegration)
        //    {
        //        //await _unitOfWork.MobileVerificationIntegration.AddAsync(log as MobileVerificationIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("mobile-verification-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));

        //    }
        //    else if (log is SMSIntegeration)
        //    {
        //        //await _unitOfWork.SMSIntegration.AddAsync(log as SMSIntegeration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("sms-integeration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));
        //    }
        //    else if (log is NafathIntegration)
        //    {
        //        //await _unitOfWork.NafathIntegration.AddAsync(log as NafathIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("nafath-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));

        //    }
        //    else if (log is BlackListIntegration)
        //    {
        //        //await _unitOfWork.BlackListIntegration.AddAsync(log as BlackListIntegration, cancellationToken);

        //        var response = await _client.IndexAsync<LogBase>(log, idx => idx.Index("blacklist-integration"), cancellationToken);
        //        if (!response.IsValid)
        //            throw new Exception(GetElasticError(response));
        //    }

        //    //await _unitOfWork.CompleteAsync(cancellationToken);
        //}

        //private static string GetElasticError(IndexResponse response)
        //{
        //    return $"Failed to index: {response.DebugInformation} {response.OriginalException}";
        //}

    }
}
