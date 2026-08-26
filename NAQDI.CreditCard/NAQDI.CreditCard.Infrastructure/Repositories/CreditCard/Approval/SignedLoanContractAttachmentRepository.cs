using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class SignedLoanContractAttachmentRepository : Repository<SignedLoanContractAttachment>, ISignedLoanContractAttachmentRepository
    {
        private readonly DbSet<SignedLoanContractAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SignedLoanContractAttachmentRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SignedLoanContractAttachment>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }
}
