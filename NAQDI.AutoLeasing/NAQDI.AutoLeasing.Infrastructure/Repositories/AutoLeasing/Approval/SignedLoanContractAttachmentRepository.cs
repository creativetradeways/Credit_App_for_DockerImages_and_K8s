using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class SignedLoanContractAttachmentRepository : Repository<SignedLoanContractAttachment>, ISignedLoanContractAttachmentRepository
    {
        private readonly DbSet<SignedLoanContractAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SignedLoanContractAttachmentRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SignedLoanContractAttachment>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }
}
