using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Lookups;

namespace NAQDI.PropertyLoan.Infrastructure.Data.Extensions
{
    public static class SeedData
    {
        public static void AddSeedData(this ModelBuilder builder)
        {
            builder.Entity<Gender>().HasData(new Gender { Id = 1,Code = "M", NameEn = "Male", NameAr = "ذكر", IsActive = true });
            builder.Entity<Gender>().HasData(new Gender { Id = 2,Code = "F", NameEn = "Female", NameAr = "انثى", IsActive = true });

            builder.Entity<ClientIdType>().HasData(new ClientIdType {Id=1, Code = 1, NameEn = "Citizen", NameAr = "مواطن", IsActive = true });
            builder.Entity<ClientIdType>().HasData(new ClientIdType {Id=2, Code = 2, NameEn = "Resident", NameAr = "مقيم", IsActive = true });
            builder.Entity<ClientIdType>().HasData(new ClientIdType {Id=3, Code = 3, NameEn = "Company", NameAr = "شركة", IsActive = true });

            builder.Entity<ProductType>().HasData(new ProductType { Id = 1, Code = 1, NameEn = "Personal Loans", NameAr = "القروض الشخصية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 2, Code = 2, NameEn = "Property Loans", NameAr = "القروض السكنية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 3, Code = 3, NameEn = "Car Loans", NameAr = "قروض السيارات", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 4, Code = 4, NameEn = "Credit Cards", NameAr = "البطاقة الائتمانية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 5, Code = 5, NameEn = "Point Of Sales", NameAr = "نقاط بيع", IsActive = true });


            builder.Entity<JobSector>().HasData(new JobSector { Id = 1, Code = 1, NameEn = "Goverment", NameAr = "حكومى", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 2, Code = 2, NameEn = "Private", NameAr = "خاص", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 3, Code = 3, NameEn = "Military", NameAr = "عسكرى", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 4, Code = 4, NameEn = "Retired", NameAr = "متقاعد", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 5, Code = 5, NameEn = "Officer", NameAr = "ضابط", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 6, Code = 6, NameEn = "Banker", NameAr = "موظف بنك", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 7, Code = 7, NameEn = "Corporation", NameAr = "مؤسسة", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 8, Code = 8, NameEn = "Student", NameAr = "طالب", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 9, Code = 9, NameEn = "Other", NameAr = "أخرى", IsActive = true });


            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 1, Code = 1, NameEn = "Purchase of ready housing unit", NameAr = "شراء وحدة سكنية جاهزة", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 2, Code = 2, NameEn = "Purchasing an unfinished housing unit", NameAr = "شراء وحدة سكنية غير مكتملة", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 3, Code = 3, NameEn = "Self-construction", NameAr = "البناء الذاتي", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 4, Code = 4, NameEn = "Land purchase", NameAr = "شراء أرض", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 5, Code = 5, NameEn = "Mortgage", NameAr = "الرهن العقاري", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 6, Code = 6, NameEn = "Real-Estate development fund", NameAr = "صندوق التنمية العقاري", IsActive = true });


            builder.Entity<LoanType>().HasData(new LoanType {Id=1, Code = 1, NameEn = "Tawarruq", NameAr = "تورق", IsActive = true });
            builder.Entity<LoanType>().HasData(new LoanType { Id=2,Code = 2, NameEn = "Murabaha", NameAr = "مرابحة", IsActive = true });


            builder.Entity<DwellingType>().HasData(new DwellingType {Id=1, Code= 1, NameEn = "owned", NameAr = "ملك", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType {Id=2, Code= 2, NameEn = "rent", NameAr = "ايجار", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType {Id=3, Code= 3, NameEn = "With others", NameAr = "مع اخرين", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType {Id=4, Code = 4, NameEn = "Housing from the employer", NameAr = "سكن من جهة العمل", IsActive = true });


            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat {Code = 1, Id = 1, NameEn = "Statement of account for last 6 months", NameAr = "كشف حساب لاخر 6 شهور", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat {Code = 2, Id = 2, NameEn = "Salary introduction letter", NameAr = "خطاب تعريف راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat {Code = 3, Id = 3, NameEn = "Salary transfer letter", NameAr = "خطاب تحويل راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 5, Id = 4, NameEn = "Other", NameAr = "اخرى", IsActive = true });

            builder.Entity<Education>().HasData(new Education { Id = 1, Code = 1,NameEn = "None", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 2, Code = 2,NameEn = "Primary", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 3, Code = 3,NameEn = "Secondary", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 4, Code = 4,NameEn = "Academic", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 5, Code = 5, NameEn = "High Education", NameAr = "لا يوجد", IsActive = true });


            builder.Entity<Nationality>().HasData(new Nationality {Id = 1, Code = 101, NameEn = "ARAB EMIRATES", NameAr = "الامارات العربية", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality {Id = 2, Code = 102, NameEn = "JORDAN", NameAr = "الاردن", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality { Id = 3, Code = 103, NameEn = "Bahrain", NameAr = "البحرين", IsActive = true });

            builder.Entity<City>().HasData(new City { Id=1,Code = 1, ArabicRegion = "منطقة الرياض", EnglishRegion = "RIYADH REGION", NameEn = "RIYADH", NameAr = "الرياض ", IsActive = true });
            builder.Entity<City>().HasData(new City {Id=2, Code = 2, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION ", NameEn = "JEDDAH", NameAr = "جدة", IsActive = true });
            builder.Entity<City>().HasData(new City {Id=3,  Code = 3, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION", NameEn = "MAKKAH", NameAr = "مكه", IsActive = true });


            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 1, Code = 1,NameEn = "Single Male", NameAr = "اعزب ", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 2, Code = 2,NameEn = "Married Male ", NameAr = "متزوج", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 3, Code = 3,NameEn = "Single Female", NameAr = " غير متزوجة", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 4, Code = 4,NameEn = "Married Female", NameAr = "متزوجة ", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 5, Code = 5,NameEn = "Divorced Female", NameAr = "مطلقة", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 6, Code = 6,NameEn = "Widowed Female", NameAr = "ارمله", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 7, Code = 7, NameEn = "Other", NameAr = "اخرى", IsActive = true });

            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 1, Code = 1, NameEn = "Apartment", NameAr = "شقة", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 2, Code = 2, NameEn = "Building", NameAr = "عمارة", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 3, Code = 3, NameEn = "Duplex", NameAr = "دوبلكس", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 4, Code = 4, NameEn = "Land", NameAr = "أرض", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 5, Code = 5, NameEn = "Villa", NameAr = "فيلا", IsActive = true });

            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 1, Code = 1, NameEn = "1 to 10", NameAr = "من 1 الى 10", IsActive = true });
            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 2, Code = 2, NameEn = "11 to 20", NameAr = "من 11 الى 20", IsActive = true });
            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 3, Code = 3, NameEn = "20 and above", NameAr = "أكثر من 20", IsActive = true });

        }
    }
}
