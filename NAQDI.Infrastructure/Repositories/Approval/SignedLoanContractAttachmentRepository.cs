using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class SignedLoanContractAttachmentRepository : Repository<SignedLoanContractAttachment>, ISignedLoanContractAttachmentRepository
    {
        private readonly DbSet<SignedLoanContractAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SignedLoanContractAttachmentRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SignedLoanContractAttachment>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }
}
