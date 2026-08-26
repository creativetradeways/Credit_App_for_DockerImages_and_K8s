using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using Microsoft.EntityFrameworkCore;


namespace CREDIT.Integration.Infrastructure.Data.Extensions
{
    public static class SeedData
    {
        public static void AddSeedData(this ModelBuilder builder)
        {

            builder.Entity<CompanyBeneficiary>().HasData(
          new CompanyBeneficiary {Id=1, Address1 = "P.O. Box 50001, Riyadh", Address2 = "KSA", BeneficiaryName = "SNB", IBAN = "SA6110000019500000476106", SWIFTCODE = "NCBKSAJE", AccountNo = "19500000476106" });
            builder.Entity<HyperPayAmount>().HasData(
          new HyperPayAmount { Id=1,Amount=15,ProductTypeId=1 });
            builder.Entity<HyperPayAmount>().HasData(
          new HyperPayAmount { Id=2,Amount=15,ProductTypeId=2 });
            builder.Entity<HyperPayAmount>().HasData(
          new HyperPayAmount { Id=3,Amount=15,ProductTypeId=3 });
            builder.Entity<HyperPayAmount>().HasData(
          new HyperPayAmount { Id=4,Amount=15,ProductTypeId=4 });
          
          }
    }
}
