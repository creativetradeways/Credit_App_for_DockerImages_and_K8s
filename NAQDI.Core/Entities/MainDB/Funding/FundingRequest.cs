using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Property;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Funding
{
    [Table(nameof(FundingRequest), Schema = "Fnd")]
    public class FundingRequest : FullAuditEntity
    {

        public void SetPropertyData(int ProductTypeId, long InquiryId, long? AqarDetailId, string CreateUser, string CreateUserName, bool IsInititalRequest)
        {
            this.ProductTypeId = ProductTypeId;
            this.InquiryId = InquiryId;
            this.AqarDetailId = AqarDetailId;
            this.CreateUser = CreateUser;
            this.CreateUserName = CreateUserName;
            this.IsInititalRequest = IsInititalRequest;

            this.CreateDate = DateTime.Now;
        }

        public void SetPersonalLoanData(int ProductTypeId, long InquiryId, string CreateUser, string CreateUserName, bool IsInititalRequest)
        {
            this.ProductTypeId = ProductTypeId;
            this.InquiryId = InquiryId;            
            this.CreateUser = CreateUser;
            this.CreateUserName = CreateUserName;
            this.IsInititalRequest = IsInititalRequest;

            this.CreateDate = DateTime.Now;
        }

        public void SetCreditCardData(int ProductTypeId, long InquiryId, string CreateUser, string CreateUserName, bool IsInititalRequest)
        {
            this.ProductTypeId = ProductTypeId;
            this.InquiryId = InquiryId;
            this.CreateUser = CreateUser;
            this.CreateUserName = CreateUserName;
            this.IsInititalRequest = IsInititalRequest;

            this.CreateDate = DateTime.Now;
        }

        public void SetVehicleData(int ProductTypeId, long InquiryId, long? SelectedVehicleId, string CreateUser, string CreateUserName, bool IsInititalRequest)
        {
            this.ProductTypeId = ProductTypeId;
            this.InquiryId = InquiryId;
            this.SelectedVehicleId = SelectedVehicleId;
            this.CreateUser = CreateUser;
            this.CreateUserName = CreateUserName;
            this.IsInititalRequest = IsInititalRequest;

            this.CreateDate = DateTime.Now;
        }

        [StringLength(15)]
        public string ExternalId { set; get; } //from inquiry

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryId { private set; get; }

        [StringLength(10)]
        public string ClientId { set; get; }
        public InquiryRequest Inquiry { set; get; }
        public ICollection<FundingResponse> Responses { set; get; }
        public bool IsInititalRequest { get; set; }

        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { private set; get; }
        public ProductType ProductType { set; get; }
        //public ICollection<FundingRequestAttachment> AttachmentToUploadByClient { set; get; }

        #region Vcl
        public long? SelectedVehicleId { get; set; }
        #endregion

        #region Prp
        [ForeignKey(nameof(InquiryRequest))]
        public long? AqarDetailId { set; get; }
        public AqarDetail AqarDetail { set; get; }
        public long SimahClientId { get; set; }
        public long DakhleeId { get; set; }
        #endregion
    }
}
