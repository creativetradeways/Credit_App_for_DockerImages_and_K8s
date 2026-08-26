using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Channels;
using System.Threading.Tasks;
using LogBase = CREDIT.Integration.Core.Entities.Logging.Log;

namespace CREDIT.Integration.Infrastructure.Service 
{ 
    public class InMemoryMessageQueue
    {
        private readonly Channel<LogBase> _channel = Channel.CreateUnbounded<LogBase>();

        public ChannelWriter<LogBase> Writer => _channel.Writer; 
        public ChannelReader<LogBase> Reader => _channel.Reader;  
    }  
}  
