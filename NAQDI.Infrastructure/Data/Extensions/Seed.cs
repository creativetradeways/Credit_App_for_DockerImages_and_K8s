using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Entities.IBANClarification;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Entities.Property;
using CREDIT.Core.Entities.Providers;
using System;
using static System.Net.WebRequestMethods;


namespace CREDIT.Infrastructure.Data.Extensions
{
    public static class SeedData
    {
        public static void AddSeedData(this ModelBuilder builder)
        {
            builder.Entity<AqarProvider>().HasData(new AqarProvider
            {
                Id = 1,
                NameEn = "Sakani",
                NameAr = "سكني",
                IsActive = true,
                Key = "1",
                Token = "1",
                ServiceUrl = "1",
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            });

            SeedProviders(builder);

            SeedCountries(builder);

            builder.Entity<ProviderType>().HasData(new ProviderType { Id = 1, Code = 1, NameEn = "Integration", NameAr = "Integration", IsActive = true });
            builder.Entity<ProviderType>().HasData(new ProviderType { Id = 2, Code = 2, NameEn = "Dashboard", NameAr = "Dashboard", IsActive = true });


            builder.Entity<CommissionType>().HasData(new CommissionType { Id = 1, Code = 1, NameEn = "Fixed Amount", NameAr = "المبلغ المحدد", IsActive = true });
            builder.Entity<CommissionType>().HasData(new CommissionType { Id = 2, Code = 2, NameEn = "Percentage", NameAr = "قيمة النسبة المئوية", IsActive = true });


            builder.Entity<Gender>().HasData(new Gender { Id = 1, Code = "M", NameEn = "Male", NameAr = "ذكر", IsActive = true });
            builder.Entity<Gender>().HasData(new Gender { Id = 2, Code = "F", NameEn = "Female", NameAr = "انثى", IsActive = true });

            builder.Entity<ClientIdType>().HasData(new ClientIdType { Id = 1, Code = 1, NameEn = "Citizen", NameAr = "مواطن", IsActive = true });
            builder.Entity<ClientIdType>().HasData(new ClientIdType { Id = 2, Code = 2, NameEn = "Resident", NameAr = "مقيم", IsActive = true });
            //builder.Entity<ClientIdType>().HasData(new ClientIdType {Id=3, Code = 3, NameEn = "Company", NameAr = "شركة", IsActive = true });

            builder.Entity<ProductType>().HasData(new ProductType { Id = 1, Code = 1, NameEn = "Personal Loans", NameAr = "القروض الشخصية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 2, Code = 2, NameEn = "Property Loans", NameAr = "القروض السكنية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 3, Code = 3, NameEn = "Auto Leasing Loans", NameAr = "قروض التمويل التأجيري", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 4, Code = 4, NameEn = "Credit Cards", NameAr = "البطاقة الائتمانية", IsActive = true });
            //builder.Entity<ProductType>().HasData(new ProductType { Id = 5, Code = 5, NameEn = "Point Of Sales", NameAr = "نقاط بيع", IsActive = true });


            builder.Entity<JobSector>().HasData(new JobSector { Id = 1, Code = 1, NameEn = "Government", NameAr = "حكومي", IsActive = true, IsGovernment = true, IsSaudi = true, IsMuqeem = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 2, Code = 2, NameEn = "Quasi-governmental", NameAr = "شبه حكومي", IsActive = true, IsGovernment = false, IsSaudi = true, IsMuqeem = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 3, Code = 3, NameEn = "Private", NameAr = "خاص", IsActive = true, IsGovernment = false, IsSaudi = true, IsMuqeem = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 4, Code = 4, NameEn = "Military", NameAr = "عسكري", IsActive = true, IsGovernment = true, IsSaudi = true, IsMuqeem = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 5, Code = 5, NameEn = "Retired", NameAr = "متقاعد", IsActive = true, IsGovernment = false, IsSaudi = true, IsMuqeem = false });
            //builder.Entity<JobSector>().HasData(new JobSector { Id =6,  Code = 6, NameEn = "Officer", NameAr = "ضابط", IsActive = true });
            //builder.Entity<JobSector>().HasData(new JobSector { Id =7,  Code = 7, NameEn = "Banker", NameAr = "موظف بنك", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id =6,  Code = 6, NameEn = "Self-employed Own Business", NameAr = "صاحب عمل خاص", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id =7,  Code = 7, NameEn = "Self-employed Professional", NameAr = "مهني مستقل", IsActive = true });
            //builder.Entity<JobSector>().HasData(new JobSector { Id =8,  Code = 8, NameEn = "Corporation", NameAr = "مؤسسة", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 9, Code = 9, NameEn = "Student", NameAr = "طالب", IsActive = false, IsGovernment = true, IsSaudi = true, IsMuqeem = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 10, Code = 10, NameEn = "Other", NameAr = "أخرى", IsActive = true, IsGovernment = false, IsSaudi = true, IsMuqeem = true });

            builder.Entity<LoanType>().HasData(new LoanType { Id = 1, Code = 1, NameEn = "Tawarruq", NameAr = "تورق", IsActive = true });
            builder.Entity<LoanType>().HasData(new LoanType { Id = 2, Code = 2, NameEn = "Murabaha", NameAr = "مرابحة", IsActive = true });


            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 1, Code = 1, NameEn = "Owned", NameAr = "مالك", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 2, Code = 2, NameEn = "Rented", NameAr = "مستأجر", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 3, Code = 3, NameEn = "Company Provided", NameAr = "مزود من الشركة", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 4, Code = 4, NameEn = "Living with Parents", NameAr = "مع الاهل", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 5, Code = 5, NameEn = "Other", NameAr = "أخرى", IsActive = true });


            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 1, Id = 1, NameEn = "Statement of account for last 6 months", NameAr = "كشف حساب لاخر 6 شهور", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 2, Id = 2, NameEn = "Salary introduction letter", NameAr = "خطاب تعريف راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 3, Id = 3, NameEn = "Salary transfer letter", NameAr = "خطاب تحويل راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 5, Id = 4, NameEn = "Other", NameAr = "اخرى", IsActive = true });

            builder.Entity<Education>().HasData(new Education { Id = 1, Code = 10, NameEn = "Not a high school graduate", NameAr = "اقل من الثانوية", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 2, Code = 12, NameEn = "High School", NameAr = "خريج مدرسة ثانوية", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 3, Code = 14, NameEn = "Diploma", NameAr = "دبلوم", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 4, Code = 18, NameEn = "Masters Degree", NameAr = "درجة الماجيستير", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 5, Code = 20, NameEn = "Doctorate", NameAr = "درجة الدكتوراه", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 6, Code = 16, NameEn = "Bachelor’s Degree", NameAr = "درجة البكالوريوس", IsActive = true });

            builder.Entity<ResidentialType>().HasData(new ResidentialType { Id = 1, Code = 1, NameEn = "Apartment", NameAr = "شقة", IsActive = true });
            builder.Entity<ResidentialType>().HasData(new ResidentialType { Id = 2, Code = 2, NameEn = "Duplex", NameAr = "دوبلكس", IsActive = true });
            builder.Entity<ResidentialType>().HasData(new ResidentialType { Id = 3, Code = 3, NameEn = "Villa", NameAr = "فيلا", IsActive = true });
            builder.Entity<ResidentialType>().HasData(new ResidentialType { Id = 5, Code = 5, NameEn = "Floor", NameAr = "دور", IsActive = true });

            builder.Entity<SecondaryIncomeType>().HasData(new SecondaryIncomeType { Id = 1, Code = 1, NameEn = "Investments", NameAr = "إيرادات استثمارية", IsActive = true });
            builder.Entity<SecondaryIncomeType>().HasData(new SecondaryIncomeType { Id = 2, Code = 2, NameEn = "Pension", NameAr = "حصيلة ميراث", IsActive = true });
            builder.Entity<SecondaryIncomeType>().HasData(new SecondaryIncomeType { Id = 3, Code = 3, NameEn = "Rental income", NameAr = "ايرادات الايجار", IsActive = true });

            builder.Entity<Nationality>().HasData(new Nationality { Id = 1, Code = 101, NameEn = "ARAB EMIRATES", NameAr = "الامارات العربية", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality { Id = 2, Code = 102, NameEn = "JORDAN", NameAr = "الاردن", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality { Id = 3, Code = 103, NameEn = "Bahrain", NameAr = "البحرين", IsActive = true });

            builder.Entity<City>().HasData(new City { Id = 1, Code = 1, ArabicRegion = "منطقة الرياض", EnglishRegion = "RIYADH REGION", NameEn = "RIYADH", NameAr = "الرياض ", IsActive = true });
            builder.Entity<City>().HasData(new City { Id = 2, Code = 2, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION ", NameEn = "JEDDAH", NameAr = "جدة", IsActive = true });
            builder.Entity<City>().HasData(new City { Id = 3, Code = 3, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION", NameEn = "MAKKAH", NameAr = "مكه", IsActive = true });


            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 1, Code = 1, NameEn = "Single", NameAr = "اعزب", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 2, Code = 2, NameEn = "Married", NameAr = "متزوج", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 3, Code = 3, NameEn = "Divorced", NameAr = "مطلق", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 4, Code = 4, NameEn = "Widowed", NameAr = "ارمل ", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 5, Code = 5, NameEn = "Separated", NameAr = "منفصل", IsActive = true });


            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 1, BankCode = "1000", BankNameEn = "Saudi National Bank", BankNameAr = "بنك الأهلي" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 2, BankCode = "8000", BankNameEn = "Al-Rajhi Bank", BankNameAr = "بنك الراجحي" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 3, BankCode = "2000", BankNameEn = "Riyadh Bank", BankNameAr = "بنك الرياض" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 4, BankCode = "0500", BankNameEn = "Alinma Bank", BankNameAr = "بنك الأنماء" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 5, BankCode = "6000", BankNameEn = "Aljazira Bank", BankNameAr = "بنك الجزيره" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 6, BankCode = "6500", BankNameEn = "Saudi Investment Bank", BankNameAr = "بنك السعودي للأستثمار" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 7, BankCode = "1500", BankNameEn = "Albilad Bank", BankNameAr = "بنك البلاد" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 8, BankCode = "9500", BankNameEn = "Emirates NBD ", BankNameAr = "بنك الإمارات دبي الوطني" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 9, BankCode = "4500", BankNameEn = "SABB", BankNameAr = "بنك الأول" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 10, BankCode = "1000", BankNameEn = "ANB", BankNameAr = "بنك العربي" });
            builder.Entity<IBANClarification>().HasData(new IBANClarification { Id = 11, BankCode = "1000", BankNameEn = "Banque Saudi Fransi", BankNameAr = "البنك السعودي الفرنسي" });

            SeedMilitaryJobTitles(builder);
            SeedMilitaryJobTitlesRiyadhBank(builder);

            SeedPersonalLoansProduct(builder);

            #region Prp
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 1, Code = 1, NameEn = "Purchase of ready housing unit", NameAr = "شراء وحدة سكنية جاهزة", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 2, Code = 2, NameEn = "Purchasing an unfinished housing unit", NameAr = "شراء وحدة سكنية غير مكتملة", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 3, Code = 3, NameEn = "Self-construction", NameAr = "البناء الذاتي", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 4, Code = 4, NameEn = "Land purchase", NameAr = "شراء أرض", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 5, Code = 5, NameEn = "Mortgage", NameAr = "الرهن العقاري", IsActive = true });
            builder.Entity<PropertyLoansProduct>().HasData(new PropertyLoansProduct { Id = 6, Code = 6, NameEn = "Real-Estate development fund", NameAr = "صندوق التنمية العقاري", IsActive = true });

            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 1, Code = 1, NameEn = "Apartment", NameAr = "شقة", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 2, Code = 2, NameEn = "Building", NameAr = "عمارة", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 3, Code = 3, NameEn = "Duplex", NameAr = "دوبلكس", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 4, Code = 4, NameEn = "Land", NameAr = "أرض", IsActive = true });
            builder.Entity<PropertyType>().HasData(new PropertyType { Id = 5, Code = 5, NameEn = "Villa", NameAr = "فيلا", IsActive = true });

            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 1, Code = 1, NameEn = "1 to 10", NameAr = "من 1 الى 10", IsActive = true });
            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 2, Code = 2, NameEn = "11 to 20", NameAr = "من 11 الى 20", IsActive = true });
            builder.Entity<PropertyAge>().HasData(new PropertyAge { Id = 3, Code = 3, NameEn = "20 and above", NameAr = "أكثر من 20", IsActive = true });

            #endregion

            #region Crd
            builder.Entity<FeesType>().HasData(new FeesType { Id = 1, Code = 1, NameEn = "Annual Fees", NameAr = "الرسوم السنوية", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 2, Code = 2, NameEn = "Annual ratio rate", NameAr = "معدل النسبة السنوية", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 3, Code = 3, NameEn = "Annual fees for the extra card", NameAr = "الرسوم السنوية للبطاقة الإضافية", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 4, Code = 4, NameEn = "Replacement card fees", NameAr = "رسوم البطاقة البديلة", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType
            {
                Id = 5,
                Code = 5,
                NameEn = "International alternative card issuance fees",
                NameAr = "رسوم إصدار البطاقة الدولية البديلة",
                IsActive = true
            });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 6, Code = 6, NameEn = "Cash with draw fees", NameAr = "النقد مع رسوم السحب", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 7, Code = 7, NameEn = "Additional alternative account statement", NameAr = "كشف حساب بديل إضافي", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 8, Code = 8, NameEn = "Objection to an operation", NameAr = "الاعتراض على عملية", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 9, Code = 9, NameEn = "Additional fees for transactions other than SAR", NameAr = "رسوم إضافية للمعاملات بخلاف الريال السعودي", IsActive = true });
            builder.Entity<FeesType>().HasData(new FeesType { Id = 10, Code = 10, NameEn = "Admin Fees", NameAr = "الرسوم الإدارية", IsActive = true });

            SeedCreditCardTypes(builder);

            #endregion

            #region Vehicles Data

            builder.Entity<VehicleIdType>().HasData(new VehicleIdType { Id = 1, Code = 1, NameEn = "Sequence Number", NameAr = "الرقم التسلسلى", IsActive = true });
            builder.Entity<VehicleIdType>().HasData(new VehicleIdType { Id = 2, Code = 2, NameEn = "Custom Card", NameAr = "البطاقة الجمركية", IsActive = true });

            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 1, Code = 1, NameEn = "White", NameAr = "أبيض", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 2, Code = 2, NameEn = "Black", NameAr = "أسود", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 3, Code = 3, NameEn = "Blue", NameAr = "أزرق", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 4, Code = 4, NameEn = "Red", NameAr = "أحمر", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 5, Code = 5, NameEn = "Green", NameAr = "أخضر", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 6, Code = 6, NameEn = "Yellow", NameAr = "أصفر", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 7, Code = 7, NameEn = "Gold", NameAr = "ذهبي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 8, Code = 8, NameEn = "Silver", NameAr = "فضي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 9, Code = 9, NameEn = "Orange", NameAr = "برتقالي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 10, Code = 10, NameEn = "Pink", NameAr = "وردي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 11, Code = 11, NameEn = "Brown", NameAr = "بني", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 12, Code = 12, NameEn = "Beige", NameAr = "بيج", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 13, Code = 13, NameEn = "Gray", NameAr = "رمادي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 14, Code = 14, NameEn = "light Blue", NameAr = "سماوي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 15, Code = 15, NameEn = "Dark Green", NameAr = "أخضر غامق", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 16, Code = 16, NameEn = "Pearl", NameAr = "لولي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 17, Code = 17, NameEn = "Purple", NameAr = "بنفسجي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 18, Code = 18, NameEn = "Oliy", NameAr = "زيتي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 19, Code = 19, NameEn = "Burgundy", NameAr = "عنابي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 20, Code = 20, NameEn = "Sandy", NameAr = "رملي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 21, Code = 21, NameEn = "Bronze", NameAr = "برونزي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 22, Code = 22, NameEn = "Dark Blue", NameAr = "كحلي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 23, Code = 23, NameEn = "Pistachio", NameAr = "فستقي", IsActive = true });
            builder.Entity<VehicleColor>().HasData(new VehicleColor { Id = 24, Code = 24, NameEn = "Other", NameAr = "آخر", IsActive = true });


            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 1, Code = 1, NameEn = "VehicleBodyType", NameAr = "دراجة نارية 2 دولاب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 2, Code = 2, NameEn = "Motorcycle 3 Wheels", NameAr = "دراجة نارية 3 دولاب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 3, Code = 3, NameEn = "Motorcycle 4 Wheels", NameAr = "دراجة نارية 4 دولاب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 4, Code = 4, NameEn = "Small Car 2 Doors", NameAr = "سيارة صغيرة 2 با ب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 5, Code = 5, NameEn = "Small Car 4 Doors", NameAr = "سيارة صغيرة 4 با ب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 6, Code = 6, NameEn = "", NameAr = "سيارة صالو ن", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 7, Code = 7, NameEn = "Open-Air Car 2 Doors", NameAr = "سيارة مكشوفة 2 با ب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 8, Code = 8, NameEn = "Open-Air Car 3 Doors", NameAr = "سيارة مكشوفة 4 با ب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 9, Code = 9, NameEn = "Emergency Car", NameAr = "سيارة طوار ى", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 10, Code = 10, NameEn = "Tourism Car", NameAr = "سيارة سياحة", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 11, Code = 11, NameEn = "Sport Car", NameAr = "سيارة رياضية", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 12, Code = 12, NameEn = "Truck Less Than 3500 KG", NameAr = "شاحنة أقل من 3500 ك ج", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 13, Code = 13, NameEn = "Truck", NameAr = "شاحنة", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 14, Code = 14, NameEn = "Tank - White", NameAr = "صهريج (وايت )", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 15, Code = 15, NameEn = "Inverter", NameAr = "قلاب", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 16, Code = 16, NameEn = "Bus Up To 12 Benches", NameAr = "حافلة حتى 21 مقعد", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 17, Code = 17, NameEn = "Bus Above 12 Benches", NameAr = "حافلة فوق 21 مقعد", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 18, Code = 18, NameEn = "Trailer", NameAr = "مقطور ة", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 19, Code = 19, NameEn = "Agricultural Heavy Equipment", NameAr = "معدات ثقيلة زراعية", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 20, Code = 20, NameEn = "Public Works Equipment", NameAr = "معدات للشغال العامة", IsActive = true });
            builder.Entity<VehicleBodyType>().HasData(new VehicleBodyType { Id = 21, Code = 21, NameEn = "Other", NameAr = "غيره", IsActive = true });

            builder.Entity<VehicleEngineSize>().HasData(new VehicleEngineSize { Id = 1, Code = 1, NameEn = "Up To 2,000 CC", NameAr = "حتى 2,000 )سنتمتر مكعب(", IsActive = true });
            builder.Entity<VehicleEngineSize>().HasData(new VehicleEngineSize { Id = 2, Code = 2, NameEn = "2000 CC to 4,000 CC", NameAr = "من 2,000 إلى 4,000 )سنتم رت مكعب (", IsActive = true });
            builder.Entity<VehicleEngineSize>().HasData(new VehicleEngineSize { Id = 3, Code = 3, NameEn = "Above 4,000 CC", NameAr = "فوق 4,000 )سنتم رت مكعب(", IsActive = true });


            builder.Entity<VehicleUse>().HasData(new VehicleUse { Id = 1, Code = 1, NameEn = "Private", NameAr = "شخصي", IsActive = true });
            builder.Entity<VehicleUse>().HasData(new VehicleUse { Id = 2, Code = 2, NameEn = "Commercial", NameAr = "تجاري", IsActive = true });



            builder.Entity<TransmissionType>().HasData(new TransmissionType { Id = 1, Code = 1, NameEn = "Manual", NameAr = "يدوي", IsActive = true });
            builder.Entity<TransmissionType>().HasData(new TransmissionType { Id = 2, Code = 2, NameEn = "Automatic", NameAr = "أوتوماتيك", IsActive = true });

            builder.Entity<Mileage>().HasData(new Mileage { Id = 1, Code = 1, NameEn = "Less than 50,000 KM", NameAr = "أقل من 50000 )كيلومتر (", IsActive = true });
            builder.Entity<Mileage>().HasData(new Mileage { Id = 2, Code = 2, NameEn = "50,000 - 100,000 KM", NameAr = "من 50000 إلى 100000 )كيلومتر (", IsActive = true });
            builder.Entity<Mileage>().HasData(new Mileage { Id = 3, Code = 3, NameEn = "More than 100,000 KM", NameAr = "أكثر من 100000 )كيلومتر (", IsActive = true });


            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 1, Code = 1, NameEn = "Anti-Theft Alarm", NameAr = "جهاز إنذار ضد السرقة", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 2, Code = 2, NameEn = "Fire Extinguisher", NameAr = "طفاية الحريق", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 3, Code = 3, NameEn = "Anti-Lock Brake System", NameAr = "نظام مكابح مانع للإنزلاق", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 4, Code = 4, NameEn = "Auto Braking System", NameAr = "نظام مكابح أتوماتيكي )لمنع من وقوع الاصطدام الوشيك او الحد من آثاره (", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 5, Code = 5, NameEn = "Cruise Control", NameAr = "مثبت السرعة", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 6, Code = 6, NameEn = "Adaptive Cruise Control", NameAr = "مثبت السرعة التكيفي", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 7, Code = 7, NameEn = "Rear Sensors", NameAr = "حساسات خلفية", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 8, Code = 8, NameEn = "Front Sensors", NameAr = "حساسات أمامية", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 9, Code = 9, NameEn = "Rear Camera", NameAr = "كاميرا خلفية", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 10, Code = 10, NameEn = "Front Camera", NameAr = "كاميرا أمامية", IsActive = true });
            builder.Entity<VehicleSpecificationCode>().HasData(new VehicleSpecificationCode { Id = 11, Code = 11, NameEn = "360 Camera", NameAr = "كاميرا ذات 360 درجة", IsActive = true });

            builder.Entity<VehicleMarketPlace>().HasData(new VehicleMarketPlace { Id = 1, Code = 1, NameEn = "Motory", NameAr = "موتري", IsActive = true });
            builder.Entity<VehicleMarketPlace>().HasData(new VehicleMarketPlace { Id = 2, Code = 2, NameEn = "Syarati", NameAr = "سيارتي", IsActive = true });
            builder.Entity<VehicleMarketPlace>().HasData(new VehicleMarketPlace { Id = 3, Code = 3, NameEn = "Other", NameAr = "أخرى", IsActive = true });

            #region VehicleSupplier

            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 1, Code = 1, NameEn = "Abdullah Hashim", NameAr = "عبدالله هاشم", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 2, Code = 2, NameEn = "Abdul Latif Jameel", NameAr = "عبداللطيف جميل", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 3, Code = 3, NameEn = "Alesayi", NameAr = "العيسائي", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 4, Code = 4, NameEn = "Al Ahliya", NameAr = "الأهلية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 5, Code = 5, NameEn = "Al Futtaim", NameAr = "الفطيم", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 6, Code = 6, NameEn = "Al Jazirah Vehicles", NameAr = "توكيلات الجزيرة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 7, Code = 7, NameEn = "Al Jabr", NameAr = "الجبر", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 8, Code = 8, NameEn = "Al Jazeerah", NameAr = "الجزيرة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 9, Code = 9, NameEn = "Aljomaih", NameAr = "الجميح", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 10, Code = 10, NameEn = "Almajdouie", NameAr = "المجدوعي", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 11, Code = 11, NameEn = "Al Shaer", NameAr = "الشاعر", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 12, Code = 12, NameEn = "Al Wallan", NameAr = "الوعلان", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 13, Code = 13, NameEn = "Alissa", NameAr = "العيسى", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 14, Code = 14, NameEn = "Fast Automotive Technology", NameAr = "تقنية السيارات السريعة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 15, Code = 15, NameEn = "Alhaj Hussein Ali Reda", NameAr = "الحاج حسين علي رضا", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 16, Code = 16, NameEn = "Jiad Modern", NameAr = "جياد الحديثة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 17, Code = 17, NameEn = "Juffali", NameAr = "الجفالي", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 18, Code = 18, NameEn = "Lucid KSA", NameAr = "لوسد", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 19, Code = 19, NameEn = "Mohamed Yousuf Naghi", NameAr = "محمد يوسف ناغي", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 20, Code = 20, NameEn = "Najeeb Auto", NameAr = "نجيب أوتو", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 21, Code = 21, NameEn = "Nahw Al Sharq", NameAr = "نحو الشرق", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 22, Code = 22, NameEn = "National Supplies", NameAr = "التوريدات الوطنية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 23, Code = 23, NameEn = "Petromin", NameAr = "بترومين", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 24, Code = 24, NameEn = "Saleh Group", NameAr = "مجموعة صالح للسيارات", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 25, Code = 25, NameEn = "SAMACO", NameAr = "ساماكو", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 26, Code = 26, NameEn = "Sanabel Modern", NameAr = "سنابل الحديثة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 27, Code = 27, NameEn = "Taajeer", NameAr = "تأجير", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 28, Code = 28, NameEn = "Universal Motors Agencies", NameAr = "التوكيلات العالمية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 29, Code = 29, NameEn = "United", NameAr = "المتحدة", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 30, Code = 30, NameEn = "Vehicle Distribution and Marketing", NameAr = "توزيع وتسويق السيارات", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 31, Code = 31, NameEn = "Wallan Trading", NameAr = "الوعلان", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 32, Code = 32, NameEn = "Yemeni", NameAr = "اليمني", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 33, Code = 33, NameEn = "Zahid", NameAr = "الزاهد", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 34, Code = 34, NameEn = "UMA", NameAr = "التوكيلات العالمية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 35, Code = 35, NameEn = "Abdullah Saleh Al-Bazai Automotive", NameAr = "عبدالله صالح البازعي للسيارات", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 36, Code = 36, NameEn = "Car Gateway", NameAr = "بوابة العربات", IsActive = true });
            //builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 37, Code = 37, NameEn = "Manahil International", NameAr = "مناهل العالمية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 38, Code = 38, NameEn = "Electromin", NameAr = "الكترومين", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 39, Code = 39, NameEn = "Al-Layth Al-Lamea", NameAr = "الليث اللامع", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 40, Code = 40, NameEn = "Shadwan International", NameAr = "شدوان الدولية", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 41, Code = 41, NameEn = "Tesla", NameAr = "تسلا", IsActive = true });
            builder.Entity<VehicleSupplier>().HasData(new VehicleSupplier { Id = 42, Code = 42, NameEn = "Serre Al-Sharq", NameAr = "سير الشرق", IsActive = true });

            #endregion

            #region VehicleMaker

            builder.Entity<VehicleMaker>().HasData(

                new VehicleMaker { Id = 1, Code = 1, NameEn = "Toyota", NameAr = "تويوتا", VehicleSupplierId = 2, IsActive = true },
                new VehicleMaker { Id = 2, Code = 2, NameEn = "Lexus", NameAr = "لكزس", VehicleSupplierId = 2, IsActive = true },

                new VehicleMaker { Id = 3, Code = 3, NameEn = "Hyundai", NameAr = "هيونداي", VehicleSupplierId = 12, IsActive = true },
                new VehicleMaker { Id = 4, Code = 4, NameEn = "Geely", NameAr = "جيلي", VehicleSupplierId = 12, IsActive = true },
                new VehicleMaker { Id = 5, Code = 5, NameEn = "Renault", NameAr = "رينو", VehicleSupplierId = 12, IsActive = true },
                new VehicleMaker { Id = 6, Code = 6, NameEn = "Genesis", NameAr = "جينيسيس", VehicleSupplierId = 12, IsActive = true },

                new VehicleMaker { Id = 7, Code = 7, NameEn = "Hyundai", NameAr = "هيونداي", VehicleSupplierId = 10, IsActive = true },
                new VehicleMaker { Id = 8, Code = 8, NameEn = "Genesis", NameAr = "جينيسيس", VehicleSupplierId = 10, IsActive = true },
                new VehicleMaker { Id = 9, Code = 9, NameEn = "Changan", NameAr = "شانجان", VehicleSupplierId = 10, IsActive = true },
                new VehicleMaker { Id = 10, Code = 10, NameEn = "Peugeot", NameAr = "بيجو", VehicleSupplierId = 10, IsActive = true },
                new VehicleMaker { Id = 11, Code = 11, NameEn = "Citroen", NameAr = "سيتروين", VehicleSupplierId = 10, IsActive = true },

                new VehicleMaker { Id = 12, Code = 12, NameEn = "BMW", NameAr = "بي إم دبليو", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 13, Code = 13, NameEn = "MINI", NameAr = "ميني", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 14, Code = 14, NameEn = "Rolls-Royce", NameAr = "رولز رويس", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 15, Code = 15, NameEn = "Ford", NameAr = "فورد", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 16, Code = 16, NameEn = "Lincoln", NameAr = "لينكولن", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 17, Code = 17, NameEn = "Jaguar", NameAr = "جاغوار", VehicleSupplierId = 19, IsActive = true },
                new VehicleMaker { Id = 18, Code = 18, NameEn = "Land Rover", NameAr = "لاند روفر", VehicleSupplierId = 19, IsActive = true },
                //new VehicleMaker { Id = 19, Code = 19, NameEn = "Hyundai", NameAr = "هيونداي", VehicleSupplierId = 19, IsActive = true }, --Need To Remove 19 -191911
                //new VehicleMaker { Id = 20, Code = 20, NameEn = "Genesis", NameAr = "جينيسيس", VehicleSupplierId = 19, IsActive = true }, --Need To Remove 20 -191911

                new VehicleMaker { Id = 21, Code = 21, NameEn = "Kia", NameAr = "كيا", VehicleSupplierId = 7, IsActive = true },
                new VehicleMaker { Id = 22, Code = 22, NameEn = "Lynk & Co", NameAr = "لينك اند كو", VehicleSupplierId = 7, IsActive = true },
                new VehicleMaker { Id = 23, Code = 23, NameEn = "JMC", NameAr = "جيه ام سي", VehicleSupplierId = 7, IsActive = true },

                new VehicleMaker { Id = 24, Code = 24, NameEn = "Nissan", NameAr = "نيسان", VehicleSupplierId = 23, IsActive = true },
                new VehicleMaker { Id = 25, Code = 25, NameEn = "Infiniti", NameAr = "إنفينيتي", VehicleSupplierId = 23, IsActive = true },
                new VehicleMaker { Id = 26, Code = 26, NameEn = "Fiat", NameAr = "فيات", VehicleSupplierId = 23, IsActive = true },
                new VehicleMaker { Id = 27, Code = 27, NameEn = "Alfa Romeo", NameAr = "ألفا روميو", VehicleSupplierId = 23, IsActive = true },
                new VehicleMaker { Id = 28, Code = 28, NameEn = "Abarth", NameAr = "أبارث", VehicleSupplierId = 23, IsActive = true },

                new VehicleMaker { Id = 29, Code = 29, NameEn = "Chevrolet", NameAr = "شفروليه", VehicleSupplierId = 28, IsActive = true },
                //new VehicleMaker { Id = 30, Code = 30, NameEn = "GMC", NameAr = "جي إم سي", VehicleSupplierId = 28, IsActive = true },    --Need Remove VehicleMakerID 30
                //new VehicleMaker { Id = 31, Code = 31, NameEn = "Cadillac", NameAr = "كاديلاك", VehicleSupplierId = 28, IsActive = true }, --Need Remove VehicleMakerID 31
                new VehicleMaker { Id = 32, Code = 32, NameEn = "Hongqi", NameAr = "هونشي", VehicleSupplierId = 28, IsActive = true },
                new VehicleMaker { Id = 33, Code = 33, NameEn = "Dongfeng", NameAr = "دونغ فينغ", VehicleSupplierId = 28, IsActive = true },

                //new VehicleMaker { Id = 34, Code = 34, NameEn = "Chevrolet", NameAr = "شفروليه", VehicleSupplierId = 9, IsActive = true }, --Need Remove VehicleMakerID 34---444
                new VehicleMaker { Id = 35, Code = 35, NameEn = "GMC", NameAr = "جي إم سي", VehicleSupplierId = 9, IsActive = true },
                new VehicleMaker { Id = 36, Code = 36, NameEn = "Cadillac", NameAr = "كاديلاك", VehicleSupplierId = 9, IsActive = true },
                new VehicleMaker { Id = 37, Code = 37, NameEn = "GAC", NameAr = "جي إيه سي", VehicleSupplierId = 9, IsActive = true },

                new VehicleMaker { Id = 38, Code = 38, NameEn = "Audi", NameAr = "أودي", VehicleSupplierId = 25, IsActive = true },
                new VehicleMaker { Id = 39, Code = 39, NameEn = "Volkswagen", NameAr = "فولكس واجن", VehicleSupplierId = 25, IsActive = true },
                new VehicleMaker { Id = 40, Code = 40, NameEn = "Porsche", NameAr = "بورش", VehicleSupplierId = 25, IsActive = true },
                new VehicleMaker { Id = 41, Code = 41, NameEn = "Bentley", NameAr = "بنتلي", VehicleSupplierId = 25, IsActive = true },
                new VehicleMaker { Id = 42, Code = 42, NameEn = "Lamborghini", NameAr = "لامبورغيني", VehicleSupplierId = 25, IsActive = true },
                new VehicleMaker { Id = 43, Code = 43, NameEn = "Skoda", NameAr = "سكودا", VehicleSupplierId = 25, IsActive = true },

                new VehicleMaker { Id = 44, Code = 44, NameEn = "Mercedes-Benz", NameAr = "مرسيدس", VehicleSupplierId = 17, IsActive = true },

                new VehicleMaker { Id = 45, Code = 45, NameEn = "Dodge", NameAr = "دودج", VehicleSupplierId = 29, IsActive = true },
                new VehicleMaker { Id = 46, Code = 46, NameEn = "Jeep", NameAr = "جيب", VehicleSupplierId = 29, IsActive = true },
                new VehicleMaker { Id = 47, Code = 47, NameEn = "Chrysler", NameAr = "كرايسلر", VehicleSupplierId = 29, IsActive = true },
                new VehicleMaker { Id = 48, Code = 48, NameEn = "RAM", NameAr = "رام", VehicleSupplierId = 29, IsActive = true },

                new VehicleMaker { Id = 49, Code = 49, NameEn = "Honda", NameAr = "هوندا", VehicleSupplierId = 1, IsActive = true },
                //new VehicleMaker { Id = 50, Code = 50, NameEn = "Acura", NameAr = "أكورا", VehicleSupplierId = 1, IsActive = true },

                new VehicleMaker { Id = 51, Code = 51, NameEn = "Mitsubishi", NameAr = "ميتسوبيشي", VehicleSupplierId = 3, IsActive = true },

                new VehicleMaker { Id = 52, Code = 52, NameEn = "Chery", NameAr = "شيري", VehicleSupplierId = 26, IsActive = true },
                new VehicleMaker { Id = 53, Code = 53, NameEn = "Exeed", NameAr = "إكسيد", VehicleSupplierId = 26, IsActive = true },
                new VehicleMaker { Id = 54, Code = 54, NameEn = "Omoda", NameAr = "أومودا", VehicleSupplierId = 26, IsActive = true },
                new VehicleMaker { Id = 55, Code = 55, NameEn = "Jaecoo", NameAr = "جايكو", VehicleSupplierId = 26, IsActive = true },

                new VehicleMaker { Id = 56, Code = 56, NameEn = "MG", NameAr = "ام جي", VehicleSupplierId = 16, IsActive = true },

                //new VehicleMaker { Id = 57, Code = 57, NameEn = "MG", NameAr = "ام جي", VehicleSupplierId = 27, IsActive = true }, --Need Remove VehicleMakerID 57
                new VehicleMaker { Id = 58, Code = 58, NameEn = "Bestune", NameAr = "بيستون", VehicleSupplierId = 27, IsActive = true },

                new VehicleMaker { Id = 59, Code = 59, NameEn = "Jetour", NameAr = "جيتور", VehicleSupplierId = 22, IsActive = true },

                new VehicleMaker { Id = 60, Code = 60, NameEn = "Haval", NameAr = "هافال", VehicleSupplierId = 30, IsActive = true },
                new VehicleMaker { Id = 61, Code = 61, NameEn = "Great Wall", NameAr = "جريت وول", VehicleSupplierId = 30, IsActive = true },
                new VehicleMaker { Id = 62, Code = 62, NameEn = "Tank", NameAr = "تانك", VehicleSupplierId = 30, IsActive = true },

                new VehicleMaker { Id = 63, Code = 63, NameEn = "Subaru", NameAr = "سوبارو", VehicleSupplierId = 32, IsActive = true },
                new VehicleMaker { Id = 64, Code = 64, NameEn = "Isuzu", NameAr = "ايسوزو", VehicleSupplierId = 32, IsActive = true },

                new VehicleMaker { Id = 65, Code = 65, NameEn = "Suzuki", NameAr = "سوزوكي", VehicleSupplierId = 20, IsActive = true },

                new VehicleMaker { Id = 66, Code = 66, NameEn = "Mazda", NameAr = "مازدا", VehicleSupplierId = 15, IsActive = true },

                new VehicleMaker { Id = 67, Code = 67, NameEn = "Lucid", NameAr = "لوسد", VehicleSupplierId = 18, IsActive = true },

                new VehicleMaker { Id = 68, Code = 68, NameEn = "McLaren", NameAr = "مكلارين", VehicleSupplierId = 21, IsActive = true },
                //new VehicleMaker { Id = 69, Code = 69, NameEn = "Iveco", NameAr = "إيفيكو", VehicleSupplierId = 21, IsActive = true }, 

                new VehicleMaker { Id = 70, Code = 70, NameEn = "Ferrari", NameAr = "فيراري", VehicleSupplierId = 14, IsActive = true },

                //new VehicleMaker { Id = 71, Code = 71, NameEn = "Scania", NameAr = "سكانيا", VehicleSupplierId = 33, IsActive = true }, 

                new VehicleMaker { Id = 72, Code = 72, NameEn = "BAIC", NameAr = "بايك", VehicleSupplierId = 4, IsActive = true },

                new VehicleMaker { Id = 73, Code = 73, NameEn = "Livan", NameAr = "ليفان", VehicleSupplierId = 11, IsActive = true },

                new VehicleMaker { Id = 74, Code = 74, NameEn = "BYD", NameAr = "بي واي دي", VehicleSupplierId = 5, IsActive = true },

                new VehicleMaker { Id = 75, Code = 75, NameEn = "Ford", NameAr = "فورد", VehicleSupplierId = 6, IsActive = true },
                new VehicleMaker { Id = 76, Code = 76, NameEn = "Lincoln", NameAr = "لينكولن", VehicleSupplierId = 6, IsActive = true },

                new VehicleMaker { Id = 77, Code = 77, NameEn = "Kaiyi", NameAr = "كايي", VehicleSupplierId = 4, IsActive = true }

                );

            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 78, Code = 78, NameEn = "Maserati", NameAr = "مازيراتي", VehicleSupplierId = 28, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 79, Code = 79, NameEn = "KGM", NameAr = "كي جي إم", VehicleSupplierId = 35, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 80, Code = 80, NameEn = "Maxus", NameAr = "ماكسوس", VehicleSupplierId = 36, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 81, Code = 81, NameEn = "iCAUR", NameAr = "آي كاور", VehicleSupplierId = 36, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 82, Code = 82, NameEn = "Foton", NameAr = "فوتون", VehicleSupplierId = 23, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 83, Code = 83, NameEn = "Aston Martin", NameAr = "استون مارتن", VehicleSupplierId = 15, IsActive = true });
            //builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 84, Code = 84, NameEn = "Tata", NameAr = "تاتا", VehicleSupplierId = 37, IsActive = true }); //Not Available
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 85, Code = 85, NameEn = "Volvo", NameAr = "فولفو", VehicleSupplierId = 38, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 86, Code = 86, NameEn = "Lotus", NameAr = "لوتوس", VehicleSupplierId = 12, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 87, Code = 87, NameEn = "Zeekr", NameAr = "زيكر", VehicleSupplierId = 12, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 88, Code = 88, NameEn = "JAC", NameAr = "جاك", VehicleSupplierId = 39, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 89, Code = 89, NameEn = "Rox", NameAr = "روكس", VehicleSupplierId = 39, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 90, Code = 90, NameEn = "Hummer", NameAr = "هامر", VehicleSupplierId = 9, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 91, Code = 91, NameEn = "Zotye", NameAr = "زوتي", VehicleSupplierId = 40, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 92, Code = 92, NameEn = "Soueast", NameAr = "سوإيست", VehicleSupplierId = 42, IsActive = true });
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 93, Code = 93, NameEn = "Tesla", NameAr = "تسلا", VehicleSupplierId = 41, IsActive = true });

            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 94, Code = 94, NameEn = "Jeep", NameAr = "جيب", VehicleSupplierId = 23, IsActive = true }); //46 
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 95, Code = 95, NameEn = "Chrysler", NameAr = "كرايسلر", VehicleSupplierId = 23, IsActive = true }); //47
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 96, Code = 96, NameEn = "RAM", NameAr = "رام", VehicleSupplierId = 23, IsActive = true }); //48
            builder.Entity<VehicleMaker>().HasData(new VehicleMaker { Id = 97, Code = 97, NameEn = "Dodge", NameAr = "دودج", VehicleSupplierId = 23, IsActive = true }); //45

            #endregion

            #region VehicleModel

            builder.Entity<VehicleModel>().HasData(
                    new VehicleModel { Id = 1, Code = 1, NameEn = "Fortuner", NameAr = "فورتشنر", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 2, Code = 2, NameEn = "Hiace", NameAr = "هايس", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 3, Code = 3, NameEn = "Hilux Double Cab", NameAr = "هايلكس غمارتين", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 4, Code = 4, NameEn = "Innova", NameAr = "إنوفا", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 5, Code = 5, NameEn = "Land Cruiser Pickup", NameAr = "لاندكروزر بيك أب", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 6, Code = 6, NameEn = "Land Cruiser 300", NameAr = "ال سي 300", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 7, Code = 7, NameEn = "Prado", NameAr = "برادو", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 8, Code = 8, NameEn = "RAV4", NameAr = "راف فور", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 9, Code = 9, NameEn = "Yaris", NameAr = "يارس", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 10, Code = 10, NameEn = "Rush", NameAr = "راش", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 11, Code = 11, NameEn = "Land Cruiser 70", NameAr = "لاند كروزر 70", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 12, Code = 12, NameEn = "Supra", NameAr = "سوبرا", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 13, Code = 13, NameEn = "Highlander", NameAr = "هايلاندر", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 14, Code = 14, NameEn = "GR86", NameAr = "جي آر 86", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 15, Code = 15, NameEn = "Camry", NameAr = "كامري", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 16, Code = 16, NameEn = "Corolla", NameAr = "كورولا", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 17, Code = 17, NameEn = "Crown", NameAr = "كراون", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 18, Code = 18, NameEn = "Corolla Cross", NameAr = "كورولا كروس", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 19, Code = 19, NameEn = "Raize", NameAr = "رايز", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 20, Code = 20, NameEn = "Hilux Single Cab", NameAr = "هايلكس غمارة واحدة", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 21, Code = 21, NameEn = "Veloz", NameAr = "فيلوز", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 22, Code = 22, NameEn = "Urban Cruiser", NameAr = "أوربان كروزر", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 23, Code = 23, NameEn = "Land Cruiser Hardtop", NameAr = "لاندكروزر هارد توب", VehicleMakerId = 1, IsActive = true },
                    new VehicleModel { Id = 24, Code = 24, NameEn = "Land Cruiser", NameAr = "لاند كروزر", VehicleMakerId = 1, IsActive = true },

                    new VehicleModel { Id = 25, Code = 25, NameEn = "Telluride", NameAr = "تيلورايد", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 26, Code = 26, NameEn = "Pegas", NameAr = "بيجاس", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 27, Code = 27, NameEn = "Seltos", NameAr = "سيلتوس", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 28, Code = 28, NameEn = "K5", NameAr = "كي 5", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 29, Code = 29, NameEn = "Sportage", NameAr = "سبورتاج", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 30, Code = 30, NameEn = "K8 ICE", NameAr = "كي 8 آي سي إي", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 31, Code = 31, NameEn = "Sorento", NameAr = "سورينتو", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 32, Code = 32, NameEn = "Carens", NameAr = "كارينز", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 33, Code = 33, NameEn = "Sonet", NameAr = "سونيت", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 34, Code = 34, NameEn = "K8 HEV", NameAr = "كي 8 إتش إي في", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 35, Code = 35, NameEn = "K3", NameAr = "كي 3", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 36, Code = 36, NameEn = "Sportage L", NameAr = "سبورتاج إل", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 37, Code = 37, NameEn = "K4", NameAr = "كي 4", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 38, Code = 38, NameEn = "EV5", NameAr = "إي في 5", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 39, Code = 39, NameEn = "EV9", NameAr = "إي في 9", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 40, Code = 40, NameEn = "Tasman", NameAr = "تاسمان", VehicleMakerId = 21, IsActive = true },
                    new VehicleModel { Id = 41, Code = 41, NameEn = "Carnival Hybrid", NameAr = "كرنفال هايبرد", VehicleMakerId = 21, IsActive = true },

                    new VehicleModel { Id = 42, Code = 42, NameEn = "Kona", NameAr = "كونا", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 43, Code = 43, NameEn = "Venue", NameAr = "فينيو", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 44, Code = 44, NameEn = "Palisade", NameAr = "باليسايد", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 45, Code = 45, NameEn = "Accent", NameAr = "اكسنت", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 46, Code = 46, NameEn = "Azera", NameAr = "أزيرا", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 47, Code = 47, NameEn = "Elantra", NameAr = "إلنترا", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 48, Code = 48, NameEn = "Santa Fe", NameAr = "سنتافي", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 49, Code = 49, NameEn = "Sonata", NameAr = "سوناتا", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 50, Code = 50, NameEn = "Tucson", NameAr = "توسان", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 51, Code = 51, NameEn = "Veloster", NameAr = "فيلوستر", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 52, Code = 52, NameEn = "Creta", NameAr = "كريتا", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 53, Code = 53, NameEn = "Grand Creta", NameAr = "كريتا جراند", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 54, Code = 54, NameEn = "Grand i10", NameAr = "جراند i10", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 55, Code = 55, NameEn = "Stargazer", NameAr = "ستارجيزر", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 56, Code = 56, NameEn = "Ioniq 5", NameAr = "ايونيك 5", VehicleMakerId = 3, IsActive = true },
                    new VehicleModel { Id = 57, Code = 57, NameEn = "Ioniq 6", NameAr = "ايونيك 6", VehicleMakerId = 3, IsActive = true },

                    new VehicleModel { Id = 58, Code = 58, NameEn = "UX", NameAr = "يو إكس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 59, Code = 59, NameEn = "ES", NameAr = "إي إس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 60, Code = 60, NameEn = "LS", NameAr = "إل إس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 61, Code = 61, NameEn = "LX", NameAr = "إل إكس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 62, Code = 62, NameEn = "NX", NameAr = "إن إكس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 63, Code = 63, NameEn = "RC-F", NameAr = "آر سي إف", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 64, Code = 64, NameEn = "RX", NameAr = "آر إكس", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 65, Code = 65, NameEn = "LC", NameAr = "إل سي", VehicleMakerId = 2, IsActive = true },
                    new VehicleModel { Id = 66, Code = 66, NameEn = "IS", NameAr = "آي إس", VehicleMakerId = 2, IsActive = true },

                     new VehicleModel { Id = 67, Code = 67, NameEn = "Expedition", NameAr = "اكسبيديشن", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 68, Code = 68, NameEn = "Explorer", NameAr = "اكسبلورر", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 69, Code = 69, NameEn = "Mustang", NameAr = "موستانج", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 70, Code = 70, NameEn = "Ranger", NameAr = "رنجر", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 71, Code = 71, NameEn = "Taurus", NameAr = "توروس", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 72, Code = 72, NameEn = "F-150", NameAr = "اف 150", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 73, Code = 73, NameEn = "F-150 Raptor", NameAr = "اف 150 رابتور", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 74, Code = 74, NameEn = "Bronco", NameAr = "برونكو", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 75, Code = 75, NameEn = "Territory", NameAr = "تيريتوري", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 76, Code = 76, NameEn = "Everest", NameAr = "ايفرست", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 77, Code = 77, NameEn = "Bronco Raptor", NameAr = "برونكو رابتر", VehicleMakerId = 15, IsActive = true },
                    new VehicleModel { Id = 78, Code = 78, NameEn = "Ranger Raptor", NameAr = "رنجر رابتر", VehicleMakerId = 15, IsActive = true },

                    new VehicleModel { Id = 79, Code = 79, NameEn = "Corsair", NameAr = "كورسير", VehicleMakerId = 16, IsActive = true },
                    new VehicleModel { Id = 80, Code = 80, NameEn = "Nautilus", NameAr = "نوتيلوس", VehicleMakerId = 16, IsActive = true },
                    new VehicleModel { Id = 81, Code = 81, NameEn = "Aviator", NameAr = "أفياتور", VehicleMakerId = 16, IsActive = true },
                    new VehicleModel { Id = 82, Code = 82, NameEn = "Navigator", NameAr = "نافيجيتور", VehicleMakerId = 16, IsActive = true },

                    new VehicleModel { Id = 83, Code = 83, NameEn = "5008", NameAr = "5008", VehicleMakerId = 10, IsActive = true },
                    new VehicleModel { Id = 84, Code = 84, NameEn = "3008", NameAr = "3008", VehicleMakerId = 10, IsActive = true },
                    new VehicleModel { Id = 85, Code = 85, NameEn = "2008", NameAr = "2008", VehicleMakerId = 10, IsActive = true },
                    new VehicleModel { Id = 86, Code = 86, NameEn = "408", NameAr = "408", VehicleMakerId = 10, IsActive = true },
                    new VehicleModel { Id = 87, Code = 87, NameEn = "Landtrek", NameAr = "لاند تريك", VehicleMakerId = 10, IsActive = true },

                    new VehicleModel { Id = 88, Code = 88, NameEn = "Eclipse Cross", NameAr = "اكليبس كروس", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 89, Code = 89, NameEn = "Montero Sport", NameAr = "مونتيرو سبورت", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 90, Code = 90, NameEn = "ASX", NameAr = "إيه إس إكس", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 91, Code = 91, NameEn = "L200", NameAr = "إل 200", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 92, Code = 92, NameEn = "Outlander", NameAr = "اوتلاندر", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 93, Code = 93, NameEn = "Xpander", NameAr = "إكسباندر", VehicleMakerId = 51, IsActive = true },
                    new VehicleModel { Id = 94, Code = 94, NameEn = "Xpander Cross", NameAr = "إكسباندر كروس", VehicleMakerId = 51, IsActive = true },

                    new VehicleModel { Id = 95, Code = 95, NameEn = "Coolray", NameAr = "كول راي", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 96, Code = 96, NameEn = "Emgrand", NameAr = "إمجراند", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 97, Code = 97, NameEn = "Azkarra", NameAr = "ازكارا", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 98, Code = 98, NameEn = "Tugella", NameAr = "توجيلا", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 99, Code = 99, NameEn = "Okavango", NameAr = "اوكافانجو", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 100, Code = 100, NameEn = "Monjaro", NameAr = "مونجارو", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 101, Code = 101, NameEn = "Geometry C", NameAr = "جيومتري سي", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 102, Code = 102, NameEn = "Starray", NameAr = "ستار راي", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 103, Code = 103, NameEn = "Preface", NameAr = "بريفيس", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 104, Code = 104, NameEn = "GX3 Pro", NameAr = "جي إكس 3 برو", VehicleMakerId = 4, IsActive = true },
                    new VehicleModel { Id = 105, Code = 105, NameEn = "Cityray", NameAr = "سيتي راي", VehicleMakerId = 4, IsActive = true },

                    new VehicleModel { Id = 106, Code = 106, NameEn = "X-Terra", NameAr = "اكستيرا", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 107, Code = 107, NameEn = "Kicks", NameAr = "كيكس", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 108, Code = 108, NameEn = "Altima", NameAr = "التيما", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 109, Code = 109, NameEn = "Maxima", NameAr = "ماكسيما", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 110, Code = 110, NameEn = "Pathfinder", NameAr = "باثفايندر", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 111, Code = 111, NameEn = "Patrol", NameAr = "باترول", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 112, Code = 112, NameEn = "Sunny", NameAr = "صني", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 113, Code = 113, NameEn = "X-Trail", NameAr = "إكس-تريل", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 114, Code = 114, NameEn = "Z", NameAr = "زد", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 115, Code = 115, NameEn = "Magnite", NameAr = "ماجنايت", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 116, Code = 116, NameEn = "Patrol PRO-4X", NameAr = "باترول برو -4 اكس", VehicleMakerId = 24, IsActive = true },
                    new VehicleModel { Id = 117, Code = 117, NameEn = "Patrol Nismo", NameAr = "باترول نيسمو", VehicleMakerId = 24, IsActive = true },

                    new VehicleModel { Id = 118, Code = 118, NameEn = "RX5", NameAr = "آر إكس 5", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 119, Code = 119, NameEn = "ZS", NameAr = "زد إس", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 120, Code = 120, NameEn = "RX8", NameAr = "آر إكس 8", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 121, Code = 121, NameEn = "HS", NameAr = "إتش إس", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 122, Code = 122, NameEn = "MG3", NameAr = "إم جي 3", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 123, Code = 123, NameEn = "MG5", NameAr = "إم جي 5", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 124, Code = 124, NameEn = "MG7", NameAr = "إم جي 7", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 125, Code = 125, NameEn = "GT", NameAr = "جي تي", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 126, Code = 126, NameEn = "ONE", NameAr = "ون", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 127, Code = 127, NameEn = "WHALE", NameAr = "ويل", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 128, Code = 128, NameEn = "MG4", NameAr = "إم جي 4", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 129, Code = 129, NameEn = "RX9", NameAr = "آر إكس 9", VehicleMakerId = 56, IsActive = true },
                    new VehicleModel { Id = 130, Code = 130, NameEn = "Cyberster", NameAr = "سايبرستر", VehicleMakerId = 56, IsActive = true }
               );

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 131, Code = 131, NameEn = "B70", NameAr = "بي 70", VehicleMakerId = 58, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 132, Code = 132, NameEn = "T77 Pro", NameAr = "تي 77 برو", VehicleMakerId = 58, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 133, Code = 133, NameEn = "B70S", NameAr = "بي 70 إس", VehicleMakerId = 58, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 134, Code = 134, NameEn = "T90", NameAr = "تي 90", VehicleMakerId = 58, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 135, Code = 135, NameEn = "O1", NameAr = "أو 1", VehicleMakerId = 22, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 136, Code = 136, NameEn = "O5", NameAr = "أو 5", VehicleMakerId = 22, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 137, Code = 137, NameEn = "O3", NameAr = "أو 3", VehicleMakerId = 22, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 138, Code = 138, NameEn = "O3 Plus", NameAr = "أو 3 بلس", VehicleMakerId = 22, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 139, Code = 139, NameEn = "O9", NameAr = "أو 9", VehicleMakerId = 22, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 140, Code = 140, NameEn = "O6", NameAr = "أو 6", VehicleMakerId = 22, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 141, Code = 141, NameEn = "HR-V", NameAr = "إتش آر في", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 142, Code = 142, NameEn = "Accord", NameAr = "أكورد", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 143, Code = 143, NameEn = "City", NameAr = "سيتي", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 144, Code = 144, NameEn = "Civic", NameAr = "سيفيك", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 145, Code = 145, NameEn = "CR-V", NameAr = "سي آر في", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 146, Code = 146, NameEn = "Odyssey", NameAr = "أوديسي", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 147, Code = 147, NameEn = "Pilot", NameAr = "بايلوت", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 148, Code = 148, NameEn = "ZR-V", NameAr = "زد آر في", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 149, Code = 149, NameEn = "Civic Type R", NameAr = "سيفيك تايب آر", VehicleMakerId = 49, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 150, Code = 150, NameEn = "Accord Hybrid", NameAr = "أكورد هايبرد", VehicleMakerId = 49, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 151, Code = 151, NameEn = "Tiggo 2 Pro", NameAr = "تيجو 2 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 152, Code = 152, NameEn = "Arrizo 5", NameAr = "أريزو 5", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 153, Code = 153, NameEn = "Tiggo 7 Pro", NameAr = "تيجو 7 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 154, Code = 154, NameEn = "Tiggo 8 Pro", NameAr = "تيجو 8 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 155, Code = 155, NameEn = "Arrizo 6 Pro", NameAr = "أريزو 6 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 156, Code = 156, NameEn = "Tiggo 4 Pro", NameAr = "تيجو 4 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 157, Code = 157, NameEn = "Arrizo 5 Pro", NameAr = "أريزو 5 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 158, Code = 158, NameEn = "Arrizo 8 Pro", NameAr = "أريزو 8 برو", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 159, Code = 159, NameEn = "Tiggo 7 Pro Max", NameAr = "تيجو 7 برو ماكس", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 160, Code = 160, NameEn = "Tiggo 8 Pro Max", NameAr = "تيجو 8 برو ماكس", VehicleMakerId = 52, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 161, Code = 161, NameEn = "Tiggo 9", NameAr = "تيجو 9", VehicleMakerId = 52, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 162, Code = 162, NameEn = "G90", NameAr = "جي 90", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 163, Code = 163, NameEn = "G80", NameAr = "جي 80", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 164, Code = 164, NameEn = "G70", NameAr = "جي 70", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 165, Code = 165, NameEn = "GV80", NameAr = "جي في 80", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 166, Code = 166, NameEn = "GV70", NameAr = "جي في 70", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 167, Code = 167, NameEn = "GV60", NameAr = "جي في 60", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 168, Code = 168, NameEn = "G80 EV", NameAr = "جي 80 كهربائي", VehicleMakerId = 6, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 169, Code = 169, NameEn = "G70 EV", NameAr = "جي 70 كهربائي", VehicleMakerId = 6, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 170, Code = 170, NameEn = "Air Pure", NameAr = "إير بيور", VehicleMakerId = 67, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 171, Code = 171, NameEn = "Air Touring", NameAr = "إير تورينق", VehicleMakerId = 67, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 172, Code = 172, NameEn = "Air Grand Touring", NameAr = "إير جراند تورينق", VehicleMakerId = 67, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 173, Code = 173, NameEn = "Air Sapphire", NameAr = "إير سافاير", VehicleMakerId = 67, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 174, Code = 174, NameEn = "Vegas Double Cab", NameAr = "فيجاس كابينة مزدوجة", VehicleMakerId = 23, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 175, Code = 175, NameEn = "Vegas Single Cab", NameAr = "فيجاس كابينة واحدة", VehicleMakerId = 23, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 176, Code = 176, NameEn = "Grand Avenue", NameAr = "جراند أفينيو", VehicleMakerId = 23, IsActive = true });

            builder.Entity<VehicleModel>().HasData(
                    //new VehicleModel { Id = 177, Code = 177, NameEn = "XT4", NameAr = "إكس تي 4", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 178, Code = 178, NameEn = "LYRIQ", NameAr = "ليريك", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 179, Code = 179, NameEn = "XT6", NameAr = "إكس تي 6", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 180, Code = 180, NameEn = "XT5", NameAr = "إكس تي 5", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 181, Code = 181, NameEn = "Escalade", NameAr = "إسكاليد", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 182, Code = 182, NameEn = "Escalade V", NameAr = "إسكاليد V", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 183, Code = 183, NameEn = "Escalade IQ", NameAr = "إسكاليد آي كيو", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 184, Code = 184, NameEn = "Escalade IQL", NameAr = "إسكاليد آي كيو إل", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 185, Code = 185, NameEn = "CT5", NameAr = "سي تي 5", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 186, Code = 186, NameEn = "CT5-V", NameAr = "سي تي 5 V", VehicleMakerId = 31, IsActive = true },
                    //new VehicleModel { Id = 187, Code = 187, NameEn = "CT5-V Blackwing", NameAr = "سي تي 5 في بلاك وينق", VehicleMakerId = 31, IsActive = true },

                    new VehicleModel { Id = 188, Code = 188, NameEn = "Challenger", NameAr = "تشانجر", VehicleMakerId = 45, IsActive = true },
                    new VehicleModel { Id = 189, Code = 189, NameEn = "Charger", NameAr = "تشارجر", VehicleMakerId = 45, IsActive = true },
                    new VehicleModel { Id = 190, Code = 190, NameEn = "Durango", NameAr = "دورانجو", VehicleMakerId = 45, IsActive = true },

                    new VehicleModel { Id = 191, Code = 191, NameEn = "300", NameAr = "300", VehicleMakerId = 47, IsActive = true },

                    new VehicleModel { Id = 192, Code = 192, NameEn = "CS95", NameAr = "سي إس 95", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 193, Code = 193, NameEn = "CS85", NameAr = "سي إس 85", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 194, Code = 194, NameEn = "CS35 Plus", NameAr = "سي إس 35 بلس", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 195, Code = 195, NameEn = "Alsvin", NameAr = "ألسفن", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 196, Code = 196, NameEn = "Hunter", NameAr = "هنتر", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 197, Code = 197, NameEn = "Eado Plus", NameAr = "إيدو بلس", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 198, Code = 198, NameEn = "CS75 Plus", NameAr = "سي إس 75 بلس", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 199, Code = 199, NameEn = "UNI-K", NameAr = "يوني كي", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 200, Code = 200, NameEn = "UNI-T", NameAr = "يوني تي", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 201, Code = 201, NameEn = "UNI-V", NameAr = "يوني في", VehicleMakerId = 9, IsActive = true },
                    new VehicleModel { Id = 202, Code = 202, NameEn = "UNI-S", NameAr = "يوني إس", VehicleMakerId = 9, IsActive = true },

                    new VehicleModel { Id = 203, Code = 203, NameEn = "Wrangler", NameAr = "رانجلر", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 204, Code = 204, NameEn = "Wrangler 85", NameAr = "رانجلر 85", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 205, Code = 205, NameEn = "Wrangler Rock Slide", NameAr = "رانجلر روك سلايد", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 206, Code = 206, NameEn = "Wrangler Moab 392", NameAr = "رانجلر مواب 392", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 207, Code = 207, NameEn = "Wrangler White Cap", NameAr = "رانجلر وايت كاب", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 208, Code = 208, NameEn = "Wrangler Willys 392", NameAr = "رانجلر ويليز 392", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 209, Code = 209, NameEn = "Grand Cherokee", NameAr = "جراند شيروكي", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 210, Code = 210, NameEn = "Gladiator", NameAr = "جلاديتور", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 211, Code = 211, NameEn = "Grand Wagoneer", NameAr = "جراند واجونير", VehicleMakerId = 46, IsActive = true },
                    new VehicleModel { Id = 212, Code = 212, NameEn = "Commander", NameAr = "كوماندر", VehicleMakerId = 46, IsActive = true },

                    new VehicleModel { Id = 213, Code = 213, NameEn = "VX", NameAr = "في إكس", VehicleMakerId = 53, IsActive = true },
                    new VehicleModel { Id = 214, Code = 214, NameEn = "TXL", NameAr = "تي إكس إل", VehicleMakerId = 53, IsActive = true },
                    new VehicleModel { Id = 215, Code = 215, NameEn = "LX", NameAr = "إل إكس", VehicleMakerId = 53, IsActive = true },
                    new VehicleModel { Id = 216, Code = 216, NameEn = "RX", NameAr = "آر إكس", VehicleMakerId = 53, IsActive = true },
                    new VehicleModel { Id = 217, Code = 217, NameEn = "ES", NameAr = "إي إس", VehicleMakerId = 53, IsActive = true },
                    new VehicleModel { Id = 218, Code = 218, NameEn = "ET", NameAr = "إي تي", VehicleMakerId = 53, IsActive = true },

                    new VehicleModel { Id = 219, Code = 219, NameEn = "X70", NameAr = "إكس 70", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 220, Code = 220, NameEn = "X70 Plus", NameAr = "إكس 70 بلس", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 221, Code = 221, NameEn = "X90 Plus", NameAr = "إكس 90 بلس", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 222, Code = 222, NameEn = "Dashing", NameAr = "داشينغ", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 223, Code = 223, NameEn = "T2", NameAr = "تي 2", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 224, Code = 224, NameEn = "X50", NameAr = "إكس 50", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 225, Code = 225, NameEn = "T1", NameAr = "تي 1", VehicleMakerId = 59, IsActive = true },
                    new VehicleModel { Id = 226, Code = 226, NameEn = "G700", NameAr = "جي 700", VehicleMakerId = 59, IsActive = true },

                    new VehicleModel { Id = 227, Code = 227, NameEn = "AX7 MACH", NameAr = "إيه إكس 7 ماتش", VehicleMakerId = 33, IsActive = true },
                    new VehicleModel { Id = 228, Code = 228, NameEn = "Shine", NameAr = "شاين", VehicleMakerId = 33, IsActive = true },
                    new VehicleModel { Id = 229, Code = 229, NameEn = "Shine Max", NameAr = "شاين ماكس", VehicleMakerId = 33, IsActive = true },
                    new VehicleModel { Id = 230, Code = 230, NameEn = "Mage", NameAr = "ميج", VehicleMakerId = 33, IsActive = true },
                    new VehicleModel { Id = 231, Code = 231, NameEn = "Huge", NameAr = "هيوج", VehicleMakerId = 33, IsActive = true },
                    new VehicleModel { Id = 232, Code = 232, NameEn = "7", NameAr = "7", VehicleMakerId = 33, IsActive = true },

                    new VehicleModel { Id = 233, Code = 233, NameEn = "H5", NameAr = "إتش 5", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 234, Code = 234, NameEn = "H9", NameAr = "إتش 9", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 235, Code = 235, NameEn = "HS5", NameAr = "إتش إس 5", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 236, Code = 236, NameEn = "Ousado", NameAr = "أوسادو", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 237, Code = 237, NameEn = "EHS9", NameAr = "إي إتش إس 9", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 238, Code = 238, NameEn = "HS3", NameAr = "إتش إس 3", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 239, Code = 239, NameEn = "H6", NameAr = "إتش 6", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 240, Code = 240, NameEn = "Guoya", NameAr = "غويا", VehicleMakerId = 32, IsActive = true },
                    new VehicleModel { Id = 241, Code = 241, NameEn = "HS7", NameAr = "إتش إس 7", VehicleMakerId = 32, IsActive = true },

                    new VehicleModel { Id = 242, Code = 242, NameEn = "GS3 EMZOOM", NameAr = "جي إس 3 إم زوم", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 243, Code = 243, NameEn = "GS8 Traveller", NameAr = "جي إس 8 ترافلر", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 244, Code = 244, NameEn = "GS8", NameAr = "جي إس 8", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 245, Code = 245, NameEn = "Empow", NameAr = "إمباو", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 246, Code = 246, NameEn = "Empow Sport", NameAr = "إمباو سبورت", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 247, Code = 247, NameEn = "EMKOO", NameAr = "إم كو", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 248, Code = 248, NameEn = "GS3", NameAr = "جي إس 3", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 249, Code = 249, NameEn = "GS4", NameAr = "جي إس 4", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 250, Code = 250, NameEn = "M8", NameAr = "إم 8", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 251, Code = 251, NameEn = "HYPTEC HT", NameAr = "هايبتك إتش تي", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 252, Code = 252, NameEn = "AION ES", NameAr = "آيون إي إس", VehicleMakerId = 37, IsActive = true },
                    new VehicleModel { Id = 253, Code = 253, NameEn = "AION V", NameAr = "آيون في", VehicleMakerId = 37, IsActive = true },

                    new VehicleModel { Id = 254, Code = 254, NameEn = "Giulia", NameAr = "جوليا", VehicleMakerId = 27, IsActive = true },
                    new VehicleModel { Id = 255, Code = 255, NameEn = "Stelvio", NameAr = "ستيلفيو", VehicleMakerId = 27, IsActive = true },
                    new VehicleModel { Id = 256, Code = 256, NameEn = "Tonale", NameAr = "تونالي", VehicleMakerId = 27, IsActive = true },

                    new VehicleModel { Id = 257, Code = 257, NameEn = "500e", NameAr = "500 إي", VehicleMakerId = 26, IsActive = true },

                    new VehicleModel { Id = 258, Code = 258, NameEn = "2500", NameAr = "2500", VehicleMakerId = 48, IsActive = true },
                    new VehicleModel { Id = 259, Code = 259, NameEn = "1500 Laramie", NameAr = "1500 لارامي", VehicleMakerId = 48, IsActive = true },
                    new VehicleModel { Id = 260, Code = 260, NameEn = "1500 Rebel", NameAr = "1500 ريبيل", VehicleMakerId = 48, IsActive = true },
                    new VehicleModel { Id = 261, Code = 261, NameEn = "1500 Limited", NameAr = "1500 ليميتد", VehicleMakerId = 48, IsActive = true },
                    new VehicleModel { Id = 262, Code = 262, NameEn = "1500 Tungsten", NameAr = "1500 تنجستين", VehicleMakerId = 48, IsActive = true },
                    new VehicleModel { Id = 263, Code = 263, NameEn = "1500 RHO", NameAr = "1500 آر إتش أو", VehicleMakerId = 48, IsActive = true },

                    new VehicleModel { Id = 264, Code = 264, NameEn = "500E", NameAr = "500 إي", VehicleMakerId = 28, IsActive = true },

                    new VehicleModel { Id = 265, Code = 265, NameEn = "Mazda 3", NameAr = "مازدا 3", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 266, Code = 266, NameEn = "Mazda 3 Hatchback", NameAr = "مازدا 3 هاتشباك", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 267, Code = 267, NameEn = "CX-3", NameAr = "سي إكس 3", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 268, Code = 268, NameEn = "CX-30", NameAr = "سي إكس 30", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 269, Code = 269, NameEn = "CX-5", NameAr = "سي إكس 5", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 270, Code = 270, NameEn = "CX-9", NameAr = "سي إكس 9", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 271, Code = 271, NameEn = "CX-60", NameAr = "سي إكس 60", VehicleMakerId = 66, IsActive = true },
                    new VehicleModel { Id = 272, Code = 272, NameEn = "CX-90", NameAr = "سي إكس 90", VehicleMakerId = 66, IsActive = true },

                    new VehicleModel { Id = 273, Code = 273, NameEn = "Duster", NameAr = "داستر", VehicleMakerId = 5, IsActive = true },
                    new VehicleModel { Id = 274, Code = 274, NameEn = "Koleos", NameAr = "كوليوس", VehicleMakerId = 5, IsActive = true },
                    new VehicleModel { Id = 275, Code = 275, NameEn = "Megane", NameAr = "ميجان", VehicleMakerId = 5, IsActive = true },
                    new VehicleModel { Id = 276, Code = 276, NameEn = "Arkana", NameAr = "أركانا", VehicleMakerId = 5, IsActive = true },
                    new VehicleModel { Id = 277, Code = 277, NameEn = "5 Turbo 3E", NameAr = "5 تيربو 3 إي", VehicleMakerId = 5, IsActive = true }
                );

            builder.Entity<VehicleModel>().HasData(
                    new VehicleModel { Id = 278, Code = 278, NameEn = "EQE", NameAr = "إي كيو إي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 279, Code = 279, NameEn = "EQS", NameAr = "إي كيو إس", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 280, Code = 280, NameEn = "A-Class", NameAr = "الفئة A", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 281, Code = 281, NameEn = "C-Class", NameAr = "الفئة C", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 282, Code = 282, NameEn = "E-Class", NameAr = "الفئة E", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 283, Code = 283, NameEn = "S-Class", NameAr = "الفئة S", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 284, Code = 284, NameEn = "Maybach S-Class", NameAr = "مايباخ الفئة S", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 285, Code = 285, NameEn = "EQA", NameAr = "إي كيو إيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 286, Code = 286, NameEn = "EQB", NameAr = "إي كيو بي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 287, Code = 287, NameEn = "EQE", NameAr = "إي كيو إي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 288, Code = 288, NameEn = "Maybach EQS SUV", NameAr = "مايباخ إي كيو إس إس يو في", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 289, Code = 289, NameEn = "GLA", NameAr = "جي إل إيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 290, Code = 290, NameEn = "GLB", NameAr = "جي إل بي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 291, Code = 291, NameEn = "GLC", NameAr = "جي إل سي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 292, Code = 292, NameEn = "GLC Coupe", NameAr = "جي إل سي كوبيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 293, Code = 293, NameEn = "GLE", NameAr = "جي إل إي", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 294, Code = 294, NameEn = "GLE Coupe", NameAr = "جي إل إي كوبيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 295, Code = 295, NameEn = "G-Class", NameAr = "الفئة G", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 296, Code = 296, NameEn = "GLS", NameAr = "جي إل إس", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 297, Code = 297, NameEn = "Maybach GLS", NameAr = "مايباخ جي إل إس", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 298, Code = 298, NameEn = "GLA Coupe", NameAr = "جي إل إيه كوبيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 299, Code = 299, NameEn = "AMG GT Coupe", NameAr = "إيه إم جي جي تي كوبيه", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 300, Code = 300, NameEn = "AMG GT 4-Door", NameAr = "إيه إم جي جي تي أربع أبواب", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 301, Code = 301, NameEn = "SL Roadster", NameAr = "إس إل رودستر", VehicleMakerId = 44, IsActive = true },
                    new VehicleModel { Id = 302, Code = 302, NameEn = "A-Class Hatchback", NameAr = "الفئة A هاتشباك", VehicleMakerId = 44, IsActive = true },

                    new VehicleModel { Id = 303, Code = 303, NameEn = "Series 1", NameAr = "السلسلة 1", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 304, Code = 304, NameEn = "Series 2", NameAr = "السلسلة 2", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 305, Code = 305, NameEn = "Series 3", NameAr = "السلسلة 3", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 306, Code = 306, NameEn = "Series 4", NameAr = "السلسلة 4", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 307, Code = 307, NameEn = "Series 5", NameAr = "السلسلة 5", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 308, Code = 308, NameEn = "Series 7", NameAr = "السلسلة 7", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 309, Code = 309, NameEn = "Series 8 Gran Coupe", NameAr = "السلسلة 8 غران كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 310, Code = 310, NameEn = "Series 4 Convertible", NameAr = "السلسلة 4 مكشوفة", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 311, Code = 311, NameEn = "Series 4 Gran Coupe", NameAr = "السلسلة 4 غران كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 312, Code = 312, NameEn = "Series 4 Coupe", NameAr = "السلسلة 4 كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 313, Code = 313, NameEn = "Series 2 Gran Coupe", NameAr = "السلسلة 2 غران كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 314, Code = 314, NameEn = "Series 2 Coupe", NameAr = "السلسلة 2 كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 315, Code = 315, NameEn = "M2", NameAr = "إم 2", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 316, Code = 316, NameEn = "X1", NameAr = "إكس 1", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 317, Code = 317, NameEn = "X2", NameAr = "إكس 2", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 318, Code = 318, NameEn = "X3", NameAr = "إكس 3", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 319, Code = 319, NameEn = "X4", NameAr = "إكس 4", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 320, Code = 320, NameEn = "X5", NameAr = "إكس 5", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 321, Code = 321, NameEn = "X6", NameAr = "إكس 6", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 322, Code = 322, NameEn = "M3", NameAr = "إم 3", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 323, Code = 323, NameEn = "XM", NameAr = "إكس إم", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 324, Code = 324, NameEn = "X6M", NameAr = "إكس 6 إم", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 325, Code = 325, NameEn = "X5M", NameAr = "إكس 5 إم", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 326, Code = 326, NameEn = "X4M", NameAr = "إكس 4 إم", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 327, Code = 327, NameEn = "Z4", NameAr = "زد 4", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 328, Code = 328, NameEn = "M8 Competition Gran Coupe", NameAr = "إم 8 كومبيتشن غران كوبيه", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 329, Code = 329, NameEn = "M4 Competition", NameAr = "إم 4 كومبيتشن", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 330, Code = 330, NameEn = "M4 CS", NameAr = "إم 4 سي إس", VehicleMakerId = 12, IsActive = true },
                    new VehicleModel { Id = 331, Code = 331, NameEn = "M3 Competition", NameAr = "إم 3 كومبيتشن", VehicleMakerId = 12, IsActive = true },

                    new VehicleModel { Id = 332, Code = 332, NameEn = "Macan", NameAr = "ماكان", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 333, Code = 333, NameEn = "Cayenne", NameAr = "كاين", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 334, Code = 334, NameEn = "Panamera", NameAr = "باناميرا", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 335, Code = 335, NameEn = "Taycan", NameAr = "تايكان", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 336, Code = 336, NameEn = "911", NameAr = "911", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 337, Code = 337, NameEn = "718 Boxster", NameAr = "718 بوكستر", VehicleMakerId = 40, IsActive = true },
                    new VehicleModel { Id = 338, Code = 338, NameEn = "718 Cayman", NameAr = "718 كايمان", VehicleMakerId = 40, IsActive = true },

                    new VehicleModel { Id = 339, Code = 339, NameEn = "S e-tron GT", NameAr = "إس إي ترون جي تي", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 340, Code = 340, NameEn = "S3 SPORTBACK", NameAr = "إس 3 سبورت باك", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 341, Code = 341, NameEn = "S3", NameAr = "إس 3", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 342, Code = 342, NameEn = "A3", NameAr = "إيه 3", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 343, Code = 343, NameEn = "RS 3", NameAr = "آر إس 3", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 344, Code = 344, NameEn = "RS3 SPORTBACK", NameAr = "آر إس 3 سبورت باك", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 345, Code = 345, NameEn = "A5", NameAr = "إيه 5", VehicleMakerId = 38, IsActive = true },
                    //new VehicleModel { Id = 346, Code = 346, NameEn = "Q5", NameAr = "كيو 5", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 347, Code = 347, NameEn = "S5", NameAr = "إس 5", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 348, Code = 348, NameEn = "A8", NameAr = "إيه 8", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 349, Code = 349, NameEn = "A8 L", NameAr = "إيه 8 إل", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 350, Code = 350, NameEn = "S8", NameAr = "إس 8", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 351, Code = 351, NameEn = "Q3 SPORTBACK", NameAr = "كيو 3 سبورت باك", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 352, Code = 352, NameEn = "Q5 SPORTBACK", NameAr = "كيو 5 سبورت باك", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 353, Code = 353, NameEn = "SQ5 SPORTBACK", NameAr = "إس كيو 5 سبورت باك", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 354, Code = 354, NameEn = "Q3", NameAr = "كيو 3", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 355, Code = 355, NameEn = "Q2", NameAr = "كيو 2", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 356, Code = 356, NameEn = "Q5", NameAr = "كيو 5", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 357, Code = 357, NameEn = "SQ5", NameAr = "إس كيو 5", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 358, Code = 358, NameEn = "Q7", NameAr = "كيو 7", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 359, Code = 359, NameEn = "SQ7", NameAr = "إس كيو 7", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 360, Code = 360, NameEn = "Q8", NameAr = "كيو 8", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 361, Code = 361, NameEn = "SQ8", NameAr = "إس كيو 8", VehicleMakerId = 38, IsActive = true },
                    new VehicleModel { Id = 362, Code = 362, NameEn = "RS Q8 Performance", NameAr = "آر إس كيو 8 بيرفورمانس", VehicleMakerId = 38, IsActive = true },

                    new VehicleModel { Id = 363, Code = 363, NameEn = "Jetta", NameAr = "جيتا", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 364, Code = 364, NameEn = "Passat", NameAr = "باسات", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 365, Code = 365, NameEn = "Arteon", NameAr = "أرتيون", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 366, Code = 366, NameEn = "Tiguan", NameAr = "تيغوان", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 367, Code = 367, NameEn = "Teramont", NameAr = "تيرامونت", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 368, Code = 368, NameEn = "Touareg", NameAr = "توارق", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 369, Code = 369, NameEn = "Golf", NameAr = "جولف", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 370, Code = 370, NameEn = "T-Roc", NameAr = "تي روك", VehicleMakerId = 39, IsActive = true },
                    //new VehicleModel { Id = 371, Code = 371, NameEn = "Tiguan", NameAr = "تيغوان", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 372, Code = 372, NameEn = "Amarok", NameAr = "أماروك", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 373, Code = 373, NameEn = "Crafter", NameAr = "كرافتر", VehicleMakerId = 39, IsActive = true },
                    new VehicleModel { Id = 374, Code = 374, NameEn = "Golf GTI", NameAr = "جولف جي تي آي", VehicleMakerId = 39, IsActive = true },

                    new VehicleModel { Id = 375, Code = 375, NameEn = "Jaguar F-PACE", NameAr = "جاغوار إف-بيس", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 376, Code = 376, NameEn = "Jaguar E-PACE", NameAr = "جاغوار إي-بيس", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 377, Code = 377, NameEn = "Jaguar F-TYPE", NameAr = "جاغوار إف تايب", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 378, Code = 378, NameEn = "F-TYPE ZP EDITION", NameAr = "إف تايب زد بي إديشن", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 379, Code = 379, NameEn = "F-PACE SVR", NameAr = "إف بيس إس في آر", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 380, Code = 380, NameEn = "XE SV PROJECT 8", NameAr = "إكس إي إس في بروجيكت 8", VehicleMakerId = 17, IsActive = true },
                    new VehicleModel { Id = 381, Code = 381, NameEn = "F-PACE Jaguar", NameAr = "جاغوار إف-بيس", VehicleMakerId = 17, IsActive = true }
            );

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 382, Code = 382, NameEn = "Defender 90", NameAr = "ديفندر 90", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 383, Code = 383, NameEn = "Defender 110", NameAr = "ديفندر 110", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 384, Code = 384, NameEn = "Defender 130", NameAr = "ديفندر 130", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 385, Code = 385, NameEn = "Defender Octa", NameAr = "ديفندر اوكتا", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 386, Code = 386, NameEn = "Classic Defender V80", NameAr = "كلاسيك ديفندير V80", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 387, Code = 387, NameEn = "Discovery", NameAr = "ديسكفري", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 388, Code = 388, NameEn = "Discovery Sport", NameAr = "ديسكفري سبورت", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 389, Code = 389, NameEn = "Range Rover", NameAr = "رينج روفر", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 390, Code = 390, NameEn = "Range Rover Sport", NameAr = "رينج روفر سبورت", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 391, Code = 391, NameEn = "Range Rover Velar", NameAr = "رينج روفر فيلار", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 392, Code = 392, NameEn = "Range Rover Evoque", NameAr = "رينج روفر ايفوك", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 393, Code = 393, NameEn = "Range Rover SV", NameAr = "رينج روفر SV", VehicleMakerId = 18, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 394, Code = 394, NameEn = "Range Rover Sport SV", NameAr = "رينج روفر سبورت SV", VehicleMakerId = 18, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 395, Code = 395, NameEn = "WRX", NameAr = "دبليو آر إكس", VehicleMakerId = 63, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 396, Code = 396, NameEn = "Forester", NameAr = "فورستر", VehicleMakerId = 63, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 397, Code = 397, NameEn = "Crosstrek", NameAr = "كروس تريك", VehicleMakerId = 63, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 398, Code = 398, NameEn = "BJ80", NameAr = "بي جي 80", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 399, Code = 399, NameEn = "BJ40 F", NameAr = "بي جي 40 إف", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 400, Code = 400, NameEn = "BJ40 SE", NameAr = "بي جي 40 إس إي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 401, Code = 401, NameEn = "BJ30", NameAr = "بي جي 30", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 402, Code = 402, NameEn = "BJ40 S Off-Road", NameAr = "بي جي 40 إس أوف رود", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 403, Code = 403, NameEn = "D50", NameAr = "دي 50", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 404, Code = 404, NameEn = "X35 4AT Luxury", NameAr = "إكس 35 4 إيه تي لكجري", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 405, Code = 405, NameEn = "X35 Elite CVT", NameAr = "إكس 35 إليت سي في تي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 406, Code = 406, NameEn = "X35 CVT Luxury", NameAr = "إكس 35 سي في تي لكجري", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 407, Code = 407, NameEn = "X55 Turbo LV2", NameAr = "إكس 55 تيربو إل في 2", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 408, Code = 408, NameEn = "X55 Turbo LV3", NameAr = "إكس 55 تيربو إل في 3", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 409, Code = 409, NameEn = "X55 Turbo LV4", NameAr = "إكس 55 تيربو إل في 4", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 410, Code = 410, NameEn = "BAIC U5 Plus Luxury CVT", NameAr = "بايك يو 5 بلس لكجري سي في تي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 411, Code = 411, NameEn = "BAIC U5 Plus Luxury CVT SR", NameAr = "بايك يو 5 بلس لكجري سي في تي إس آر", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 412, Code = 412, NameEn = "BAIC U5 Plus Honor CVT", NameAr = "بايك يو 5 بلس هونر سي في تي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 413, Code = 413, NameEn = "BJ40 C Turbo 8AT Honor", NameAr = "بي جي 40 سي تيربو 8 إيه تي هونر", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 414, Code = 414, NameEn = "BJ40 C Exclusive", NameAr = "بي جي 40 سي إكزكلوسيف", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 415, Code = 415, NameEn = "BJ40 Champion 2.3T", NameAr = "بي جي 40 تشامبيون 2.3 تي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 416, Code = 416, NameEn = "BJ40 Champion Turbo 8AT", NameAr = "بي جي 40 تشامبيون تيربو 8 إيه تي", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 417, Code = 417, NameEn = "BJ60 Flagship", NameAr = "بي جي 60 فلاجشيب", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 418, Code = 418, NameEn = "BJ60 Elite", NameAr = "بي جي 60 إليت", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 419, Code = 419, NameEn = "X7 Honor", NameAr = "إكس 7 أونور", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 420, Code = 420, NameEn = "X7 Luxury", NameAr = "إكس 7 لكجري", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 421, Code = 421, NameEn = "X7 Elite", NameAr = "إكس 7 إليت", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 422, Code = 422, NameEn = "X7 Comfort", NameAr = "إكس 7 كومفورت", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 423, Code = 423, NameEn = "X7 Exclusive", NameAr = "إكس 7 إكزكلوسيف", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 424, Code = 424, NameEn = "X7 Exclusive Turbo", NameAr = "إكس 7 إكزكلوسيف تيربو", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 425, Code = 425, NameEn = "X7 Flagship Turbo", NameAr = "إكس 7 فلاجشيب تيربو", VehicleMakerId = 72, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 426, Code = 426, NameEn = "X7 Flagship", NameAr = "إكس 7 فلاجشيب", VehicleMakerId = 72, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 427, Code = 427, NameEn = "BYD SEALION 5", NameAr = "سيلايون 5", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 428, Code = 428, NameEn = "BYD ATTO 8", NameAr = "اتو 8", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 429, Code = 429, NameEn = "BYD SONG PLUS", NameAr = "سونغ بلس", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 430, Code = 430, NameEn = "BYD SHARK 6", NameAr = "شارك 6", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 431, Code = 431, NameEn = "BYD SEAL 7", NameAr = "سيل 7", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 432, Code = 432, NameEn = "BYD QIN PLUS", NameAr = "تشين بلس", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 433, Code = 433, NameEn = "BYD SEALION 7", NameAr = "سيلايون 7", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 434, Code = 434, NameEn = "BYD SEAL", NameAr = "سيل", VehicleMakerId = 74, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 435, Code = 435, NameEn = "BYD ATTO 3", NameAr = "اتو 3", VehicleMakerId = 74, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 436, Code = 436, NameEn = "320", NameAr = "320", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 437, Code = 437, NameEn = "X50", NameAr = "إكس 50", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 438, Code = 438, NameEn = "X60", NameAr = "إكس 60", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 439, Code = 439, NameEn = "620", NameAr = "620", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 440, Code = 440, NameEn = "X80", NameAr = "إكس 80", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 441, Code = 441, NameEn = "X70", NameAr = "إكس 70", VehicleMakerId = 73, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 442, Code = 442, NameEn = "820", NameAr = "820", VehicleMakerId = 73, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 443, Code = 443, NameEn = "Octavia", NameAr = "أوكتافيا", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 444, Code = 444, NameEn = "Superb", NameAr = "سوبرب", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 445, Code = 445, NameEn = "Superb Wagon", NameAr = "سوبرب WAGON", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 446, Code = 446, NameEn = "Kodiaq", NameAr = "كودياك", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 447, Code = 447, NameEn = "Octavia RS", NameAr = "اوكتافيا RS", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 448, Code = 448, NameEn = "Kushaq Monte Carlo", NameAr = "كوشاك مونتي كارلو", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 449, Code = 449, NameEn = "Kushaq", NameAr = "كوشاك", VehicleMakerId = 43, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 450, Code = 450, NameEn = "Karoq", NameAr = "كاروك", VehicleMakerId = 43, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 451, Code = 451, NameEn = "D-Max Standard", NameAr = "دي ماكس ستاندر", VehicleMakerId = 64, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 452, Code = 452, NameEn = "MU-X", NameAr = "ام يو إكس", VehicleMakerId = 64, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 453, Code = 453, NameEn = "D-Max LS", NameAr = "دي ماكس إل اس", VehicleMakerId = 64, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 454, Code = 454, NameEn = "D-Max GT", NameAr = "دي ماكس جي تي", VehicleMakerId = 64, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 455, Code = 455, NameEn = "Grand Vitara", NameAr = "جراند فيتارا", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 456, Code = 456, NameEn = "Swift", NameAr = "سويفت", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 457, Code = 457, NameEn = "Ertiga", NameAr = "إرتيجا", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 458, Code = 458, NameEn = "Carry", NameAr = "كاري", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 459, Code = 459, NameEn = "Ciaz", NameAr = "سياز", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 460, Code = 460, NameEn = "Vitara", NameAr = "فيتارا", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 461, Code = 461, NameEn = "Jimny 3-Door", NameAr = "جيمني 3 ابواب", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 462, Code = 462, NameEn = "Baleno", NameAr = "بالينو", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 463, Code = 463, NameEn = "Dzire", NameAr = "ديزاير", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 464, Code = 464, NameEn = "Fronx", NameAr = "فرونكس", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 465, Code = 465, NameEn = "Eeco", NameAr = "ايكو", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 466, Code = 466, NameEn = "Jimny 5-Door", NameAr = "جيمني 5 أبواب", VehicleMakerId = 65, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 467, Code = 467, NameEn = "Across", NameAr = "أكروس", VehicleMakerId = 65, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 468, Code = 468, NameEn = "Wingle 5", NameAr = "ونجل 5", VehicleMakerId = 61, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 469, Code = 469, NameEn = "Wingle 7", NameAr = "ونجل 7", VehicleMakerId = 61, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 470, Code = 470, NameEn = "Power Individual", NameAr = "باور انديفيجوال", VehicleMakerId = 61, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 471, Code = 471, NameEn = "King Kong", NameAr = "كينج كونج", VehicleMakerId = 61, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 472, Code = 472, NameEn = "Power Commercial", NameAr = "باور كوميرشال", VehicleMakerId = 61, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 473, Code = 473, NameEn = "GTS", NameAr = "جي تي اس", VehicleMakerId = 68, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 474, Code = 474, NameEn = "Artura", NameAr = "ارتورا", VehicleMakerId = 68, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 475, Code = 475, NameEn = "750S", NameAr = "اس 750", VehicleMakerId = 68, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 476, Code = 476, NameEn = "Senna", NameAr = "سينا", VehicleMakerId = 68, IsActive = true });

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 477, Code = 477, NameEn = "C4", NameAr = "سي 4", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 478, Code = 478, NameEn = "C4 X", NameAr = "سي 4 إكس", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 479, Code = 479, NameEn = "C5 Aircross", NameAr = "سي 5 إيركروس", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 480, Code = 480, NameEn = "C3", NameAr = "سي 3", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 481, Code = 481, NameEn = "1", NameAr = "واي", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 482, Code = 482, NameEn = "X", NameAr = "إكس", VehicleMakerId = 11, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 483, Code = 483, NameEn = "7X", NameAr = "7 إكس", VehicleMakerId = 11, IsActive = true });

            builder.Entity<VehicleModel>().HasData(
                    new VehicleModel { Id = 484, Code = 484, NameEn = "Temerario", NameAr = "تيميراريو", VehicleMakerId = 42, IsActive = true },
                    new VehicleModel { Id = 485, Code = 485, NameEn = "Revuelto", NameAr = "ريفويلتو", VehicleMakerId = 42, IsActive = true },
                    new VehicleModel { Id = 486, Code = 486, NameEn = "Urus SE", NameAr = "أوروس إس إي", VehicleMakerId = 42, IsActive = true },

                    new VehicleModel { Id = 487, Code = 487, NameEn = "SF90 Stradale", NameAr = "إس إف 90 سترادالي", VehicleMakerId = 70, IsActive = true },
                    new VehicleModel { Id = 488, Code = 488, NameEn = "296 GTB", NameAr = "296 جي تي بي", VehicleMakerId = 70, IsActive = true },
                    new VehicleModel { Id = 489, Code = 489, NameEn = "SF90 Spider", NameAr = "اس اف 90 سبايدر", VehicleMakerId = 70, IsActive = true },
                    new VehicleModel { Id = 490, Code = 490, NameEn = "Ferrari Roma", NameAr = "فيراري روما", VehicleMakerId = 70, IsActive = true },
                    new VehicleModel { Id = 491, Code = 491, NameEn = "Ferrari Portofino M", NameAr = "فيراري بورتوفينو ام", VehicleMakerId = 70, IsActive = true },

                    new VehicleModel { Id = 492, Code = 492, NameEn = "Bentayga Speed", NameAr = "بنتايجا سبيد", VehicleMakerId = 41, IsActive = true },
                    new VehicleModel { Id = 493, Code = 493, NameEn = "Bentayga Azure", NameAr = "بنتايجا أزور", VehicleMakerId = 41, IsActive = true },
                    new VehicleModel { Id = 494, Code = 494, NameEn = "Bentayga Extended Wheelbase", NameAr = "بنتايجا قاعدة عجلات ممتدة", VehicleMakerId = 41, IsActive = true },
                    new VehicleModel { Id = 495, Code = 495, NameEn = "Continental GT Convertible", NameAr = "كونتيننتال GT كشف", VehicleMakerId = 41, IsActive = true },
                    new VehicleModel { Id = 496, Code = 496, NameEn = "Continental GT Speed", NameAr = "كونتيننتال GT سبيد", VehicleMakerId = 41, IsActive = true },
                    new VehicleModel { Id = 497, Code = 497, NameEn = "Continental GT Mulliner", NameAr = "كونتيننتال GT مولينر", VehicleMakerId = 41, IsActive = true },

                    new VehicleModel { Id = 498, Code = 498, NameEn = "Phantom", NameAr = "فانتوم", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 499, Code = 499, NameEn = "Phantom Extended", NameAr = "فانتوم ممتد", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 500, Code = 500, NameEn = "Spectre", NameAr = "سبيكتر", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 501, Code = 501, NameEn = "Ghost", NameAr = "غوست", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 502, Code = 502, NameEn = "Ghost Extended", NameAr = "غوست ممتد", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 503, Code = 503, NameEn = "Cullinan", NameAr = "كولينان", VehicleMakerId = 14, IsActive = true },
                    new VehicleModel { Id = 504, Code = 504, NameEn = "Black Badge", NameAr = "بلاك بادج", VehicleMakerId = 14, IsActive = true },

                    new VehicleModel { Id = 505, Code = 505, NameEn = "MINI John Cooper Works", NameAr = "ميني جون كوبر وركس", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 506, Code = 506, NameEn = "MINI Countryman Electric", NameAr = "ميني كانتريمان الكهربائية", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 507, Code = 507, NameEn = "MINI Cooper Electric", NameAr = "ميني كوبر الكهربائية", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 508, Code = 508, NameEn = "MINI Countryman", NameAr = "ميني كانتريمان", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 509, Code = 509, NameEn = "MINI Cooper", NameAr = "ميني كوبر", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 510, Code = 510, NameEn = "MINI Cooper 5-Door", NameAr = "ميني كوبر خمس أبواب", VehicleMakerId = 13, IsActive = true },
                    new VehicleModel { Id = 511, Code = 511, NameEn = "MINI Aceman", NameAr = "ميني آيسمان", VehicleMakerId = 13, IsActive = true },

                    new VehicleModel { Id = 512, Code = 512, NameEn = "500", NameAr = "500", VehicleMakerId = 62, IsActive = true },
                    new VehicleModel { Id = 513, Code = 513, NameEn = "300", NameAr = "300", VehicleMakerId = 62, IsActive = true },

                    new VehicleModel { Id = 514, Code = 514, NameEn = "C7", NameAr = "سي 7", VehicleMakerId = 54, IsActive = true },
                    new VehicleModel { Id = 515, Code = 515, NameEn = "C5", NameAr = "سي 5", VehicleMakerId = 54, IsActive = true },
                    new VehicleModel { Id = 516, Code = 516, NameEn = "E5", NameAr = "إي 5", VehicleMakerId = 54, IsActive = true },

                    new VehicleModel { Id = 517, Code = 517, NameEn = "J7SHS", NameAr = "جي 7 إس إتش إس", VehicleMakerId = 55, IsActive = true },
                    new VehicleModel { Id = 518, Code = 518, NameEn = "5", NameAr = "5", VehicleMakerId = 55, IsActive = true },
                    new VehicleModel { Id = 519, Code = 519, NameEn = "7", NameAr = "7", VehicleMakerId = 55, IsActive = true },
                    new VehicleModel { Id = 520, Code = 520, NameEn = "8", NameAr = "8", VehicleMakerId = 55, IsActive = true },

                    new VehicleModel { Id = 521, Code = 521, NameEn = "X3", NameAr = "إكس 3", VehicleMakerId = 77, IsActive = true },
                    new VehicleModel { Id = 522, Code = 522, NameEn = "X3 PRO", NameAr = "إكس 3 برو", VehicleMakerId = 77, IsActive = true },
                    new VehicleModel { Id = 523, Code = 523, NameEn = "E5", NameAr = "إي 5", VehicleMakerId = 77, IsActive = true },
                    new VehicleModel { Id = 524, Code = 524, NameEn = "X7", NameAr = "إكس 7", VehicleMakerId = 77, IsActive = true }
                );


            builder.Entity<VehicleModel>().HasData(
                    new VehicleModel { Id = 525, Code = 525, NameEn = "Motorhome", NameAr = "المنزل المتحرك", VehicleMakerId = 23, IsActive = true },
                    new VehicleModel { Id = 526, Code = 526, NameEn = "Grand Avenue Plus", NameAr = "جراند أفينيو بلس", VehicleMakerId = 23, IsActive = true },
                    new VehicleModel { Id = 527, Code = 527, NameEn = "Grand Avenue Pro", NameAr = "جراند أفينيو برو", VehicleMakerId = 23, IsActive = true },

                    new VehicleModel { Id = 528, Code = 528, NameEn = "H9", NameAr = "إتش 9", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 529, Code = 529, NameEn = "H6", NameAr = "إتش 6", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 530, Code = 530, NameEn = "Jolion", NameAr = "جوليان", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 531, Code = 531, NameEn = "H6 GT", NameAr = "إتش 6 جي تي", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 532, Code = 532, NameEn = "Jolion Pro", NameAr = "جوليان برو", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 533, Code = 533, NameEn = "H6 HEV", NameAr = "إتش 6 HEV", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 534, Code = 534, NameEn = "H7", NameAr = "إتش 7", VehicleMakerId = 60, IsActive = true },
                    new VehicleModel { Id = 535, Code = 535, NameEn = "V7", NameAr = "في 7", VehicleMakerId = 60, IsActive = true },

                    new VehicleModel { Id = 536, Code = 536, NameEn = "Q50", NameAr = "كيو 50", VehicleMakerId = 25, IsActive = true },
                    new VehicleModel { Id = 537, Code = 537, NameEn = "QX50", NameAr = "كيو إكس 50", VehicleMakerId = 25, IsActive = true },
                    new VehicleModel { Id = 538, Code = 538, NameEn = "QX60", NameAr = "كيو إكس 60", VehicleMakerId = 25, IsActive = true },
                    new VehicleModel { Id = 539, Code = 539, NameEn = "QX80", NameAr = "كيو إكس 80", VehicleMakerId = 25, IsActive = true },
                    new VehicleModel { Id = 540, Code = 540, NameEn = "QX55", NameAr = "كيو إكس 55", VehicleMakerId = 25, IsActive = true },

                    new VehicleModel { Id = 541, Code = 541, NameEn = "Corvette", NameAr = "كورفيت", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 542, Code = 542, NameEn = "Silverado LD", NameAr = "سيلفرادو LD", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 543, Code = 543, NameEn = "Suburban", NameAr = "سوبربان", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 544, Code = 544, NameEn = "Tahoe", NameAr = "تاهو", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 545, Code = 545, NameEn = "Traverse", NameAr = "ترافيرس", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 546, Code = 546, NameEn = "Captiva EV", NameAr = "كابتيفا الكهربائية", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 547, Code = 547, NameEn = "Groove", NameAr = "جرووف", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 548, Code = 548, NameEn = "Captiva PHEV", NameAr = "كابتيفا", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 549, Code = 549, NameEn = "Silverado HD", NameAr = "سيلفرادو HD", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 550, Code = 550, NameEn = "Equinox EV", NameAr = "إكوينوكس EV", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 551, Code = 551, NameEn = "Spark EUV", NameAr = "سبارك EUV", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 552, Code = 552, NameEn = "Corvette Z06", NameAr = "كورفيت Z06", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 553, Code = 553, NameEn = "Corvette ZR1", NameAr = "كورفيت ZR1", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 554, Code = 554, NameEn = "Corvette E-Ray", NameAr = "كورفيت E-Ray", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 555, Code = 555, NameEn = "Captiva", NameAr = "كابتيفا", VehicleMakerId = 29, IsActive = true },
                    new VehicleModel { Id = 556, Code = 556, NameEn = "Cruze", NameAr = "كروز", VehicleMakerId = 29, IsActive = true }

                //new VehicleModel { Id = 557, Code = 557, NameEn = "Acadia", NameAr = "أكاديا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 558, Code = 558, NameEn = "Acadia AT4X", NameAr = "أكاديا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 559, Code = 559, NameEn = "Acadia Denali", NameAr = "أكاديا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 560, Code = 560, NameEn = "Terrain", NameAr = "تيرين", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 561, Code = 561, NameEn = "Terrain AT4X", NameAr = "تيرين", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 562, Code = 562, NameEn = "Terrain Denali", NameAr = "تيرين", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 563, Code = 563, NameEn = "Yukon", NameAr = "يوكن", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 564, Code = 564, NameEn = "Yukon XL", NameAr = "يوكن", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 565, Code = 565, NameEn = "Yukon AT4X", NameAr = "يوكن", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 566, Code = 566, NameEn = "Yukon AT4 Ultimate", NameAr = "يوكن", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 567, Code = 567, NameEn = "Yukon Denali", NameAr = "يوكن", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 568, Code = 568, NameEn = "Sierra LD", NameAr = "سييرا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 569, Code = 569, NameEn = "Sierra HD", NameAr = "سييرا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 570, Code = 570, NameEn = "Sierra AT4X", NameAr = "سييرا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 571, Code = 571, NameEn = "Sierra Denali LD", NameAr = "سييرا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 572, Code = 572, NameEn = "Sierra Denali HD", NameAr = "سييرا", VehicleMakerId = 30, IsActive = true },
                //new VehicleModel { Id = 573, Code = 573, NameEn = "Canyon AT4X", NameAr = "كانيون", VehicleMakerId = 30, IsActive = true }
                );

            builder.Entity<VehicleModel>().HasData(

                    new VehicleModel { Id = 574, Code = 574, NameEn = "Ghibli GT Hybrid", NameAr = "جيبلي جي تي هايبرد", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 575, Code = 575, NameEn = "Levante GT Hybrid", NameAr = "ليفانتي جي تي هايبرد", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 576, Code = 576, NameEn = "Ghibli Modena", NameAr = "جيبلي مودينا", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 577, Code = 577, NameEn = "Quattroporte GT", NameAr = "كواتروبورتيه جي تي", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 578, Code = 578, NameEn = "Ghibli Modena S", NameAr = "جيبلي مودينا اس", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 579, Code = 579, NameEn = "Levante Modena S", NameAr = "ليفانتي مودينا اس", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 580, Code = 580, NameEn = "Quattroporte Modena", NameAr = "كواتروبورتيه مودينا", VehicleMakerId = 78, IsActive = true },
                    new VehicleModel { Id = 581, Code = 581, NameEn = "Levante Trofeo", NameAr = "ليفانتي تروفيو", VehicleMakerId = 78, IsActive = true },

                    new VehicleModel { Id = 582, Code = 582, NameEn = "Torres", NameAr = "توريس", VehicleMakerId = 79, IsActive = true },
                    new VehicleModel { Id = 583, Code = 583, NameEn = "Korando", NameAr = "كوراندو", VehicleMakerId = 79, IsActive = true },
                    new VehicleModel { Id = 584, Code = 584, NameEn = "Tivoli", NameAr = "تيفولي", VehicleMakerId = 79, IsActive = true },
                    new VehicleModel { Id = 585, Code = 585, NameEn = "Rexton", NameAr = "ريكستون", VehicleMakerId = 79, IsActive = true },
                    new VehicleModel { Id = 586, Code = 586, NameEn = "XLV", NameAr = "إكس إل ڤي", VehicleMakerId = 79, IsActive = true },
                    new VehicleModel { Id = 587, Code = 587, NameEn = "Actyon", NameAr = "أكتيون", VehicleMakerId = 79, IsActive = true },

                    new VehicleModel { Id = 588, Code = 588, NameEn = "D60", NameAr = "دي 60", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 589, Code = 589, NameEn = "D60 MAX", NameAr = "دي 60 ماكس", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 590, Code = 590, NameEn = "D90", NameAr = "دي 90", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 591, Code = 591, NameEn = "D90 PRO", NameAr = "دي 90 برو", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 592, Code = 592, NameEn = "D90 MAX", NameAr = "دي 90 ماكس", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 593, Code = 593, NameEn = "G50", NameAr = "جي 50", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 594, Code = 594, NameEn = "G50 PLUS", NameAr = "جي 50 بلس", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 595, Code = 595, NameEn = "G90", NameAr = "جي 90", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 596, Code = 596, NameEn = "G70", NameAr = "جي 70", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 597, Code = 597, NameEn = "Tornado 60", NameAr = "تورنيدو 60", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 598, Code = 598, NameEn = "Tornado 70", NameAr = "تورنيدو 70", VehicleMakerId = 80, IsActive = true },
                    new VehicleModel { Id = 599, Code = 599, NameEn = "Tornado 90", NameAr = "تورنيدو 90", VehicleMakerId = 80, IsActive = true },

                    new VehicleModel { Id = 600, Code = 600, NameEn = "Tunland G7", NameAr = "تونلاند جي 7", VehicleMakerId = 82, IsActive = true },
                    new VehicleModel { Id = 601, Code = 601, NameEn = "Tunland Pickup V7 & V9", NameAr = "تونلاند بيك أب في 7 و في 9", VehicleMakerId = 82, IsActive = true },
                    new VehicleModel { Id = 602, Code = 602, NameEn = "Tunland G7 Single Row", NameAr = "تونلاند جي 7 صف واحد", VehicleMakerId = 82, IsActive = true },

                    new VehicleModel { Id = 603, Code = 603, NameEn = "DB12 S", NameAr = "دي بي 12 اس", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 604, Code = 604, NameEn = "DB12 Coupe", NameAr = "دي بي 12 كوبيه", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 605, Code = 605, NameEn = "DB12 Volante", NameAr = "دي بي 12 فولانتي", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 606, Code = 606, NameEn = "DB12 Goldfinger", NameAr = "دي بي 12 جولدفينجر", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 607, Code = 607, NameEn = "Valhalla", NameAr = "فالهالا", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 608, Code = 608, NameEn = "Vantage S", NameAr = "فانتاج اس", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 609, Code = 609, NameEn = "Vantage", NameAr = "فانتاج", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 610, Code = 610, NameEn = "Vantage Roadster", NameAr = "فانتاج رودستر", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 611, Code = 611, NameEn = "DBX707", NameAr = "دي بي اكس 707", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 612, Code = 612, NameEn = "DBX S", NameAr = "دي بي اكس اس", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 613, Code = 613, NameEn = "Vanquish", NameAr = "فانكويش", VehicleMakerId = 83, IsActive = true },
                    new VehicleModel { Id = 614, Code = 614, NameEn = "Vanquish Volante", NameAr = "فانكويش فولانتي", VehicleMakerId = 83, IsActive = true },

                    new VehicleModel { Id = 615, Code = 615, NameEn = "Tata Xenon Single Cab", NameAr = "تاتا زينون غمارة", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 616, Code = 616, NameEn = "Tata Xenon Double Cab", NameAr = "تاتا زينون غمارتين", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 617, Code = 617, NameEn = "1", NameAr = "1", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 618, Code = 618, NameEn = "X", NameAr = "إكس", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 619, Code = 619, NameEn = "7X", NameAr = "7 إكس", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 620, Code = 620, NameEn = "3", NameAr = "3", VehicleMakerId = 93, IsActive = true },
                   //new VehicleModel { Id = 621, Code = 621, NameEn = "X", NameAr = "إكس", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 622, Code = 622, NameEn = "Y", NameAr = "واي", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 623, Code = 623, NameEn = "S", NameAr = "إس", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 624, Code = 624, NameEn = "Cybertruck", NameAr = "سايبرترك", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 625, Code = 625, NameEn = "Roadster", NameAr = "رودستر", VehicleMakerId = 93, IsActive = true },
                    new VehicleModel { Id = 626, Code = 626, NameEn = "We Robot", NameAr = "وي روبوت", VehicleMakerId = 93, IsActive = true },

                    new VehicleModel { Id = 627, Code = 627, NameEn = "XC90", NameAr = "إكس سي 90", VehicleMakerId = 85, IsActive = true },
                    new VehicleModel { Id = 628, Code = 628, NameEn = "XC60", NameAr = "إكس سي 60", VehicleMakerId = 85, IsActive = true },
                    new VehicleModel { Id = 629, Code = 629, NameEn = "EX40", NameAr = "إي إكس 40", VehicleMakerId = 85, IsActive = true },
                    new VehicleModel { Id = 630, Code = 630, NameEn = "EC40", NameAr = "إي سي 40", VehicleMakerId = 85, IsActive = true },

                    new VehicleModel { Id = 631, Code = 631, NameEn = "Emeya", NameAr = "إيميا", VehicleMakerId = 86, IsActive = true },
                    new VehicleModel { Id = 632, Code = 632, NameEn = "Emira", NameAr = "إيميرا", VehicleMakerId = 86, IsActive = true },
                    new VehicleModel { Id = 633, Code = 633, NameEn = "Eletre", NameAr = "إليتري", VehicleMakerId = 86, IsActive = true },
                    new VehicleModel { Id = 634, Code = 634, NameEn = "Heritage", NameAr = "هيريتج", VehicleMakerId = 86, IsActive = true },

                    new VehicleModel { Id = 635, Code = 635, NameEn = "JS6", NameAr = "جي إس 6", VehicleMakerId = 88, IsActive = true },
                    new VehicleModel { Id = 636, Code = 636, NameEn = "JS4", NameAr = "جي إس 4", VehicleMakerId = 88, IsActive = true },
                    new VehicleModel { Id = 637, Code = 637, NameEn = "J7", NameAr = "جي 7", VehicleMakerId = 88, IsActive = true },
                    new VehicleModel { Id = 638, Code = 638, NameEn = "JS3", NameAr = "جي إس 3", VehicleMakerId = 88, IsActive = true },
                    new VehicleModel { Id = 639, Code = 639, NameEn = "E30X", NameAr = "إي 30 إكس", VehicleMakerId = 88, IsActive = true },

                    new VehicleModel { Id = 640, Code = 640, NameEn = "SUV EV", NameAr = "إس يو في كهربائي", VehicleMakerId = 90, IsActive = true },
                    new VehicleModel { Id = 641, Code = 641, NameEn = "Pickup EV", NameAr = "بيك اب كهربائي", VehicleMakerId = 90, IsActive = true },

                    new VehicleModel { Id = 642, Code = 642, NameEn = "T300", NameAr = "تي 300", VehicleMakerId = 91, IsActive = true },
                    new VehicleModel { Id = 643, Code = 643, NameEn = "T700", NameAr = "تي 700", VehicleMakerId = 91, IsActive = true },
                    new VehicleModel { Id = 644, Code = 644, NameEn = "T700 L", NameAr = "تي 700 إل", VehicleMakerId = 91, IsActive = true },
                    new VehicleModel { Id = 645, Code = 645, NameEn = "E200", NameAr = "إي 200", VehicleMakerId = 91, IsActive = true },

                    new VehicleModel { Id = 646, Code = 646, NameEn = "1", NameAr = "1", VehicleMakerId = 87, IsActive = true },
                    new VehicleModel { Id = 647, Code = 647, NameEn = "X", NameAr = "إكس", VehicleMakerId = 87, IsActive = true },
                    new VehicleModel { Id = 648, Code = 648, NameEn = "7X", NameAr = "7 إكس", VehicleMakerId = 87, IsActive = true },

                    new VehicleModel { Id = 649, Code = 649, NameEn = "ROX 01", NameAr = "روكس 01", VehicleMakerId = 89, IsActive = true },
                    new VehicleModel { Id = 650, Code = 650, NameEn = "ADAMAS", NameAr = "أداماس", VehicleMakerId = 89, IsActive = true },

                    new VehicleModel { Id = 651, Code = 651, NameEn = "S06", NameAr = "إس 06", VehicleMakerId = 92, IsActive = true },
                    new VehicleModel { Id = 652, Code = 652, NameEn = "S07", NameAr = "إس 07", VehicleMakerId = 92, IsActive = true },
                    new VehicleModel { Id = 653, Code = 653, NameEn = "S09", NameAr = "إس 09", VehicleMakerId = 92, IsActive = true },
                    new VehicleModel { Id = 654, Code = 654, NameEn = "S08", NameAr = "إس 08", VehicleMakerId = 92, IsActive = true },

                    new VehicleModel { Id = 655, Code = 655, NameEn = "V27", NameAr = "في 27", VehicleMakerId = 81, IsActive = true },
                    new VehicleModel { Id = 656, Code = 656, NameEn = "O3T", NameAr = "أو 3 تي", VehicleMakerId = 81, IsActive = true },


                    new VehicleModel { Id = 657, Code = 657, NameEn = "Wrangler", NameAr = "رانجلر", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 658, Code = 658, NameEn = "Wrangler 85", NameAr = "رانجلر 85", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 659, Code = 659, NameEn = "Wrangler Rock Slide", NameAr = "رانجلر روك سلايد", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 660, Code = 660, NameEn = "Wrangler Moab 392", NameAr = "رانجلر مواب 392", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 661, Code = 661, NameEn = "Wrangler White Cap", NameAr = "رانجلر وايت كاب", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 662, Code = 662, NameEn = "Wrangler Willys 392", NameAr = "رانجلر ويليز 392", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 663, Code = 663, NameEn = "Grand Cherokee", NameAr = "جراند شيروكي", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 664, Code = 664, NameEn = "Gladiator", NameAr = "جلاديتور", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 665, Code = 665, NameEn = "Grand Wagoneer", NameAr = "جراند واجونير", VehicleMakerId = 94, IsActive = true },
                    new VehicleModel { Id = 666, Code = 666, NameEn = "Commander", NameAr = "كوماندر", VehicleMakerId = 94, IsActive = true },

                    new VehicleModel { Id = 667, Code = 667, NameEn = "300", NameAr = "300", VehicleMakerId = 95, IsActive = true },

                    new VehicleModel { Id = 668, Code = 668, NameEn = "2500", NameAr = "2500", VehicleMakerId = 96, IsActive = true },
                    new VehicleModel { Id = 669, Code = 669, NameEn = "1500 Laramie", NameAr = "1500 لارامي", VehicleMakerId = 96, IsActive = true },
                    new VehicleModel { Id = 670, Code = 670, NameEn = "1500 Rebel", NameAr = "1500 ريبيل", VehicleMakerId = 96, IsActive = true },
                    new VehicleModel { Id = 671, Code = 671, NameEn = "1500 Limited", NameAr = "1500 ليميتد", VehicleMakerId = 96, IsActive = true },
                    new VehicleModel { Id = 672, Code = 672, NameEn = "1500 Tungsten", NameAr = "1500 تنجستين", VehicleMakerId = 96, IsActive = true },
                    new VehicleModel { Id = 673, Code = 673, NameEn = "1500 RHO", NameAr = "1500 آر إتش أو", VehicleMakerId = 96, IsActive = true },

                    new VehicleModel { Id = 674, Code = 674, NameEn = "Challenger", NameAr = "تشانجر", VehicleMakerId = 97, IsActive = true },
                    new VehicleModel { Id = 675, Code = 675, NameEn = "Charger", NameAr = "تشارجر", VehicleMakerId = 97, IsActive = true },
                    new VehicleModel { Id = 676, Code = 676, NameEn = "Durango", NameAr = "دورانجو", VehicleMakerId = 97, IsActive = true },

                    new VehicleModel { Id = 677, Code = 677, NameEn = "Kona", NameAr = "كونا", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 678, Code = 678, NameEn = "Venue", NameAr = "فينيو", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 679, Code = 679, NameEn = "Palisade", NameAr = "باليسايد", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 680, Code = 680, NameEn = "Accent", NameAr = "اكسنت", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 681, Code = 681, NameEn = "Azera", NameAr = "أزيرا", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 682, Code = 682, NameEn = "Elantra", NameAr = "إلنترا", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 683, Code = 683, NameEn = "Santa Fe", NameAr = "سنتافي", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 684, Code = 684, NameEn = "Sonata", NameAr = "سوناتا", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 685, Code = 685, NameEn = "Tucson", NameAr = "توسان", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 686, Code = 686, NameEn = "Veloster", NameAr = "فيلوستر", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 687, Code = 687, NameEn = "Creta", NameAr = "كريتا", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 688, Code = 688, NameEn = "Grand Creta", NameAr = "كريتا جراند", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 689, Code = 689, NameEn = "Grand i10", NameAr = "جراند i10", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 690, Code = 690, NameEn = "Stargazer", NameAr = "ستارجيزر", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 691, Code = 691, NameEn = "Ioniq 5", NameAr = "ايونيك 5", VehicleMakerId = 7, IsActive = true },
                    new VehicleModel { Id = 692, Code = 692, NameEn = "Ioniq 6", NameAr = "ايونيك 6", VehicleMakerId = 7, IsActive = true }

                //new VehicleModel { Id = 693, Code = 693, NameEn = "Kona", NameAr = "كونا", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 694, Code = 694, NameEn = "Venue", NameAr = "فينيو", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 695, Code = 695, NameEn = "Palisade", NameAr = "باليسايد", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 696, Code = 696, NameEn = "Accent", NameAr = "اكسنت", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 697, Code = 697, NameEn = "Azera", NameAr = "أزيرا", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 698, Code = 698, NameEn = "Elantra", NameAr = "إلنترا", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 699, Code = 699, NameEn = "Santa Fe", NameAr = "سنتافي", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 700, Code = 700, NameEn = "Sonata", NameAr = "سوناتا", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 701, Code = 701, NameEn = "Tucson", NameAr = "توسان", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 702, Code = 702, NameEn = "Veloster", NameAr = "فيلوستر", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 703, Code = 703, NameEn = "Creta", NameAr = "كريتا", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 704, Code = 704, NameEn = "Grand Creta", NameAr = "كريتا جراند", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 705, Code = 705, NameEn = "Grand i10", NameAr = "جراند i10", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 706, Code = 706, NameEn = "Stargazer", NameAr = "ستارجيزر", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 707, Code = 707, NameEn = "Ioniq 5", NameAr = "ايونيك 5", VehicleMakerId = 19, IsActive = true },
                //new VehicleModel { Id = 708, Code = 708, NameEn = "Ioniq 6", NameAr = "ايونيك 6", VehicleMakerId = 19, IsActive = true }

                );

            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 709, Code = 709, NameEn = "G90", NameAr = "جي 90", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 710, Code = 710, NameEn = "G80", NameAr = "جي 80", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 711, Code = 711, NameEn = "G70", NameAr = "جي 70", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 712, Code = 712, NameEn = "GV80", NameAr = "جي في 80", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 713, Code = 713, NameEn = "GV70", NameAr = "جي في 70", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 714, Code = 714, NameEn = "GV60", NameAr = "جي في 60", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 715, Code = 715, NameEn = "G80 EV", NameAr = "جي 80 كهربائي", VehicleMakerId = 8, IsActive = true });
            builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 716, Code = 716, NameEn = "G70 EV", NameAr = "جي 70 كهربائي", VehicleMakerId = 8, IsActive = true });

            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 717, Code = 717, NameEn = "G90", NameAr = "جي 90", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 718, Code = 718, NameEn = "G80", NameAr = "جي 80", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 719, Code = 719, NameEn = "G70", NameAr = "جي 70", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 720, Code = 720, NameEn = "GV80", NameAr = "جي في 80", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 721, Code = 721, NameEn = "GV70", NameAr = "جي في 70", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 722, Code = 722, NameEn = "GV60", NameAr = "جي في 60", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 723, Code = 723, NameEn = "G80 EV", NameAr = "جي 80 كهربائي", VehicleMakerId = 20, IsActive = true });
            //builder.Entity<VehicleModel>().HasData(new VehicleModel { Id = 724, Code = 724, NameEn = "G70 EV", NameAr = "جي 70 كهربائي", VehicleMakerId = 20, IsActive = true });

            builder.Entity<VehicleModel>().HasData(
                    //new VehicleModel { Id = 725, Code = 725, NameEn = "Corvette", NameAr = "كورفيت", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 726, Code = 726, NameEn = "Silverado LD", NameAr = "سيلفرادو LD", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 727, Code = 727, NameEn = "Suburban", NameAr = "سوبربان", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 728, Code = 728, NameEn = "Tahoe", NameAr = "تاهو", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 729, Code = 729, NameEn = "Traverse", NameAr = "ترافيرس", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 730, Code = 730, NameEn = "Captiva EV", NameAr = "كابتيفا الكهربائية", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 731, Code = 731, NameEn = "Groove", NameAr = "جرووف", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 732, Code = 732, NameEn = "Captiva PHEV", NameAr = "كابتيفا", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 733, Code = 733, NameEn = "Silverado HD", NameAr = "سيلفرادو HD", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 734, Code = 734, NameEn = "Equinox EV", NameAr = "إكوينوكس EV", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 735, Code = 735, NameEn = "Spark EUV", NameAr = "سبارك EUV", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 736, Code = 736, NameEn = "Corvette Z06", NameAr = "كورفيت", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 737, Code = 737, NameEn = "Corvette ZR1", NameAr = "كورفيت", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 738, Code = 738, NameEn = "Corvette E-Ray", NameAr = "كورفيت", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 739, Code = 739, NameEn = "Captiva", NameAr = "كابتيفا", VehicleMakerId = 34, IsActive = true },
                    //new VehicleModel { Id = 740, Code = 740, NameEn = "Cruze", NameAr = "كروز", VehicleMakerId = 34, IsActive = true },

                    new VehicleModel { Id = 741, Code = 741, NameEn = "Acadia", NameAr = "أكاديا", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 742, Code = 742, NameEn = "Acadia AT4X", NameAr = "أكاديا AT4X", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 743, Code = 743, NameEn = "Acadia Denali", NameAr = "أكاديا دينالي", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 744, Code = 744, NameEn = "Terrain", NameAr = "تيرين", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 745, Code = 745, NameEn = "Terrain AT4X", NameAr = "تيرين AT4X", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 746, Code = 746, NameEn = "Terrain Denali", NameAr = "تيرين دينالي", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 747, Code = 747, NameEn = "Yukon", NameAr = "يوكن", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 748, Code = 748, NameEn = "Yukon XL", NameAr = "يوكن XL", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 749, Code = 749, NameEn = "Yukon AT4X", NameAr = "يوكن AT4X", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 750, Code = 750, NameEn = "Yukon AT4 Ultimate", NameAr = "يوكن AT4 ألتيميت", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 751, Code = 751, NameEn = "Yukon Denali", NameAr = "يوكن دينالي", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 752, Code = 752, NameEn = "Sierra LD", NameAr = "سييرا LD", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 753, Code = 753, NameEn = "Sierra HD", NameAr = "سييرا HD", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 754, Code = 754, NameEn = "Sierra AT4X", NameAr = "سييرا AT4X", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 755, Code = 755, NameEn = "Sierra Denali LD", NameAr = "سييرا دينالي LD", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 756, Code = 756, NameEn = "Sierra Denali HD", NameAr = "سييرا دينالي HD", VehicleMakerId = 35, IsActive = true },
                    new VehicleModel { Id = 757, Code = 757, NameEn = "Canyon AT4X", NameAr = "كانيون AT4X", VehicleMakerId = 35, IsActive = true },

                    new VehicleModel { Id = 758, Code = 758, NameEn = "XT4", NameAr = "إكس تي 4", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 759, Code = 759, NameEn = "LYRIQ", NameAr = "ليريك", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 760, Code = 760, NameEn = "XT6", NameAr = "إكس تي 6", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 761, Code = 761, NameEn = "XT5", NameAr = "إكس تي 5", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 762, Code = 762, NameEn = "Escalade", NameAr = "إسكاليد", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 763, Code = 763, NameEn = "Escalade V", NameAr = "إسكاليد V", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 764, Code = 764, NameEn = "Escalade IQ", NameAr = "إسكاليد آي كيو", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 765, Code = 765, NameEn = "Escalade IQL", NameAr = "إسكاليد آي كيو إل", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 766, Code = 766, NameEn = "CT5", NameAr = "سي تي 5", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 767, Code = 767, NameEn = "CT5-V", NameAr = "سي تي 5 V", VehicleMakerId = 36, IsActive = true },
                    new VehicleModel { Id = 768, Code = 768, NameEn = "CT5-V Blackwing", NameAr = "سي تي 5 في بلاك وينق", VehicleMakerId = 36, IsActive = true },

                    //new VehicleModel { Id = 769, Code = 769, NameEn = "RX5", NameAr = "آر إكس 5", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 770, Code = 770, NameEn = "ZS", NameAr = "زد إس", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 771, Code = 771, NameEn = "RX8", NameAr = "آر إكس 8", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 772, Code = 772, NameEn = "HS", NameAr = "إتش إس", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 773, Code = 773, NameEn = "MG3", NameAr = "إم جي 3", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 774, Code = 774, NameEn = "MG5", NameAr = "إم جي 5", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 775, Code = 775, NameEn = "MG7", NameAr = "إم جي 7", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 776, Code = 776, NameEn = "GT", NameAr = "جي تي", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 777, Code = 777, NameEn = "ONE", NameAr = "ون", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 778, Code = 778, NameEn = "WHALE", NameAr = "ويل", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 779, Code = 779, NameEn = "MG4", NameAr = "إم جي 4", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 780, Code = 780, NameEn = "RX9", NameAr = "آر إكس 9", VehicleMakerId = 57, IsActive = true },
                    //new VehicleModel { Id = 781, Code = 781, NameEn = "Cyberster", NameAr = "سايبرستر", VehicleMakerId = 57, IsActive = true },

                    new VehicleModel { Id = 782, Code = 782, NameEn = "Expedition", NameAr = "اكسبيديشن", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 783, Code = 783, NameEn = "Explorer", NameAr = "اكسبلورر", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 784, Code = 784, NameEn = "Mustang", NameAr = "موستانج", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 785, Code = 785, NameEn = "Ranger", NameAr = "رنجر", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 786, Code = 786, NameEn = "Taurus", NameAr = "توروس", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 787, Code = 787, NameEn = "F-150", NameAr = "اف 150", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 788, Code = 788, NameEn = "F-150 Raptor", NameAr = "اف 150 رابتور", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 789, Code = 789, NameEn = "Bronco", NameAr = "برونكو", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 790, Code = 790, NameEn = "Territory", NameAr = "تيريتوري", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 791, Code = 791, NameEn = "Everest", NameAr = "ايفرست", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 792, Code = 792, NameEn = "Bronco Raptor", NameAr = "برونكو رابتر", VehicleMakerId = 75, IsActive = true },
                    new VehicleModel { Id = 793, Code = 793, NameEn = "Ranger Raptor", NameAr = "رنجر رابتر", VehicleMakerId = 75, IsActive = true },

                    new VehicleModel { Id = 794, Code = 794, NameEn = "Corsair", NameAr = "كورسير", VehicleMakerId = 76, IsActive = true },
                    new VehicleModel { Id = 795, Code = 795, NameEn = "Nautilus", NameAr = "نوتيلوس", VehicleMakerId = 76, IsActive = true },
                    new VehicleModel { Id = 796, Code = 796, NameEn = "Aviator", NameAr = "أفياتور", VehicleMakerId = 76, IsActive = true },
                    new VehicleModel { Id = 797, Code = 797, NameEn = "Navigator", NameAr = "نافيجيتور", VehicleMakerId = 76, IsActive = true }
);

            #endregion


            #endregion
        }

        private static void SeedPersonalLoansProduct(ModelBuilder builder)
        {
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 1, Code = 1, NameEn = "Renovation and Home Improvements", NameAr = "ترميم المنزل", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 2, Code = 2, NameEn = "Automobiles Financing", NameAr = "شراء سيارة جديدة", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 3, Code = 3, NameEn = "Furniture and Consumer Durable Goods", NameAr = "شراء اثاث وسلع معمرة", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 4, Code = 4, NameEn = "Educational Finance", NameAr = "تمويل تعليمي", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 5, Code = 5, NameEn = "Health Care Finance", NameAr = "رعاية صحية", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 6, Code = 6, NameEn = "Travel and Tourism Finance", NameAr = "سفر وسياحة", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 7, Code = 7, NameEn = "Down Payment for Mortgage", NameAr = "دفعة مقدمة للتمويل العقاري", IsActive = true });
            //builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 8, Code = 8, NameEn = "Education Loan", NameAr = "قرض تعليمي", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 9, Code = 9, NameEn = "Balance Transfer Account", NameAr = "نقل / توحيد الالتزامات", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 10, Code = 10, NameEn = "Rescheduling - salary decrease", NameAr = "اعادة جدولة بسبب انخفاض الراتب", IsActive = true });
            builder.Entity<PersonalLoansProduct>().HasData(new PersonalLoansProduct { Id = 999, Code = 999, NameEn = "Other", NameAr = "أخرى", IsActive = true });

        }

        private static void SeedCountries(ModelBuilder builder)
        {
            builder.Entity<Country>().HasData(
    //new Country { Id = 1, NameEn = "Afghanistan", NameAr = "أفغانستان", Nationalities = "Afghan", iso_alpha2_code = "AF", IsActive = true },
    //new Country { Id = 2, NameEn = "Albania", NameAr = "ألبانيا", Nationalities = "Albanian", iso_alpha2_code = "AL", IsActive = true },
    //new Country { Id = 3, NameEn = "Algeria", NameAr = "الجزائر", Nationalities = "Algerian", iso_alpha2_code = "DZ", IsActive = true },
    //new Country { Id = 4, NameEn = "American Samoa", NameAr = "ساموا الأمريكية", Nationalities = "American Samoan", iso_alpha2_code = "AS", IsActive = true },
    //new Country { Id = 5, NameEn = "Andorra", NameAr = "أندورا", Nationalities = "Andorran", iso_alpha2_code = "AD", IsActive = true },
    //new Country { Id = 6, NameEn = "Angola", NameAr = "أنغولا", Nationalities = "Angolan", iso_alpha2_code = "AO", IsActive = true },
    //new Country { Id = 7, NameEn = "Anguilla", NameAr = "أنغويلا", Nationalities = "Anguillan", iso_alpha2_code = "AI", IsActive = true },
    //new Country { Id = 8, NameEn = "Antarctica", NameAr = "القارة القطبية الجنوبية", Nationalities = "Antarctic", iso_alpha2_code = "AQ", IsActive = true },
    //new Country { Id = 9, NameEn = "Antigua and Barbuda", NameAr = "أنتيغوا وبربودا", Nationalities = "of Antigua and Barbuda", iso_alpha2_code = "AG", IsActive = true },
    //new Country { Id = 10, NameEn = "Argentina", NameAr = "الأرجنتين", Nationalities = "Argentine", iso_alpha2_code = "AR", IsActive = true },
    //new Country { Id = 11, NameEn = "Armenia", NameAr = "أرمينيا", Nationalities = "Armenian", iso_alpha2_code = "AM", IsActive = true },
    //new Country { Id = 12, NameEn = "Aruba", NameAr = "أروبا", Nationalities = "Aruban", iso_alpha2_code = "AW", IsActive = true },
    //new Country { Id = 13, NameEn = "Australia", NameAr = "أستراليا", Nationalities = "Australian", iso_alpha2_code = "AU", IsActive = true },
    //new Country { Id = 14, NameEn = "Austria", NameAr = "النمسا", Nationalities = "Austrian", iso_alpha2_code = "AT", IsActive = true },
    //new Country { Id = 15, NameEn = "Azerbaijan", NameAr = "أذربيجان", Nationalities = "Azerbaijani", iso_alpha2_code = "AZ", IsActive = true },
    //new Country { Id = 16, NameEn = "Bahamas", NameAr = "الباهاما", Nationalities = "Bahamian", iso_alpha2_code = "BS", IsActive = true },
    //new Country { Id = 17, NameEn = "Bahrain", NameAr = "البحرين", Nationalities = "Bahraini", iso_alpha2_code = "BH", IsActive = true },
    //new Country { Id = 18, NameEn = "Bangladesh", NameAr = "بنغلاديش", Nationalities = "Bangladeshi", iso_alpha2_code = "BD", IsActive = true },
    //new Country { Id = 19, NameEn = "Barbados", NameAr = "بربادوس", Nationalities = "Barbadian", iso_alpha2_code = "BB", IsActive = true },
    //new Country { Id = 20, NameEn = "Belarus", NameAr = "بيلاروس", Nationalities = "Belarusian", iso_alpha2_code = "BY", IsActive = true },
    //new Country { Id = 21, NameEn = "Belgium", NameAr = "بلجيكا", Nationalities = "Belgian", iso_alpha2_code = "BE", IsActive = true },
    //new Country { Id = 22, NameEn = "Belize", NameAr = "بليز", Nationalities = "Belizean", iso_alpha2_code = "BZ", IsActive = true },
    //new Country { Id = 23, NameEn = "Benin", NameAr = "بنين", Nationalities = "Beninese", iso_alpha2_code = "BJ", IsActive = true },
    //new Country { Id = 24, NameEn = "Bermuda", NameAr = "برمودا", Nationalities = "Bermudian", iso_alpha2_code = "BM", IsActive = true },
    //new Country { Id = 25, NameEn = "Bhutan", NameAr = "بوتان", Nationalities = "Bhutanese", iso_alpha2_code = "BT", IsActive = true },
    //new Country { Id = 26, NameEn = "Bolivia", NameAr = "بوليفيا", Nationalities = "Bolivian", iso_alpha2_code = "BO", IsActive = true },
    //new Country { Id = 251, NameEn = "Bonaire, Sint Eustatius and Saba", NameAr = "بونير وسانت أوستاتيوس وسابا", Nationalities = "Dutch (Bonaire, Sint Eustatius and Saba)", iso_alpha2_code = "BQ", IsActive = true },
    //new Country { Id = 27, NameEn = "Bosnia and Herzegovina", NameAr = "البوسنة والهرسك", Nationalities = "of Bosnia and Herzegovina", iso_alpha2_code = "BA", IsActive = true },
    //new Country { Id = 28, NameEn = "Botswana", NameAr = "بوتسوانا", Nationalities = "Botswanan", iso_alpha2_code = "BW", IsActive = true },
    //new Country { Id = 29, NameEn = "Bouvet Island", NameAr = "جزيرة بوفيه", Nationalities = "of Bouvet Island", iso_alpha2_code = "BV", IsActive = true },
    //new Country { Id = 30, NameEn = "Brazil", NameAr = "البرازيل", Nationalities = "Brazilian", iso_alpha2_code = "BR", IsActive = true },
    //new Country { Id = 31, NameEn = "British Indian Ocean Territory", NameAr = "إقليم المحيط الهندي البريطاني", Nationalities = "of the British Indian Ocean Territory", iso_alpha2_code = "IO", IsActive = true },
    //new Country { Id = 32, NameEn = "Brunei Darussalam", NameAr = "بروناي دار السلام", Nationalities = "Bruneian", iso_alpha2_code = "BN", IsActive = true },
    //new Country { Id = 33, NameEn = "Bulgaria", NameAr = "بلغاريا", Nationalities = "Bulgarian", iso_alpha2_code = "BG", IsActive = true },
    //new Country { Id = 34, NameEn = "Burkina Faso", NameAr = "بوركينا فاسو", Nationalities = "Burkinabe", iso_alpha2_code = "BF", IsActive = true },
    //new Country { Id = 256, NameEn = "Burma", NameAr = "بورما", Nationalities = "Burmese", iso_alpha2_code = "BU", IsActive = true },
    //new Country { Id = 35, NameEn = "Burundi", NameAr = "بوروندي", Nationalities = "Burundian", iso_alpha2_code = "BI", IsActive = true },
    //new Country { Id = 36, NameEn = "Cambodia", NameAr = "كمبوديا", Nationalities = "Cambodian", iso_alpha2_code = "KH", IsActive = true },
    //new Country { Id = 37, NameEn = "Cameroon", NameAr = "الكاميرون", Nationalities = "Cameroonian", iso_alpha2_code = "CM", IsActive = true },
    //new Country { Id = 38, NameEn = "Canada", NameAr = "كندا", Nationalities = "Canadian", iso_alpha2_code = "CA", IsActive = true },
    //new Country { Id = 39, NameEn = "Cape Verde", NameAr = "الرأس الأخضر", Nationalities = "Cape Verdean", iso_alpha2_code = "CV", IsActive = true },
    //new Country { Id = 40, NameEn = "Cayman Islands", NameAr = "جزر كايمان", Nationalities = "Caymanian", iso_alpha2_code = "KY", IsActive = true },
    //new Country { Id = 41, NameEn = "Central African Republic", NameAr = "جمهورية أفريقيا الوسطى", Nationalities = "Central African", iso_alpha2_code = "CF", IsActive = true },
    //new Country { Id = 42, NameEn = "Chad", NameAr = "تشاد", Nationalities = "Chadian", iso_alpha2_code = "TD", IsActive = true },
    //new Country { Id = 43, NameEn = "Chile", NameAr = "تشيلي", Nationalities = "Chilean", iso_alpha2_code = "CL", IsActive = true },
    //new Country { Id = 44, NameEn = "China", NameAr = "الصين", Nationalities = "Chinese", iso_alpha2_code = "CN", IsActive = true },
    //new Country { Id = 45, NameEn = "Christmas Island", NameAr = "جزيرة الكريسماس", Nationalities = "of Christmas Island", iso_alpha2_code = "CX", IsActive = true },
    //new Country { Id = 46, NameEn = "Cocos (Keeling) Islands", NameAr = "جزر كوكوس (كيلينغ)", Nationalities = "of the Cocos (Keeling) Islands", iso_alpha2_code = "CC", IsActive = true },
    //new Country { Id = 47, NameEn = "Colombia", NameAr = "كولومبيا", Nationalities = "Colombian", iso_alpha2_code = "CO", IsActive = true },
    //new Country { Id = 48, NameEn = "Comoros", NameAr = "جزر القمر", Nationalities = "Comorian", iso_alpha2_code = "KM", IsActive = true },
    //new Country { Id = 49, NameEn = "Congo", NameAr = "الكونغو", Nationalities = "Congolese", iso_alpha2_code = "CG", IsActive = true },
    //new Country { Id = 247, NameEn = "Congo (the Democratic Republic of the)", NameAr = "جمهورية الكونغو الديمقراطية", Nationalities = "Congolese", iso_alpha2_code = "CD", IsActive = true },
    //new Country { Id = 50, NameEn = "Cook Islands", NameAr = "جزر كوك", Nationalities = "of the Cook Islands", iso_alpha2_code = "CK", IsActive = true },
    //new Country { Id = 51, NameEn = "Costa Rica", NameAr = "كوستاريكا", Nationalities = "Costa Rican", iso_alpha2_code = "CR", IsActive = true },
    //new Country { Id = 52, NameEn = "Cote d'Ivoire", NameAr = "كوت ديفوار", Nationalities = "Ivorian", iso_alpha2_code = "CI", IsActive = true },
    //new Country { Id = 53, NameEn = "Croatia", NameAr = "كرواتيا", Nationalities = "Croatian", iso_alpha2_code = "HR", IsActive = true },
    //new Country { Id = 54, NameEn = "Cuba", NameAr = "كوبا", Nationalities = "Cuban", iso_alpha2_code = "CU", IsActive = true },
    //new Country { Id = 252, NameEn = "Curaçao", NameAr = "كوراساو", Nationalities = "Dutch (Curaçao)", iso_alpha2_code = "CW", IsActive = true },
    //new Country { Id = 55, NameEn = "Cyprus", NameAr = "قبرص", Nationalities = "Cypriot", iso_alpha2_code = "CY", IsActive = true },
    //new Country { Id = 56, NameEn = "Czech Republic", NameAr = "جمهورية التشيك", Nationalities = "Czech", iso_alpha2_code = "CZ", IsActive = true },
    //new Country { Id = 57, NameEn = "Denmark", NameAr = "الدنمارك", Nationalities = "Danish", iso_alpha2_code = "DK", IsActive = true },
    //new Country { Id = 58, NameEn = "Djibouti", NameAr = "جيبوتي", Nationalities = "of Djibouti", iso_alpha2_code = "DJ", IsActive = true },
    //new Country { Id = 59, NameEn = "Dominica", NameAr = "دومينيكا", Nationalities = "of Dominica", iso_alpha2_code = "DM", IsActive = true },
    //new Country { Id = 60, NameEn = "Dominican Republic", NameAr = "جمهورية الدومينيكان", Nationalities = "Dominican", iso_alpha2_code = "DO", IsActive = true },
    //new Country { Id = 62, NameEn = "Ecuador", NameAr = "الإكوادور", Nationalities = "Ecuadorian", iso_alpha2_code = "EC", IsActive = true },
    //new Country { Id = 63, NameEn = "Egypt", NameAr = "مصر", Nationalities = "Egyptian", iso_alpha2_code = "EG", IsActive = true },
    //new Country { Id = 64, NameEn = "El Salvador", NameAr = "السلفادور", Nationalities = "Salvadorian", iso_alpha2_code = "SV", IsActive = true },
    //new Country { Id = 65, NameEn = "Equatorial Guinea", NameAr = "غينيا الاستوائية", Nationalities = "of Equatorial Guinea", iso_alpha2_code = "GQ", IsActive = true },
    //new Country { Id = 66, NameEn = "Eritrea", NameAr = "إريتريا", Nationalities = "Eritrean", iso_alpha2_code = "ER", IsActive = true },
    //new Country { Id = 67, NameEn = "Estonia", NameAr = "إستونيا", Nationalities = "Estonian", iso_alpha2_code = "EE", IsActive = true },
    //new Country { Id = 202, NameEn = "Eswatini", NameAr = "إسواتيني", Nationalities = "Swazi", iso_alpha2_code = "SZ", IsActive = true },
    //new Country { Id = 68, NameEn = "Ethiopia", NameAr = "إثيوبيا", Nationalities = "Ethiopian", iso_alpha2_code = "ET", IsActive = true },
    //new Country { Id = 69, NameEn = "Falkland Islands (Malvinas)", NameAr = "جزر فوكلاند (مالفيناس)", Nationalities = "of the Falkland Islands", iso_alpha2_code = "FK", IsActive = true },
    //new Country { Id = 70, NameEn = "Faroe Islands", NameAr = "جزر فارو", Nationalities = "Faeroese", iso_alpha2_code = "FO", IsActive = true },
    //new Country { Id = 71, NameEn = "Fiji", NameAr = "فيجي", Nationalities = "of Fiji", iso_alpha2_code = "FJ", IsActive = true },
    //new Country { Id = 72, NameEn = "Finland", NameAr = "فنلندا", Nationalities = "Finnish", iso_alpha2_code = "FI", IsActive = true },
    //new Country { Id = 73, NameEn = "France", NameAr = "فرنسا", Nationalities = "French", iso_alpha2_code = "FR", IsActive = true },
    //new Country { Id = 74, NameEn = "France, Metropolitan", NameAr = "فرنسا متروبوليتان", Nationalities = "French - Metropolitan", iso_alpha2_code = "FX", IsActive = true },
    //new Country { Id = 75, NameEn = "French Guiana", NameAr = "غويانا الفرنسية", Nationalities = "Guianese", iso_alpha2_code = "GF", IsActive = true },
    //new Country { Id = 76, NameEn = "French Polynesia", NameAr = "بولينيزيا الفرنسية", Nationalities = "Polynesian", iso_alpha2_code = "PF", IsActive = true },
    //new Country { Id = 77, NameEn = "French Southern Territories", NameAr = "الأراضي الجنوبية الفرنسية", Nationalities = "of the French Southern and Antarctic Lands", iso_alpha2_code = "TF", IsActive = true },
    //new Country { Id = 78, NameEn = "Gabon", NameAr = "الغابون", Nationalities = "Gabonese", iso_alpha2_code = "GA", IsActive = true },
    //new Country { Id = 79, NameEn = "Gambia", NameAr = "غامبيا", Nationalities = "Gambian", iso_alpha2_code = "GM", IsActive = true },
    //new Country { Id = 80, NameEn = "Georgia", NameAr = "جورجيا", Nationalities = "Georgian", iso_alpha2_code = "GE", IsActive = true },
    //new Country { Id = 81, NameEn = "Germany", NameAr = "ألمانيا", Nationalities = "German", iso_alpha2_code = "DE", IsActive = true },
    //new Country { Id = 82, NameEn = "Ghana", NameAr = "غانا", Nationalities = "Ghanaian", iso_alpha2_code = "GH", IsActive = true },
    //new Country { Id = 83, NameEn = "Gibraltar", NameAr = "جبل طارق", Nationalities = "Gibraltarian", iso_alpha2_code = "GI", IsActive = true },
    //new Country { Id = 84, NameEn = "Greece", NameAr = "اليونان", Nationalities = "Greek", iso_alpha2_code = "GR", IsActive = true },
    //new Country { Id = 85, NameEn = "Greenland", NameAr = "غرينلاند", Nationalities = "Greenlandic", iso_alpha2_code = "GL", IsActive = true },
    //new Country { Id = 86, NameEn = "Grenada", NameAr = "غرينادا", Nationalities = "Grenadian", iso_alpha2_code = "GD", IsActive = true },
    //new Country { Id = 87, NameEn = "Guadeloupe", NameAr = "غوادلوب", Nationalities = "Guadeloupean", iso_alpha2_code = "GP", IsActive = true },
    //new Country { Id = 88, NameEn = "Guam", NameAr = "غوام", Nationalities = "Guamanian", iso_alpha2_code = "GU", IsActive = true },
    //new Country { Id = 89, NameEn = "Guatemala", NameAr = "غواتيمالا", Nationalities = "Guatemalan", iso_alpha2_code = "GT", IsActive = true },
    //new Country { Id = 253, NameEn = "Guernsey", NameAr = "غيرنزي", Nationalities = "British (Guernsey)", iso_alpha2_code = "GG", IsActive = true },
    //new Country { Id = 90, NameEn = "Guinea", NameAr = "غينيا", Nationalities = "Guinean", iso_alpha2_code = "GN", IsActive = true },
    //new Country { Id = 91, NameEn = "Guinea-bissau", NameAr = "غينيا بيساو", Nationalities = "of Guinea-Bissau", iso_alpha2_code = "GW", IsActive = true },
    //new Country { Id = 92, NameEn = "Guyana", NameAr = "غيانا", Nationalities = "Guyanese", iso_alpha2_code = "GY", IsActive = true },
    //new Country { Id = 93, NameEn = "Haiti", NameAr = "هايتي", Nationalities = "Haitian", iso_alpha2_code = "HT", IsActive = true },
    //new Country { Id = 94, NameEn = "Heard and McDonald Islands", NameAr = "جزيرة هيرد وجزر ماكدونالد", Nationalities = "of the Heard Island and McDonald Islands", iso_alpha2_code = "HM", IsActive = true },
    //new Country { Id = 228, NameEn = "Holy See", NameAr = "الكرسي الرسولي", Nationalities = "of the Holy See (of the Vatican)", iso_alpha2_code = "VA", IsActive = true },
    //new Country { Id = 95, NameEn = "Honduras", NameAr = "هندوراس", Nationalities = "Honduran", iso_alpha2_code = "HN", IsActive = true },
    //new Country { Id = 96, NameEn = "Hong Kong", NameAr = "هونغ كونغ", Nationalities = "Hong Kong Chinese", iso_alpha2_code = "HK", IsActive = true },
    //new Country { Id = 97, NameEn = "Hungary", NameAr = "هنغاريا", Nationalities = "Hungarian", iso_alpha2_code = "HU", IsActive = true },
    //new Country { Id = 98, NameEn = "Iceland", NameAr = "آيسلندا", Nationalities = "Icelandic", iso_alpha2_code = "IS", IsActive = true },
    //new Country { Id = 99, NameEn = "India", NameAr = "الهند", Nationalities = "Indian", iso_alpha2_code = "IN", IsActive = true },
    //new Country { Id = 100, NameEn = "Indonesia", NameAr = "إندونيسيا", Nationalities = "Indonesian", iso_alpha2_code = "ID", IsActive = true },
    //new Country { Id = 101, NameEn = "Iran (Islamic Republic of)", NameAr = "إيران (جمهورية إيران الإسلامية)", Nationalities = "Iranian", iso_alpha2_code = "IR", IsActive = true },
    //new Country { Id = 102, NameEn = "Iraq", NameAr = "العراق", Nationalities = "Iraqi", iso_alpha2_code = "IQ", IsActive = true },
    //new Country { Id = 103, NameEn = "Ireland", NameAr = "أيرلندا", Nationalities = "Irish", iso_alpha2_code = "IE", IsActive = true },
    //new Country { Id = 254, NameEn = "Isle of Man", NameAr = "جزيرة مان", Nationalities = "British (Isle of Man)", iso_alpha2_code = "IM", IsActive = true },
    //new Country { Id = 104, NameEn = "Israel", NameAr = "إسرائيل", Nationalities = "Israeli", iso_alpha2_code = "IL", IsActive = true },
    //new Country { Id = 105, NameEn = "Italy", NameAr = "إيطاليا", Nationalities = "Italian", iso_alpha2_code = "IT", IsActive = true },
    //new Country { Id = 106, NameEn = "Jamaica", NameAr = "جامايكا", Nationalities = "Jamaican", iso_alpha2_code = "JM", IsActive = true },
    //new Country { Id = 107, NameEn = "Japan", NameAr = "اليابان", Nationalities = "Japanese", iso_alpha2_code = "JP", IsActive = true },
    //new Country { Id = 255, NameEn = "Jersey", NameAr = "جيرسي", Nationalities = "British (Jersey)", iso_alpha2_code = "JE", IsActive = true },
    //new Country { Id = 108, NameEn = "Jordan", NameAr = "الأردن", Nationalities = "Jordanian", iso_alpha2_code = "JO", IsActive = true },
    //new Country { Id = 109, NameEn = "Kazakhstan", NameAr = "كازاخستان", Nationalities = "Kazakh", iso_alpha2_code = "KZ", IsActive = true },
    //new Country { Id = 110, NameEn = "Kenya", NameAr = "كينيا", Nationalities = "Kenyan", iso_alpha2_code = "KE", IsActive = true },
    //new Country { Id = 111, NameEn = "Kiribati", NameAr = "كيريباتي", Nationalities = "Kiribatian", iso_alpha2_code = "KI", IsActive = true },
    //new Country { Id = 258, NameEn = "Kosovo", NameAr = "كوسوفو", Nationalities = "Kosovar", iso_alpha2_code = "QO", IsActive = true },
    //new Country { Id = 114, NameEn = "Kuwait", NameAr = "الكويت", Nationalities = "Kuwaiti", iso_alpha2_code = "KW", IsActive = true },
    //new Country { Id = 115, NameEn = "Kyrgyzstan", NameAr = "قيرغيزستان", Nationalities = "Kyrgyz", iso_alpha2_code = "KG", IsActive = true },
    //new Country { Id = 116, NameEn = "Laos (Lao People's Democratic Republic)", NameAr = "لاوس (جمهورية لاو الديمقراطية الشعبية)", Nationalities = "Lao", iso_alpha2_code = "LA", IsActive = true },
    //new Country { Id = 117, NameEn = "Latvia", NameAr = "لاتفيا", Nationalities = "Latvian", iso_alpha2_code = "LV", IsActive = true },
    //new Country { Id = 118, NameEn = "Lebanon", NameAr = "لبنان", Nationalities = "Lebanese", iso_alpha2_code = "LB", IsActive = true },
    //new Country { Id = 119, NameEn = "Lesotho", NameAr = "ليسوتو", Nationalities = "of Lesotho", iso_alpha2_code = "LS", IsActive = true },
    //new Country { Id = 120, NameEn = "Liberia", NameAr = "ليبيريا", Nationalities = "Liberian", iso_alpha2_code = "LR", IsActive = true },
    //new Country { Id = 121, NameEn = "Libya (Libyan Arab Jamahiriya)", NameAr = "ليبيا (الجماهيرية العربية الليبية)", Nationalities = "Libyan", iso_alpha2_code = "LY", IsActive = true },
    //new Country { Id = 122, NameEn = "Liechtenstein", NameAr = "ليختنشتاين", Nationalities = "of Liechtenstein", iso_alpha2_code = "LI", IsActive = true },
    //new Country { Id = 123, NameEn = "Lithuania", NameAr = "ليتوانيا", Nationalities = "Lithuanian", iso_alpha2_code = "LT", IsActive = true },
    //new Country { Id = 124, NameEn = "Luxembourg", NameAr = "لوكسمبورغ", Nationalities = "Luxembourgish", iso_alpha2_code = "LU", IsActive = true },
    //new Country { Id = 125, NameEn = "Macao", NameAr = "ماكاو", Nationalities = "Macanese", iso_alpha2_code = "MO", IsActive = true },
    //new Country { Id = 127, NameEn = "Madagascar", NameAr = "مدغشقر", Nationalities = "Malagasy", iso_alpha2_code = "MG", IsActive = true },
    //new Country { Id = 128, NameEn = "Malawi", NameAr = "مالاوي", Nationalities = "Malawian", iso_alpha2_code = "MW", IsActive = true },
    //new Country { Id = 129, NameEn = "Malaysia", NameAr = "ماليزيا", Nationalities = "Malaysian", iso_alpha2_code = "MY", IsActive = true },
    //new Country { Id = 130, NameEn = "Maldives", NameAr = "المالديف", Nationalities = "Maldivian", iso_alpha2_code = "MV", IsActive = true },
    //new Country { Id = 131, NameEn = "Mali", NameAr = "مالي", Nationalities = "Malian", iso_alpha2_code = "ML", IsActive = true },
    //new Country { Id = 132, NameEn = "Malta", NameAr = "مالطا", Nationalities = "Maltese", iso_alpha2_code = "MT", IsActive = true },
    //new Country { Id = 133, NameEn = "Marshall Islands", NameAr = "جزر مارشال", Nationalities = "Marshallese", iso_alpha2_code = "MH", IsActive = true },
    //new Country { Id = 134, NameEn = "Martinique", NameAr = "مارتينيك", Nationalities = "Martinican", iso_alpha2_code = "MQ", IsActive = true },
    //new Country { Id = 135, NameEn = "Mauritania", NameAr = "موريتانيا", Nationalities = "Mauritanian", iso_alpha2_code = "MR", IsActive = true },
    //new Country { Id = 136, NameEn = "Mauritius", NameAr = "موريشيوس", Nationalities = "Mauritian", iso_alpha2_code = "MU", IsActive = true },
    //new Country { Id = 137, NameEn = "Mayotte", NameAr = "مايوت", Nationalities = "Mahoran", iso_alpha2_code = "YT", IsActive = true },
    //new Country { Id = 138, NameEn = "Mexico", NameAr = "المكسيك", Nationalities = "Mexican", iso_alpha2_code = "MX", IsActive = true },
    //new Country { Id = 139, NameEn = "Micronesia, Federated States of", NameAr = "ولايات ميكرونيزيا الموحدة", Nationalities = "of Micronesia", iso_alpha2_code = "FM", IsActive = true },
    //new Country { Id = 140, NameEn = "Moldova, Republic of", NameAr = "جمهورية مولدوفا", Nationalities = "Moldovan", iso_alpha2_code = "MD", IsActive = true },
    //new Country { Id = 141, NameEn = "Monaco", NameAr = "موناكو", Nationalities = "Monegasque", iso_alpha2_code = "MC", IsActive = true },
    //new Country { Id = 142, NameEn = "Mongolia", NameAr = "منغوليا", Nationalities = "Mongolian", iso_alpha2_code = "MN", IsActive = true },
    //new Country { Id = 243, NameEn = "Montenegro", NameAr = "الجبل الأسود", Nationalities = "Montenegran", iso_alpha2_code = "ME", IsActive = true },
    //new Country { Id = 143, NameEn = "Montserrat", NameAr = "مونتسيرات", Nationalities = "Montserratian", iso_alpha2_code = "MS", IsActive = true },
    //new Country { Id = 144, NameEn = "Morocco", NameAr = "المغرب", Nationalities = "Moroccan", iso_alpha2_code = "MA", IsActive = true },
    //new Country { Id = 145, NameEn = "Mozambique", NameAr = "موزمبيق", Nationalities = "Mozambican", iso_alpha2_code = "MZ", IsActive = true },
    //new Country { Id = 146, NameEn = "Myanmar", NameAr = "ميانمار", Nationalities = "Burmese; of Myanmar", iso_alpha2_code = "MM", IsActive = true },
    //new Country { Id = 147, NameEn = "Namibia", NameAr = "ناميبيا", Nationalities = "Namibian", iso_alpha2_code = "NA", IsActive = true },
    //new Country { Id = 148, NameEn = "Nauru", NameAr = "ناورو", Nationalities = "Nauruan", iso_alpha2_code = "NR", IsActive = true },
    //new Country { Id = 149, NameEn = "Nepal", NameAr = "نيبال", Nationalities = "Nepalese", iso_alpha2_code = "NP", IsActive = true },
    //new Country { Id = 150, NameEn = "Netherlands", NameAr = "هولندا", Nationalities = "Dutch", iso_alpha2_code = "NL", IsActive = true },
    //new Country { Id = 151, NameEn = "Netherlands Antilles", NameAr = "جزر الأنتيل الهولندية", Nationalities = "of the Netherlands Antilles", iso_alpha2_code = "AN", IsActive = true },
    //new Country { Id = 152, NameEn = "New Caledonia", NameAr = "كاليدونيا الجديدة", Nationalities = "New Caledonian", iso_alpha2_code = "NC", IsActive = true },
    //new Country { Id = 153, NameEn = "New Zealand", NameAr = "نيوزيلندا", Nationalities = "of New Zealand", iso_alpha2_code = "NZ", IsActive = true },
    //new Country { Id = 154, NameEn = "Nicaragua", NameAr = "نيكاراغوا", Nationalities = "Nicaraguan", iso_alpha2_code = "NI", IsActive = true },
    //new Country { Id = 155, NameEn = "Niger", NameAr = "النيجر", Nationalities = "Nigerien", iso_alpha2_code = "NE", IsActive = true },
    //new Country { Id = 156, NameEn = "Nigeria", NameAr = "نيجيريا", Nationalities = "Nigerian", iso_alpha2_code = "NG", IsActive = true },
    //new Country { Id = 157, NameEn = "Niue", NameAr = "نييوي", Nationalities = "Niuean", iso_alpha2_code = "NU", IsActive = true },
    //new Country { Id = 158, NameEn = "Norfolk Island", NameAr = "جزيرة نورفولك", Nationalities = "of Norfolk Island", iso_alpha2_code = "NF", IsActive = true },
    //new Country { Id = 112, NameEn = "North Korea", NameAr = "كوريا الشمالية", Nationalities = "North Korean", iso_alpha2_code = "KP", IsActive = true },
    //new Country { Id = 159, NameEn = "Northern Mariana Islands", NameAr = "جزر ماريانا الشمالية", Nationalities = "of the Northern Mariana Islands", iso_alpha2_code = "MP", IsActive = true },
    //new Country { Id = 160, NameEn = "Norway", NameAr = "النرويج", Nationalities = "Norwegian", iso_alpha2_code = "NO", IsActive = true },
    //new Country { Id = 161, NameEn = "Oman", NameAr = "عمان", Nationalities = "Omani", iso_alpha2_code = "OM", IsActive = true },
    //new Country { Id = 162, NameEn = "Pakistan", NameAr = "باكستان", Nationalities = "Pakistani", iso_alpha2_code = "PK", IsActive = true },
    //new Country { Id = 163, NameEn = "Palau", NameAr = "بالاو", Nationalities = "Palauan", iso_alpha2_code = "PW", IsActive = true },
    //new Country { Id = 244, NameEn = "Palestine, State of", NameAr = "فلسطين، دولة", Nationalities = "Palestinian", iso_alpha2_code = "PS", IsActive = true },
    //new Country { Id = 164, NameEn = "Panama", NameAr = "بنما", Nationalities = "Panamanian", iso_alpha2_code = "PA", IsActive = true },
    //new Country { Id = 165, NameEn = "Papua New Guinea", NameAr = "بابوا غينيا الجديدة", Nationalities = "of Papua New Guinea", iso_alpha2_code = "PG", IsActive = true },
    //new Country { Id = 166, NameEn = "Paraguay", NameAr = "باراغواي", Nationalities = "Paraguayan", iso_alpha2_code = "PY", IsActive = true },
    //new Country { Id = 167, NameEn = "Peru", NameAr = "بيرو", Nationalities = "Peruvian", iso_alpha2_code = "PE", IsActive = true },
    //new Country { Id = 168, NameEn = "Philippines", NameAr = "الفلبين", Nationalities = "Philippine", iso_alpha2_code = "PH", IsActive = true },
    //new Country { Id = 169, NameEn = "Pitcairn", NameAr = "بيتكيرن", Nationalities = "Pitcairner", iso_alpha2_code = "PN", IsActive = true },
    //new Country { Id = 170, NameEn = "Poland", NameAr = "بولندا", Nationalities = "Polish", iso_alpha2_code = "PL", IsActive = true },
    //new Country { Id = 171, NameEn = "Portugal", NameAr = "البرتغال", Nationalities = "Portuguese", iso_alpha2_code = "PT", IsActive = true },
    //new Country { Id = 172, NameEn = "Puerto Rico", NameAr = "بورتوريكو", Nationalities = "Puerto Rican", iso_alpha2_code = "PR", IsActive = true },
    //new Country { Id = 173, NameEn = "Qatar", NameAr = "قطر", Nationalities = "Qatari", iso_alpha2_code = "QA", IsActive = true },
    //new Country { Id = 126, NameEn = "Republic of North Macedonia", NameAr = "جمهورية مقدونيا الشمالية", Nationalities = "of Macedonia", iso_alpha2_code = "MK", IsActive = true },
    //new Country { Id = 174, NameEn = "Reunion", NameAr = "ريونيون", Nationalities = "Reunionese", iso_alpha2_code = "RE", IsActive = true },
    //new Country { Id = 175, NameEn = "Romania", NameAr = "رومانيا", Nationalities = "Romanian", iso_alpha2_code = "RO", IsActive = true },
    //new Country { Id = 176, NameEn = "Russian Federation", NameAr = "الاتحاد الروسي", Nationalities = "Russian", iso_alpha2_code = "RU", IsActive = true },
    //new Country { Id = 177, NameEn = "Rwanda", NameAr = "رواندا", Nationalities = "Rwandan", iso_alpha2_code = "RW", IsActive = true },
    //new Country { Id = 250, NameEn = "Saint Barthélemy", NameAr = "سانت بارتيليمي", Nationalities = "French (Saint-Barthélemy)", iso_alpha2_code = "BL", IsActive = true },
    //new Country { Id = 197, NameEn = "Saint Helena, Ascension and Tristan da Cunha", NameAr = "سانت هيلينا وأسنسيون وتريستان دا كونها", Nationalities = "Saint Helenian", iso_alpha2_code = "SH", IsActive = true },
    //new Country { Id = 178, NameEn = "Saint Kitts and Nevis", NameAr = "سانت كيتس ونيفيس", Nationalities = "of Saint Kitts and Nevis", iso_alpha2_code = "KN", IsActive = true },
    //new Country { Id = 179, NameEn = "Saint Lucia", NameAr = "سانت لوسيا", Nationalities = "Saint Lucian", iso_alpha2_code = "LC", IsActive = true },
    //new Country { Id = 246, NameEn = "Saint Martin (French Part)", NameAr = "سانت مارتن (الجزء الفرنسي)", Nationalities = "of Saint Martin", iso_alpha2_code = "MF", IsActive = true },
    //new Country { Id = 198, NameEn = "Saint Pierre and Miquelon", NameAr = "سانت بيير وميكلون", Nationalities = "of Saint Pierre and Miquelon", iso_alpha2_code = "PM", IsActive = true },
    //new Country { Id = 180, NameEn = "Saint Vincent and the Grenadines", NameAr = "سانت فينسنت والغرينادين", Nationalities = "Vincentian", iso_alpha2_code = "VC", IsActive = true },
    //new Country { Id = 181, NameEn = "Samoa", NameAr = "ساموا", Nationalities = "Samoan", iso_alpha2_code = "WS", IsActive = true },
    //new Country { Id = 182, NameEn = "San Marino", NameAr = "سان مارينو", Nationalities = "of San Marino", iso_alpha2_code = "SM", IsActive = true },
    //new Country { Id = 183, NameEn = "Sao Tome and Principe", NameAr = "ساو تومي وبرينسيبي", Nationalities = "of Sao Tome and Principe", iso_alpha2_code = "ST", IsActive = true },
    //new Country { Id = 184, NameEn = "Saudi Arabia", NameAr = "المملكة العربية السعودية", Nationalities = "Saudi Arabian", iso_alpha2_code = "SA", IsActive = true },
    //new Country { Id = 185, NameEn = "Senegal", NameAr = "السنغال", Nationalities = "Senegalese", iso_alpha2_code = "SN", IsActive = true },
    //new Country { Id = 242, NameEn = "Serbia", NameAr = "صربيا", Nationalities = "Serbian", iso_alpha2_code = "RS", IsActive = true },
    //new Country { Id = 248, NameEn = "Serbia and Montenegro", NameAr = "صربيا والجبل الأسود", Nationalities = "Serbian", iso_alpha2_code = "CS", IsActive = true },
    //new Country { Id = 186, NameEn = "Seychelles", NameAr = "سيشل", Nationalities = "of Seychelles", iso_alpha2_code = "SC", IsActive = true },
    //new Country { Id = 187, NameEn = "Sierra Leone", NameAr = "سيراليون", Nationalities = "Sierra Leonean", iso_alpha2_code = "SL", IsActive = true },
    //new Country { Id = 188, NameEn = "Singapore", NameAr = "سنغافورة", Nationalities = "Singaporean", iso_alpha2_code = "SG", IsActive = true },
    //new Country { Id = 257, NameEn = "Sint Maarten (Dutch part)", NameAr = "سينت مارتن (الجزء الهولندي)", Nationalities = "Dutch (Sint Maarten)", iso_alpha2_code = "SX", IsActive = true },
    //new Country { Id = 189, NameEn = "Slovakia", NameAr = "سلوفاكيا", Nationalities = "Slovak", iso_alpha2_code = "SK", IsActive = true },
    //new Country { Id = 190, NameEn = "Slovenia", NameAr = "سلوفينيا", Nationalities = "Slovenian", iso_alpha2_code = "SI", IsActive = true },
    //new Country { Id = 191, NameEn = "Solomon Islands", NameAr = "جزر سليمان", Nationalities = "of the Solomon Islands", iso_alpha2_code = "SB", IsActive = true },
    //new Country { Id = 192, NameEn = "Somalia", NameAr = "الصومال", Nationalities = "Somali", iso_alpha2_code = "SO", IsActive = true },
    //new Country { Id = 193, NameEn = "South Africa", NameAr = "جنوب أفريقيا", Nationalities = "South African", iso_alpha2_code = "ZA", IsActive = true },
    //new Country { Id = 194, NameEn = "South Georgia and the South Sandwich Islands", NameAr = "جورجيا الجنوبية وجزر ساندويتش الجنوبية", Nationalities = "of South Georgia and the South Sandwich Islands", iso_alpha2_code = "GS", IsActive = true },
    //new Country { Id = 113, NameEn = "South Korea", NameAr = "كوريا الجنوبية", Nationalities = "South Korean", iso_alpha2_code = "KR", IsActive = true },
    //new Country { Id = 245, NameEn = "South Sudan", NameAr = "جنوب السودان", Nationalities = "South Sudanese", iso_alpha2_code = "SS", IsActive = true },
    //new Country { Id = 195, NameEn = "Spain", NameAr = "إسبانيا", Nationalities = "Spanish", iso_alpha2_code = "ES", IsActive = true },
    //new Country { Id = 196, NameEn = "Sri Lanka", NameAr = "سريلانكا", Nationalities = "Sri Lankan", iso_alpha2_code = "LK", IsActive = true },
    //new Country { Id = 199, NameEn = "Sudan", NameAr = "السودان", Nationalities = "Sudanese", iso_alpha2_code = "SD", IsActive = true },
    //new Country { Id = 200, NameEn = "Suriname", NameAr = "سورينام", Nationalities = "Surinamese", iso_alpha2_code = "SR", IsActive = true },
    //new Country { Id = 201, NameEn = "Svalbard and Jan Mayen Islands", NameAr = "سفالبارد وجان ماين", Nationalities = "of Svalbard", iso_alpha2_code = "SJ", IsActive = true },
    //new Country { Id = 203, NameEn = "Sweden", NameAr = "السويد", Nationalities = "Swedish", iso_alpha2_code = "SE", IsActive = true },
    //new Country { Id = 204, NameEn = "Switzerland", NameAr = "سويسرا", Nationalities = "Swiss", iso_alpha2_code = "CH", IsActive = true },
    //new Country { Id = 205, NameEn = "Syrian Arab Republic", NameAr = "الجمهورية العربية السورية", Nationalities = "Syrian", iso_alpha2_code = "SY", IsActive = true },
    //new Country { Id = 206, NameEn = "Taiwan", NameAr = "تايوان", Nationalities = "Taiwanese", iso_alpha2_code = "TW", IsActive = true },
    //new Country { Id = 207, NameEn = "Tajikistan", NameAr = "طاجيكستان", Nationalities = "Tajik", iso_alpha2_code = "TJ", IsActive = true },
    //new Country { Id = 208, NameEn = "Tanzania, United Republic of", NameAr = "جمهورية تنزانيا المتحدة", Nationalities = "Tanzanian", iso_alpha2_code = "TZ", IsActive = true },
    //new Country { Id = 209, NameEn = "Thailand", NameAr = "تايلاند", Nationalities = "Thai", iso_alpha2_code = "TH", IsActive = true },
    //new Country { Id = 61, NameEn = "Timor-Leste", NameAr = "تيمور الشرقية", Nationalities = "of Timor-Leste", iso_alpha2_code = "TL", IsActive = true },
    //new Country { Id = 210, NameEn = "Togo", NameAr = "توغو", Nationalities = "Togolese", iso_alpha2_code = "TG", IsActive = true },
    //new Country { Id = 211, NameEn = "Tokelau", NameAr = "توكيلاو", Nationalities = "Tokelauan", iso_alpha2_code = "TK", IsActive = true },
    //new Country { Id = 212, NameEn = "Tonga", NameAr = "تونغا", Nationalities = "Tongan", iso_alpha2_code = "TO", IsActive = true },
    //new Country { Id = 213, NameEn = "Trinidad and Tobago", NameAr = "ترينيداد وتوباغو", Nationalities = "of Trinidad and Tobago", iso_alpha2_code = "TT", IsActive = true },
    //new Country { Id = 214, NameEn = "Tunisia", NameAr = "تونس", Nationalities = "Tunisian", iso_alpha2_code = "TN", IsActive = true },
    //new Country { Id = 215, NameEn = "Turkey", NameAr = "تركيا", Nationalities = "Turkish", iso_alpha2_code = "TR", IsActive = true },
    //new Country { Id = 216, NameEn = "Turkmenistan", NameAr = "تركمانستان", Nationalities = "Turkmen", iso_alpha2_code = "TM", IsActive = true },
    //new Country { Id = 217, NameEn = "Turks and Caicos Islands", NameAr = "جزر توركس وكايكوس", Nationalities = "of the Turks and Caicos Islands", iso_alpha2_code = "TC", IsActive = true },
    //new Country { Id = 218, NameEn = "Tuvalu", NameAr = "توفالو", Nationalities = "Tuvaluan", iso_alpha2_code = "TV", IsActive = true },
    //new Country { Id = 219, NameEn = "Uganda", NameAr = "أوغندا", Nationalities = "Ugandan", iso_alpha2_code = "UG", IsActive = true },
    //new Country { Id = 220, NameEn = "Ukraine", NameAr = "أوكرانيا", Nationalities = "Ukrainian", iso_alpha2_code = "UA", IsActive = true },
    //new Country { Id = 221, NameEn = "United Arab Emirates", NameAr = "الإمارات العربية المتحدة", Nationalities = "Emirati", iso_alpha2_code = "AE", IsActive = true },
    //new Country { Id = 222, NameEn = "United Kingdom", NameAr = "المملكة المتحدة", Nationalities = "British", iso_alpha2_code = "GB", IsActive = true },
    //new Country { Id = 224, NameEn = "United States Minor Outlying Islands", NameAr = "جزر الولايات المتحدة الصغيرة النائية", Nationalities = "of United States Minor Outlying Islands", iso_alpha2_code = "UM", IsActive = true },
    //new Country { Id = 223, NameEn = "United States of America", NameAr = "الولايات المتحدة الأمريكية", Nationalities = "American", iso_alpha2_code = "US", IsActive = true },
    //new Country { Id = 225, NameEn = "Uruguay", NameAr = "أوروغواي", Nationalities = "Uruguayan", iso_alpha2_code = "UY", IsActive = true },
    //new Country { Id = 226, NameEn = "Uzbekistan", NameAr = "أوزبكستان", Nationalities = "Uzbek", iso_alpha2_code = "UZ", IsActive = true },
    //new Country { Id = 227, NameEn = "Vanuatu", NameAr = "فانواتو", Nationalities = "Vanuatuan", iso_alpha2_code = "VU", IsActive = true },
    //new Country { Id = 229, NameEn = "Venezuela", NameAr = "فنزويلا", Nationalities = "Venezuelan", iso_alpha2_code = "VE", IsActive = true },
    //new Country { Id = 230, NameEn = "Vietnam", NameAr = "فيتنام", Nationalities = "Vietnamese", iso_alpha2_code = "VN", IsActive = true },
    //new Country { Id = 231, NameEn = "Virgin Islands (British)", NameAr = "جزر العذراء (البريطانية)", Nationalities = "of the British Virgin Islands", iso_alpha2_code = "VG", IsActive = true },
    //new Country { Id = 232, NameEn = "Virgin Islands (U.S.)", NameAr = "جزر العذراء (الأمريكية)", Nationalities = "of the US Virgin Islands", iso_alpha2_code = "VI", IsActive = true },
    //new Country { Id = 233, NameEn = "Wallis and Futuna Islands", NameAr = "جزر واليس وفوتونا", Nationalities = "of the Wallis and Futuna Islands", iso_alpha2_code = "WF", IsActive = true },
    //new Country { Id = 234, NameEn = "Western Sahara", NameAr = "الصحراء الغربية", Nationalities = "Sahrawi", iso_alpha2_code = "EH", IsActive = true },
    //new Country { Id = 235, NameEn = "Yemen", NameAr = "اليمن", Nationalities = "Yemeni", iso_alpha2_code = "YE", IsActive = true },
    //new Country { Id = 236, NameEn = "Yugoslavia", NameAr = "يوغوسلافيا", Nationalities = "Yugoslavian", iso_alpha2_code = "YU", IsActive = true },
    //new Country { Id = 237, NameEn = "Zaire", NameAr = "زائير", Nationalities = "of Zaire", iso_alpha2_code = "ZR", IsActive = true },
    //new Country { Id = 238, NameEn = "Zambia", NameAr = "زامبيا", Nationalities = "Zambian", iso_alpha2_code = "ZM", IsActive = true },
    //new Country { Id = 239, NameEn = "Zimbabwe", NameAr = "زيمبابوي", Nationalities = "Zimbabwean", iso_alpha2_code = "ZW", IsActive = true },
    //new Country { Id = 249, NameEn = "Åland Islands", NameAr = "جزر آلاند", Nationalities = "Finnish (Åland Islands)", iso_alpha2_code = "AX", IsActive = true }


    new Country { Id = 1, NameEn = "Afghanistan", NameAr = "أفغانستان", Nationalities = "Afghan", iso_alpha2_code = "AF", Code = 301, IsActive = true },
    new Country { Id = 2, NameEn = "Albania", NameAr = "ألبانيا", Nationalities = "Albanian", iso_alpha2_code = "AL", Code = 502, IsActive = true },
    new Country { Id = 3, NameEn = "Algeria", NameAr = "الجزائر", Nationalities = "Algerian", iso_alpha2_code = "DZ", Code = 202, IsActive = true },
    new Country { Id = 4, NameEn = "American Samoa", NameAr = "ساموا الأمريكية", Nationalities = "American Samoan", iso_alpha2_code = "AS", Code = 809, IsActive = true },
    new Country { Id = 5, NameEn = "Andorra", NameAr = "أندورا", Nationalities = "Andorran", iso_alpha2_code = "AD", Code = 522, IsActive = true },
    new Country { Id = 6, NameEn = "Angola", NameAr = "أنغولا", Nationalities = "Angolan", iso_alpha2_code = "AO", Code = 438, IsActive = true },
    new Country { Id = 7, NameEn = "Anguilla", NameAr = "أنغويلا", Nationalities = "Anguillan", iso_alpha2_code = "AI", Code = 639, IsActive = true },
    new Country { Id = 8, NameEn = "Antarctica", NameAr = "القارة القطبية الجنوبية", Nationalities = "Antarctic", iso_alpha2_code = "AQ", Code = 705, IsActive = true },
    new Country { Id = 9, NameEn = "Antigua and Barbuda", NameAr = "أنتيغوا وبربودا", Nationalities = "of Antigua and Barbuda", iso_alpha2_code = "AG", IsActive = true },
    new Country { Id = 10, NameEn = "Argentina", NameAr = "الأرجنتين", Nationalities = "Argentine", iso_alpha2_code = "AR", Code = 602, IsActive = true },
    new Country { Id = 11, NameEn = "Armenia", NameAr = "أرمينيا", Nationalities = "Armenian", iso_alpha2_code = "AM", Code = 539, IsActive = true },
    new Country { Id = 12, NameEn = "Aruba", NameAr = "أروبا", Nationalities = "Aruban", iso_alpha2_code = "AW", IsActive = true },
    new Country { Id = 13, NameEn = "Australia", NameAr = "أستراليا", Nationalities = "Australian", iso_alpha2_code = "AU", Code = 701, IsActive = true },
    new Country { Id = 14, NameEn = "Austria", NameAr = "النمسا", Nationalities = "Austrian", iso_alpha2_code = "AT", Code = 523, IsActive = true },
    new Country { Id = 15, NameEn = "Azerbaijan", NameAr = "أذربيجان", Nationalities = "Azerbaijani", iso_alpha2_code = "AZ", Code = 343, IsActive = true },
    new Country { Id = 16, NameEn = "Bahamas", NameAr = "الباهاما", Nationalities = "Bahamian", iso_alpha2_code = "BS", Code = 612, IsActive = true },
    new Country { Id = 17, NameEn = "Bahrain", NameAr = "البحرين", Nationalities = "Bahraini", iso_alpha2_code = "BH", Code = 103, IsActive = true },
    new Country { Id = 18, NameEn = "Bangladesh", NameAr = "بنغلاديش", Nationalities = "Bangladeshi", iso_alpha2_code = "BD", Code = 305, IsActive = true },
    new Country { Id = 19, NameEn = "Barbados", NameAr = "بربادوس", Nationalities = "Barbadian", iso_alpha2_code = "BB", Code = 603, IsActive = true },
    new Country { Id = 20, NameEn = "Belarus", NameAr = "بيلاروس", Nationalities = "Belarusian", iso_alpha2_code = "BY", IsActive = true },
    new Country { Id = 21, NameEn = "Belgium", NameAr = "بلجيكا", Nationalities = "Belgian", iso_alpha2_code = "BE", Code = 509, IsActive = true },
    new Country { Id = 22, NameEn = "Belize", NameAr = "بليز", Nationalities = "Belizean", iso_alpha2_code = "BZ", Code = 635, IsActive = true },
    new Country { Id = 23, NameEn = "Benin", NameAr = "بنين", Nationalities = "Beninese", iso_alpha2_code = "BJ", Code = 413, IsActive = true },
    new Country { Id = 24, NameEn = "Bermuda", NameAr = "برمودا", Nationalities = "Bermudian", iso_alpha2_code = "BM", IsActive = true },
    new Country { Id = 25, NameEn = "Bhutan", NameAr = "بوتان", Nationalities = "Bhutanese", iso_alpha2_code = "BT", Code = 324, IsActive = true },
    new Country { Id = 26, NameEn = "Bolivia", NameAr = "بوليفيا", Nationalities = "Bolivian", iso_alpha2_code = "BO", Code = 626, IsActive = true },
    new Country { Id = 251, NameEn = "Bonaire, Sint Eustatius and Saba", NameAr = "بونير وسانت أوستاتيوس وسابا", Nationalities = "Dutch (Bonaire, Sint Eustatius and Saba)", iso_alpha2_code = "BQ", IsActive = true },
    new Country { Id = 27, NameEn = "Bosnia and Herzegovina", NameAr = "البوسنة والهرسك", Nationalities = "of Bosnia and Herzegovina", iso_alpha2_code = "BA", IsActive = true },
    new Country { Id = 28, NameEn = "Botswana", NameAr = "بوتسوانا", Nationalities = "Botswanan", iso_alpha2_code = "BW", Code = 403, IsActive = true },
    new Country { Id = 29, NameEn = "Bouvet Island", NameAr = "جزيرة بوفيه", Nationalities = "of Bouvet Island", iso_alpha2_code = "BV", IsActive = true },
    new Country { Id = 30, NameEn = "Brazil", NameAr = "البرازيل", Nationalities = "Brazilian", iso_alpha2_code = "BR", Code = 604, IsActive = true },
    new Country { Id = 31, NameEn = "British Indian Ocean Territory", NameAr = "إقليم المحيط الهندي البريطاني", Nationalities = "of the British Indian Ocean Territory", iso_alpha2_code = "IO", IsActive = true },
    new Country { Id = 32, NameEn = "Brunei Darussalam", NameAr = "بروناي دار السلام", Nationalities = "Bruneian", iso_alpha2_code = "BN", IsActive = true, Code = 306 },
    new Country { Id = 33, NameEn = "Bulgaria", NameAr = "بلغاريا", Nationalities = "Bulgarian", iso_alpha2_code = "BG", Code = 508, IsActive = true },
    new Country { Id = 34, NameEn = "Burkina Faso", NameAr = "بوركينا فاسو", Nationalities = "Burkinabe", iso_alpha2_code = "BF", Code = 424, IsActive = true },
    new Country { Id = 256, NameEn = "Burma", NameAr = "بورما", Nationalities = "Burmese", iso_alpha2_code = "BU", IsActive = true },
    new Country { Id = 35, NameEn = "Burundi", NameAr = "بوروندي", Nationalities = "Burundian", iso_alpha2_code = "BI", Code = 404, IsActive = true },
    new Country { Id = 36, NameEn = "Cambodia", NameAr = "كمبوديا", Nationalities = "Cambodian", iso_alpha2_code = "KH", Code = 317, IsActive = true },
    new Country { Id = 37, NameEn = "Cameroon", NameAr = "الكاميرون", Nationalities = "Cameroonian", iso_alpha2_code = "CM", Code = 425, IsActive = true },
    new Country { Id = 38, NameEn = "Canada", NameAr = "كندا", Nationalities = "Canadian", iso_alpha2_code = "CA", Code = 610, IsActive = true },
    new Country { Id = 39, NameEn = "Cape Verde", NameAr = "الرأس الأخضر", Nationalities = "Cape Verdean", iso_alpha2_code = "CV", Code = 454, IsActive = true },
    new Country { Id = 40, NameEn = "Cayman Islands", NameAr = "جزر كايمان", Nationalities = "Caymanian", iso_alpha2_code = "KY", Code = 642, IsActive = true },
    new Country { Id = 41, NameEn = "Central African Republic", NameAr = "جمهورية أفريقيا الوسطى", Nationalities = "Central African", iso_alpha2_code = "CF", IsActive = true },
    new Country { Id = 42, NameEn = "Chad", NameAr = "تشاد", Nationalities = "Chadian", iso_alpha2_code = "TD", Code = 405, IsActive = true },
    new Country { Id = 43, NameEn = "Chile", NameAr = "تشيلي", Nationalities = "Chilean", iso_alpha2_code = "CL", Code = 627, IsActive = true },
    new Country { Id = 44, NameEn = "China", NameAr = "الصين", Nationalities = "Chinese", iso_alpha2_code = "CN", Code = 325, IsActive = true },
    new Country { Id = 45, NameEn = "Christmas Island", NameAr = "جزيرة الكريسماس", Nationalities = "of Christmas Island", iso_alpha2_code = "CX", Code = 708, IsActive = true },
    new Country { Id = 46, NameEn = "Cocos (Keeling) Islands", NameAr = "جزر كوكوس (كيلينغ)", Nationalities = "of the Cocos (Keeling) Islands", iso_alpha2_code = "CC", IsActive = true },
    new Country { Id = 47, NameEn = "Colombia", NameAr = "كولومبيا", Nationalities = "Colombian", iso_alpha2_code = "CO", IsActive = true },
    new Country { Id = 48, NameEn = "Comoros", NameAr = "جزر القمر", Nationalities = "Comorian", iso_alpha2_code = "KM", Code = 410, IsActive = true },
    new Country { Id = 49, NameEn = "Congo", NameAr = "الكونغو", Nationalities = "Congolese", iso_alpha2_code = "CG", Code = 426, IsActive = true },
    new Country { Id = 247, NameEn = "Congo (the Democratic Republic of the)", NameAr = "جمهورية الكونغو الديمقراطية", Nationalities = "Congolese", iso_alpha2_code = "CD", IsActive = true },
    new Country { Id = 50, NameEn = "Cook Islands", NameAr = "جزر كوك", Nationalities = "of the Cook Islands", iso_alpha2_code = "CK", Code = 657, IsActive = true },
    new Country { Id = 51, NameEn = "Costa Rica", NameAr = "كوستاريكا", Nationalities = "Costa Rican", iso_alpha2_code = "CR", Code = 613, IsActive = true },
    new Country { Id = 52, NameEn = "Cote d'Ivoire", NameAr = "كوت ديفوار", Nationalities = "Ivorian", iso_alpha2_code = "CI", IsActive = true },
    new Country { Id = 53, NameEn = "Croatia", NameAr = "كرواتيا", Nationalities = "Croatian", iso_alpha2_code = "HR", Code = 546, IsActive = true },
    new Country { Id = 54, NameEn = "Cuba", NameAr = "كوبا", Nationalities = "Cuban", iso_alpha2_code = "CU", Code = 614, IsActive = true },
    new Country { Id = 252, NameEn = "Curaçao", NameAr = "كوراساو", Nationalities = "Dutch (Curaçao)", iso_alpha2_code = "CW", IsActive = true },
    new Country { Id = 55, NameEn = "Cyprus", NameAr = "قبرص", Nationalities = "Cypriot", iso_alpha2_code = "CY", Code = 326, IsActive = true },
    new Country { Id = 56, NameEn = "Czech Republic", NameAr = "جمهورية التشيك", Nationalities = "Czech", iso_alpha2_code = "CZ", Code = 552, IsActive = true },
    new Country { Id = 57, NameEn = "Denmark", NameAr = "الدنمارك", Nationalities = "Danish", iso_alpha2_code = "DK", Code = 512, IsActive = true },
    new Country { Id = 58, NameEn = "Djibouti", NameAr = "جيبوتي", Nationalities = "of Djibouti", iso_alpha2_code = "DJ", Code = 203, IsActive = true },
    new Country { Id = 59, NameEn = "Dominica", NameAr = "دومينيكا", Nationalities = "of Dominica", iso_alpha2_code = "DM", Code = 615, IsActive = true },
    new Country { Id = 60, NameEn = "Dominican Republic", NameAr = "جمهورية الدومينيكان", Nationalities = "Dominican", iso_alpha2_code = "DO", IsActive = true },
    new Country { Id = 62, NameEn = "Ecuador", NameAr = "الإكوادور", Nationalities = "Ecuadorian", iso_alpha2_code = "EC", Code = 628, IsActive = true },
    new Country { Id = 63, NameEn = "Egypt", NameAr = "مصر", Nationalities = "Egyptian", iso_alpha2_code = "EG", Code = 207, IsActive = true },
    new Country { Id = 64, NameEn = "El Salvador", NameAr = "السلفادور", Nationalities = "Salvadorian", iso_alpha2_code = "SV", Code = 617, IsActive = true },
    new Country { Id = 65, NameEn = "Equatorial Guinea", NameAr = "غينيا الاستوائية", Nationalities = "of Equatorial Guinea", iso_alpha2_code = "GQ", Code = 440, IsActive = true },
    new Country { Id = 66, NameEn = "Eritrea", NameAr = "إريتريا", Nationalities = "Eritrean", iso_alpha2_code = "ER", Code = 449, IsActive = true },
    new Country { Id = 67, NameEn = "Estonia", NameAr = "إستونيا", Nationalities = "Estonian", iso_alpha2_code = "EE", Code = 543, IsActive = true },
    new Country { Id = 202, NameEn = "Eswatini", NameAr = "إسواتيني", Nationalities = "Swazi", iso_alpha2_code = "SZ", IsActive = true },
    new Country { Id = 68, NameEn = "Ethiopia", NameAr = "إثيوبيا", Nationalities = "Ethiopian", iso_alpha2_code = "ET", Code = 401, IsActive = true },
    new Country { Id = 69, NameEn = "Falkland Islands (Malvinas)", NameAr = "جزر فوكلاند (مالفيناس)", Nationalities = "of the Falkland Islands", iso_alpha2_code = "FK", IsActive = true },
    new Country { Id = 70, NameEn = "Faroe Islands", NameAr = "جزر فارو", Nationalities = "Faeroese", iso_alpha2_code = "FO", Code = 554, IsActive = true },
    new Country { Id = 71, NameEn = "Fiji", NameAr = "فيجي", Nationalities = "of Fiji", iso_alpha2_code = "FJ", IsActive = true },
    new Country { Id = 72, NameEn = "Finland", NameAr = "فنلندا", Nationalities = "Finnish", iso_alpha2_code = "FI", Code = 517, IsActive = true },
    new Country { Id = 73, NameEn = "France", NameAr = "فرنسا", Nationalities = "French", iso_alpha2_code = "FR", Code = 516, IsActive = true },
    new Country { Id = 74, NameEn = "France, Metropolitan", NameAr = "فرنسا متروبوليتان", Nationalities = "French - Metropolitan", iso_alpha2_code = "FX", IsActive = true },
    new Country { Id = 75, NameEn = "French Guiana", NameAr = "غويانا الفرنسية", Nationalities = "Guianese", iso_alpha2_code = "GF", IsActive = true },
    new Country { Id = 76, NameEn = "French Polynesia", NameAr = "بولينيزيا الفرنسية", Nationalities = "Polynesian", iso_alpha2_code = "PF", Code = 815, IsActive = true },
    new Country { Id = 77, NameEn = "French Southern Territories", NameAr = "الأراضي الجنوبية الفرنسية", Nationalities = "of the French Southern and Antarctic Lands", iso_alpha2_code = "TF", IsActive = true },
    new Country { Id = 78, NameEn = "Gabon", NameAr = "الغابون", Nationalities = "Gabonese", iso_alpha2_code = "GA", IsActive = true },
    new Country { Id = 79, NameEn = "Gambia", NameAr = "غامبيا", Nationalities = "Gambian", iso_alpha2_code = "GM", Code = 409, IsActive = true },
    new Country { Id = 80, NameEn = "Georgia", NameAr = "جورجيا", Nationalities = "Georgian", iso_alpha2_code = "GE", Code = 541, IsActive = true },
    new Country { Id = 81, NameEn = "Germany", NameAr = "ألمانيا", Nationalities = "German", iso_alpha2_code = "DE", Code = 503, IsActive = true },
    new Country { Id = 82, NameEn = "Ghana", NameAr = "غانا", Nationalities = "Ghanaian", iso_alpha2_code = "GH", Code = 421, IsActive = true },
    new Country { Id = 83, NameEn = "Gibraltar", NameAr = "جبل طارق", Nationalities = "Gibraltarian", iso_alpha2_code = "GI", Code = 534, IsActive = true },
    new Country { Id = 84, NameEn = "Greece", NameAr = "اليونان", Nationalities = "Greek", iso_alpha2_code = "GR", Code = 521, IsActive = true },
    new Country { Id = 85, NameEn = "Greenland", NameAr = "غرينلاند", Nationalities = "Greenlandic", iso_alpha2_code = "GL", Code = 634, IsActive = true },
    new Country { Id = 86, NameEn = "Grenada", NameAr = "غرينادا", Nationalities = "Grenadian", iso_alpha2_code = "GD", IsActive = true },
    new Country { Id = 87, NameEn = "Guadeloupe", NameAr = "غوادلوب", Nationalities = "Guadeloupean", iso_alpha2_code = "GP", IsActive = true },
    new Country { Id = 88, NameEn = "Guam", NameAr = "غوام", Nationalities = "Guamanian", iso_alpha2_code = "GU", Code = 810, IsActive = true },
    new Country { Id = 89, NameEn = "Guatemala", NameAr = "غواتيمالا", Nationalities = "Guatemalan", iso_alpha2_code = "GT", Code = 619, IsActive = true },
    new Country { Id = 253, NameEn = "Guernsey", NameAr = "غيرنزي", Nationalities = "British (Guernsey)", iso_alpha2_code = "GG", IsActive = true },
    new Country { Id = 90, NameEn = "Guinea", NameAr = "غينيا", Nationalities = "Guinean", iso_alpha2_code = "GN", Code = 422, IsActive = true },
    new Country { Id = 91, NameEn = "Guinea-bissau", NameAr = "غينيا بيساو", Nationalities = "of Guinea-Bissau", iso_alpha2_code = "GW", IsActive = true },
    new Country { Id = 92, NameEn = "Guyana", NameAr = "غيانا", Nationalities = "Guyanese", iso_alpha2_code = "GY", IsActive = true },
    new Country { Id = 93, NameEn = "Haiti", NameAr = "هايتي", Nationalities = "Haitian", iso_alpha2_code = "HT", Code = 620, IsActive = true },
    new Country { Id = 94, NameEn = "Heard and McDonald Islands", NameAr = "جزيرة هيرد وجزر ماكدونالد", Nationalities = "of the Heard Island and McDonald Islands", iso_alpha2_code = "HM", IsActive = true },
    new Country { Id = 228, NameEn = "Holy See", NameAr = "الكرسي الرسولي", Nationalities = "of the Holy See (of the Vatican)", iso_alpha2_code = "VA", IsActive = true },
    new Country { Id = 95, NameEn = "Honduras", NameAr = "هندوراس", Nationalities = "Honduran", iso_alpha2_code = "HN", Code = 621, IsActive = true },
    new Country { Id = 96, NameEn = "Hong Kong", NameAr = "هونغ كونغ", Nationalities = "Hong Kong Chinese", iso_alpha2_code = "HK", Code = 322, IsActive = true },
    new Country { Id = 97, NameEn = "Hungary", NameAr = "هنغاريا", Nationalities = "Hungarian", iso_alpha2_code = "HU", Code = 525, IsActive = true },
    new Country { Id = 98, NameEn = "Iceland", NameAr = "آيسلندا", Nationalities = "Icelandic", iso_alpha2_code = "IS", Code = 526, IsActive = true },
    new Country { Id = 99, NameEn = "India", NameAr = "الهند", Nationalities = "Indian", iso_alpha2_code = "IN", Code = 321, IsActive = true },
    new Country { Id = 100, NameEn = "Indonesia", NameAr = "إندونيسيا", Nationalities = "Indonesian", iso_alpha2_code = "ID", Code = 302, IsActive = true },
    new Country { Id = 101, NameEn = "Iran (Islamic Republic of)", NameAr = "إيران (جمهورية إيران الإسلامية)", Nationalities = "Iranian", iso_alpha2_code = "IR", IsActive = true, Code = 303 },
    new Country { Id = 102, NameEn = "Iraq", NameAr = "العراق", Nationalities = "Iraqi", iso_alpha2_code = "IQ", Code = 105, IsActive = true },
    new Country { Id = 103, NameEn = "Ireland", NameAr = "أيرلندا", Nationalities = "Irish", iso_alpha2_code = "IE", Code = 504, IsActive = true },
    new Country { Id = 254, NameEn = "Isle of Man", NameAr = "جزيرة مان", Nationalities = "British (Isle of Man)", iso_alpha2_code = "IM", IsActive = true },
    new Country { Id = 104, NameEn = "Israel", NameAr = "إسرائيل", Nationalities = "Israeli", iso_alpha2_code = "IL", IsActive = true },
    new Country { Id = 105, NameEn = "Italy", NameAr = "إيطاليا", Nationalities = "Italian", iso_alpha2_code = "IT", Code = 505, IsActive = true },
    new Country { Id = 106, NameEn = "Jamaica", NameAr = "جامايكا", Nationalities = "Jamaican", iso_alpha2_code = "JM", Code = 607, IsActive = true },
    new Country { Id = 107, NameEn = "Japan", NameAr = "اليابان", Nationalities = "Japanese", iso_alpha2_code = "JP", Code = 323, IsActive = true },
    new Country { Id = 255, NameEn = "Jersey", NameAr = "جيرسي", Nationalities = "British (Jersey)", iso_alpha2_code = "JE", IsActive = true },
    new Country { Id = 108, NameEn = "Jordan", NameAr = "الأردن", Nationalities = "Jordanian", iso_alpha2_code = "JO", Code = 102, IsActive = true },
    new Country { Id = 109, NameEn = "Kazakhstan", NameAr = "كازاخستان", Nationalities = "Kazakh", iso_alpha2_code = "KZ", Code = 336, IsActive = true },
    new Country { Id = 110, NameEn = "Kenya", NameAr = "كينيا", Nationalities = "Kenyan", iso_alpha2_code = "KE", Code = 427, IsActive = true },
    new Country { Id = 111, NameEn = "Kiribati", NameAr = "كيريباتي", Nationalities = "Kiribatian", iso_alpha2_code = "KI", Code = 802, IsActive = true },
    new Country { Id = 258, NameEn = "Kosovo", NameAr = "كوسوفو", Nationalities = "Kosovar", iso_alpha2_code = "QO", Code = 550, IsActive = true },
    new Country { Id = 114, NameEn = "Kuwait", NameAr = "الكويت", Nationalities = "Kuwaiti", iso_alpha2_code = "KW", Code = 109, IsActive = true },
    new Country { Id = 115, NameEn = "Kyrgyzstan", NameAr = "قيرغيزستان", Nationalities = "Kyrgyz", iso_alpha2_code = "KG", Code = 340, IsActive = true },
    new Country { Id = 116, NameEn = "Laos (Lao People's Democratic Republic)", NameAr = "لاوس (جمهورية لاو الديمقراطية الشعبية)", Nationalities = "Lao", iso_alpha2_code = "LA", IsActive = true },
    new Country { Id = 117, NameEn = "Latvia", NameAr = "لاتفيا", Nationalities = "Latvian", iso_alpha2_code = "LV", Code = 544, IsActive = true },
    new Country { Id = 118, NameEn = "Lebanon", NameAr = "لبنان", Nationalities = "Lebanese", iso_alpha2_code = "LB", Code = 110, IsActive = true },
    new Country { Id = 119, NameEn = "Lesotho", NameAr = "ليسوتو", Nationalities = "of Lesotho", iso_alpha2_code = "LS", Code = 428, IsActive = true },
    new Country { Id = 120, NameEn = "Liberia", NameAr = "ليبيريا", Nationalities = "Liberian", iso_alpha2_code = "LR", Code = 429, IsActive = true },
    new Country { Id = 121, NameEn = "Libya (Libyan Arab Jamahiriya)", NameAr = "ليبيا (الجماهيرية العربية الليبية)", Nationalities = "Libyan", iso_alpha2_code = "LY", IsActive = true, Code = 206 },
    new Country { Id = 122, NameEn = "Liechtenstein", NameAr = "ليختنشتاين", Nationalities = "of Liechtenstein", iso_alpha2_code = "LI", Code = 527, IsActive = true },
    new Country { Id = 123, NameEn = "Lithuania", NameAr = "ليتوانيا", Nationalities = "Lithuanian", iso_alpha2_code = "LT", Code = 542, IsActive = true },
    new Country { Id = 124, NameEn = "Luxembourg", NameAr = "لوكسمبورغ", Nationalities = "Luxembourgish", iso_alpha2_code = "LU", Code = 528, IsActive = true },
    new Country { Id = 125, NameEn = "Macao", NameAr = "ماكاو", Nationalities = "Macanese", iso_alpha2_code = "MO", Code = 331, IsActive = true },
    new Country { Id = 127, NameEn = "Madagascar", NameAr = "مدغشقر", Nationalities = "Malagasy", iso_alpha2_code = "MG", Code = 818, IsActive = true },
    new Country { Id = 128, NameEn = "Malawi", NameAr = "مالاوي", Nationalities = "Malawian", iso_alpha2_code = "MW", Code = 432, IsActive = true },
    new Country { Id = 129, NameEn = "Malaysia", NameAr = "ماليزيا", Nationalities = "Malaysian", iso_alpha2_code = "MY", Code = 319, IsActive = true },
    new Country { Id = 130, NameEn = "Maldives", NameAr = "المالديف", Nationalities = "Maldivian", iso_alpha2_code = "MV", Code = 310, IsActive = true },
    new Country { Id = 131, NameEn = "Mali", NameAr = "مالي", Nationalities = "Malian", iso_alpha2_code = "ML", Code = 430, IsActive = true },
    new Country { Id = 132, NameEn = "Malta", NameAr = "مالطا", Nationalities = "Maltese", iso_alpha2_code = "MT", Code = 529, IsActive = true },
    new Country { Id = 133, NameEn = "Marshall Islands", NameAr = "جزر مارشال", Nationalities = "Marshallese", iso_alpha2_code = "MH", IsActive = true },
    new Country { Id = 134, NameEn = "Martinique", NameAr = "مارتينيك", Nationalities = "Martinican", iso_alpha2_code = "MQ", IsActive = true },
    new Country { Id = 135, NameEn = "Mauritania", NameAr = "موريتانيا", Nationalities = "Mauritanian", iso_alpha2_code = "MR", Code = 209, IsActive = true },
    new Country { Id = 136, NameEn = "Mauritius", NameAr = "موريشيوس", Nationalities = "Mauritian", iso_alpha2_code = "MU", Code = 433, IsActive = true },
    new Country { Id = 137, NameEn = "Mayotte", NameAr = "مايوت", Nationalities = "Mahoran", iso_alpha2_code = "YT", IsActive = true },
    new Country { Id = 138, NameEn = "Mexico", NameAr = "المكسيك", Nationalities = "Mexican", iso_alpha2_code = "MX", Code = 622, IsActive = true },
    new Country { Id = 139, NameEn = "Micronesia, Federated States of", NameAr = "ولايات ميكرونيزيا الموحدة", Nationalities = "of Micronesia", iso_alpha2_code = "FM", IsActive = true },
    new Country { Id = 140, NameEn = "Moldova, Republic of", NameAr = "جمهورية مولدوفا", Nationalities = "Moldovan", iso_alpha2_code = "MD", IsActive = true },
    new Country { Id = 141, NameEn = "Monaco", NameAr = "موناكو", Nationalities = "Monegasque", iso_alpha2_code = "MC", Code = 530, IsActive = true },
    new Country { Id = 142, NameEn = "Mongolia", NameAr = "منغوليا", Nationalities = "Mongolian", iso_alpha2_code = "MN", Code = 330, IsActive = true },
    new Country { Id = 243, NameEn = "Montenegro", NameAr = "الجبل الأسود", Nationalities = "Montenegran", iso_alpha2_code = "ME", Code = 524, IsActive = true },
    new Country { Id = 143, NameEn = "Montserrat", NameAr = "مونتسيرات", Nationalities = "Montserratian", iso_alpha2_code = "MS", IsActive = true },
    new Country { Id = 144, NameEn = "Morocco", NameAr = "المغرب", Nationalities = "Moroccan", iso_alpha2_code = "MA", Code = 208, IsActive = true },
    new Country { Id = 145, NameEn = "Mozambique", NameAr = "موزمبيق", Nationalities = "Mozambican", iso_alpha2_code = "MZ", Code = 434, IsActive = true },
    new Country { Id = 146, NameEn = "Myanmar", NameAr = "ميانمار", Nationalities = "Burmese; of Myanmar", iso_alpha2_code = "MM", Code = 307, IsActive = true },
    new Country { Id = 147, NameEn = "Namibia", NameAr = "ناميبيا", Nationalities = "Namibian", iso_alpha2_code = "NA", Code = 412, IsActive = true },
    new Country { Id = 148, NameEn = "Nauru", NameAr = "ناورو", Nationalities = "Nauruan", iso_alpha2_code = "NR", Code = 803, IsActive = true },
    new Country { Id = 149, NameEn = "Nepal", NameAr = "نيبال", Nationalities = "Nepalese", iso_alpha2_code = "NP", Code = 320, IsActive = true },
    new Country { Id = 150, NameEn = "Netherlands", NameAr = "هولندا", Nationalities = "Dutch", iso_alpha2_code = "NL", Code = 519, IsActive = true },
    new Country { Id = 151, NameEn = "Netherlands Antilles", NameAr = "جزر الأنتيل الهولندية", Nationalities = "of the Netherlands Antilles", iso_alpha2_code = "AN", Code = 660, IsActive = true },
    new Country { Id = 152, NameEn = "New Caledonia", NameAr = "كاليدونيا الجديدة", Nationalities = "New Caledonian", iso_alpha2_code = "NC", Code = 817, IsActive = true },
    new Country { Id = 153, NameEn = "New Zealand", NameAr = "نيوزيلندا", Nationalities = "of New Zealand", iso_alpha2_code = "NZ", Code = 702, IsActive = true },
    new Country { Id = 154, NameEn = "Nicaragua", NameAr = "نيكاراغوا", Nationalities = "Nicaraguan", iso_alpha2_code = "NI", Code = 623, IsActive = true },
    new Country { Id = 155, NameEn = "Niger", NameAr = "النيجر", Nationalities = "Nigerien", iso_alpha2_code = "NE", Code = 436, IsActive = true },
    new Country { Id = 156, NameEn = "Nigeria", NameAr = "نيجيريا", Nationalities = "Nigerian", iso_alpha2_code = "NG", Code = 435, IsActive = true },
    new Country { Id = 157, NameEn = "Niue", NameAr = "نييوي", Nationalities = "Niuean", iso_alpha2_code = "NU", IsActive = true },
    new Country { Id = 158, NameEn = "Norfolk Island", NameAr = "جزيرة نورفولك", Nationalities = "of Norfolk Island", iso_alpha2_code = "NF", Code = 706, IsActive = true },
    new Country { Id = 112, NameEn = "North Korea", NameAr = "كوريا الشمالية", Nationalities = "North Korean", iso_alpha2_code = "KP", Code = 328, IsActive = true },
    new Country { Id = 159, NameEn = "Northern Mariana Islands", NameAr = "جزر ماريانا الشمالية", Nationalities = "of the Northern Mariana Islands", iso_alpha2_code = "MP", IsActive = true },
    new Country { Id = 160, NameEn = "Norway", NameAr = "النرويج", Nationalities = "Norwegian", iso_alpha2_code = "NO", Code = 531, IsActive = true },
    new Country { Id = 161, NameEn = "Oman", NameAr = "عمان", Nationalities = "Omani", iso_alpha2_code = "OM", Code = 106, IsActive = true },
    new Country { Id = 162, NameEn = "Pakistan", NameAr = "باكستان", Nationalities = "Pakistani", iso_alpha2_code = "PK", Code = 304, IsActive = true },
    new Country { Id = 163, NameEn = "Palau", NameAr = "بالاو", Nationalities = "Palauan", iso_alpha2_code = "PW", IsActive = true, Code = 107 },
    new Country { Id = 244, NameEn = "Palestine, State of", NameAr = "فلسطين، دولة", Nationalities = "Palestinian", iso_alpha2_code = "PS", IsActive = true, Code = 107 },
    new Country { Id = 164, NameEn = "Panama", NameAr = "بنما", Nationalities = "Panamanian", iso_alpha2_code = "PA", Code = 605, IsActive = true },
    new Country { Id = 165, NameEn = "Papua New Guinea", NameAr = "بابوا غينيا الجديدة", Nationalities = "of Papua New Guinea", iso_alpha2_code = "PG", IsActive = true },
    new Country { Id = 166, NameEn = "Paraguay", NameAr = "باراغواي", Nationalities = "Paraguayan", iso_alpha2_code = "PY", Code = 629, IsActive = true },
    new Country { Id = 167, NameEn = "Peru", NameAr = "بيرو", Nationalities = "Peruvian", iso_alpha2_code = "PE", Code = 630, IsActive = true },
    new Country { Id = 168, NameEn = "Philippines", NameAr = "الفلبين", Nationalities = "Philippine", iso_alpha2_code = "PH", Code = 315, IsActive = true },
    new Country { Id = 169, NameEn = "Pitcairn", NameAr = "بيتكيرن", Nationalities = "Pitcairner", iso_alpha2_code = "PN", IsActive = true },
    new Country { Id = 170, NameEn = "Poland", NameAr = "بولندا", Nationalities = "Polish", iso_alpha2_code = "PL", Code = 510, IsActive = true },
    new Country { Id = 171, NameEn = "Portugal", NameAr = "البرتغال", Nationalities = "Portuguese", iso_alpha2_code = "PT", Code = 507, IsActive = true },
    new Country { Id = 172, NameEn = "Puerto Rico", NameAr = "بورتوريكو", Nationalities = "Puerto Rican", iso_alpha2_code = "PR", Code = 652, IsActive = true },
    new Country { Id = 173, NameEn = "Qatar", NameAr = "قطر", Nationalities = "Qatari", iso_alpha2_code = "QA", IsActive = true, Code = 108 },
    new Country { Id = 126, NameEn = "Republic of North Macedonia", NameAr = "جمهورية مقدونيا الشمالية", Nationalities = "of Macedonia", iso_alpha2_code = "MK", IsActive = true, Code = 549 },
    new Country { Id = 174, NameEn = "Reunion", NameAr = "ريونيون", Nationalities = "Reunionese", iso_alpha2_code = "RE", Code = 446, IsActive = true },
    new Country { Id = 175, NameEn = "Romania", NameAr = "رومانيا", Nationalities = "Romanian", iso_alpha2_code = "RO", Code = 513, IsActive = true },
    new Country { Id = 176, NameEn = "Russian Federation", NameAr = "الاتحاد الروسي", Nationalities = "Russian", iso_alpha2_code = "RU", IsActive = true, Code = 311 },
    new Country { Id = 177, NameEn = "Rwanda", NameAr = "رواندا", Nationalities = "Rwandan", iso_alpha2_code = "RW", Code = 414, IsActive = true },
    new Country { Id = 250, NameEn = "Saint Barthélemy", NameAr = "سانت بارتيليمي", Nationalities = "French (Saint-Barthélemy)", iso_alpha2_code = "BL", IsActive = true },
    new Country { Id = 197, NameEn = "Saint Helena, Ascension and Tristan da Cunha", NameAr = "سانت هيلينا وأسنسيون وتريستان دا كونها", Nationalities = "Saint Helenian", iso_alpha2_code = "SH", IsActive = true },
    new Country { Id = 178, NameEn = "Saint Kitts and Nevis", NameAr = "سانت كيتس ونيفيس", Nationalities = "of Saint Kitts and Nevis", iso_alpha2_code = "KN", IsActive = true },
    new Country { Id = 179, NameEn = "Saint Lucia", NameAr = "سانت لوسيا", Nationalities = "Saint Lucian", iso_alpha2_code = "LC", Code = 624, IsActive = true },
    new Country { Id = 246, NameEn = "Saint Martin (French Part)", NameAr = "سانت مارتن (الجزء الفرنسي)", Nationalities = "of Saint Martin", iso_alpha2_code = "MF", IsActive = true },
    new Country { Id = 198, NameEn = "Saint Pierre and Miquelon", NameAr = "سانت بيير وميكلون", Nationalities = "of Saint Pierre and Miquelon", iso_alpha2_code = "PM", IsActive = true },
    new Country { Id = 180, NameEn = "Saint Vincent and the Grenadines", NameAr = "سانت فينسنت والغرينادين", Nationalities = "Vincentian", iso_alpha2_code = "VC", IsActive = true },
    new Country { Id = 181, NameEn = "Samoa", NameAr = "ساموا", Nationalities = "Samoan", iso_alpha2_code = "WS", IsActive = true },
    new Country { Id = 182, NameEn = "San Marino", NameAr = "سان مارينو", Nationalities = "of San Marino", iso_alpha2_code = "SM", IsActive = true },
    new Country { Id = 183, NameEn = "Sao Tome and Principe", NameAr = "ساو تومي وبرينسيبي", Nationalities = "of Sao Tome and Principe", iso_alpha2_code = "ST", IsActive = true },
    new Country { Id = 184, NameEn = "Saudi Arabia", NameAr = "المملكة العربية السعودية", Nationalities = "Saudi Arabian", iso_alpha2_code = "SA", Code = 113, IsActive = true },
    new Country { Id = 185, NameEn = "Senegal", NameAr = "السنغال", Nationalities = "Senegalese", iso_alpha2_code = "SN", Code = 419, IsActive = true },
    new Country { Id = 242, NameEn = "Serbia", NameAr = "صربيا", Nationalities = "Serbian", iso_alpha2_code = "RS", Code = 518, IsActive = true },
    new Country { Id = 248, NameEn = "Serbia and Montenegro", NameAr = "صربيا والجبل الأسود", Nationalities = "Serbian", iso_alpha2_code = "CS", IsActive = true },
    new Country { Id = 186, NameEn = "Seychelles", NameAr = "سيشل", Nationalities = "of Seychelles", iso_alpha2_code = "SC", IsActive = true },
    new Country { Id = 187, NameEn = "Sierra Leone", NameAr = "سيراليون", Nationalities = "Sierra Leonean", iso_alpha2_code = "SL", Code = 420, IsActive = true },
    new Country { Id = 188, NameEn = "Singapore", NameAr = "سنغافورة", Nationalities = "Singaporean", iso_alpha2_code = "SG", Code = 312, IsActive = true },
    new Country { Id = 257, NameEn = "Sint Maarten (Dutch part)", NameAr = "سينت مارتن (الجزء الهولندي)", Nationalities = "Dutch (Sint Maarten)", iso_alpha2_code = "SX", IsActive = true },
    new Country { Id = 189, NameEn = "Slovakia", NameAr = "سلوفاكيا", Nationalities = "Slovak", iso_alpha2_code = "SK", Code = 553, IsActive = true },
    new Country { Id = 190, NameEn = "Slovenia", NameAr = "سلوفينيا", Nationalities = "Slovenian", iso_alpha2_code = "SI", Code = 547, IsActive = true },
    new Country { Id = 191, NameEn = "Solomon Islands", NameAr = "جزر سليمان", Nationalities = "of the Solomon Islands", iso_alpha2_code = "SB", Code = 804, IsActive = true },
    new Country { Id = 192, NameEn = "Somalia", NameAr = "الصومال", Nationalities = "Somali", iso_alpha2_code = "SO", Code = 205, IsActive = true },
    new Country { Id = 193, NameEn = "South Africa", NameAr = "جنوب أفريقيا", Nationalities = "South African", iso_alpha2_code = "ZA", Code = 411, IsActive = true },
    new Country { Id = 194, NameEn = "South Georgia and the South Sandwich Islands", NameAr = "جورجيا الجنوبية وجزر ساندويتش الجنوبية", Nationalities = "of South Georgia and the South Sandwich Islands", iso_alpha2_code = "GS", IsActive = true },
    new Country { Id = 113, NameEn = "South Korea", NameAr = "كوريا الجنوبية", Nationalities = "South Korean", iso_alpha2_code = "KR", Code = 318, IsActive = true },
    new Country { Id = 245, NameEn = "South Sudan", NameAr = "جنوب السودان", Nationalities = "South Sudanese", iso_alpha2_code = "SS", IsActive = true, Code = 501 },
    new Country { Id = 195, NameEn = "Spain", NameAr = "إسبانيا", Nationalities = "Spanish", iso_alpha2_code = "ES", Code = 501, IsActive = true },
    new Country { Id = 196, NameEn = "Sri Lanka", NameAr = "سريلانكا", Nationalities = "Sri Lankan", iso_alpha2_code = "LK", Code = 313, IsActive = true },
    new Country { Id = 199, NameEn = "Sudan", NameAr = "السودان", Nationalities = "Sudanese", iso_alpha2_code = "SD", Code = 204, IsActive = true },
    new Country { Id = 200, NameEn = "Suriname", NameAr = "سورينام", Nationalities = "Surinamese", iso_alpha2_code = "SR", Code = 631, IsActive = true },
    new Country { Id = 201, NameEn = "Svalbard and Jan Mayen Islands", NameAr = "سفالبارد وجان ماين", Nationalities = "of Svalbard", iso_alpha2_code = "SJ", IsActive = true },
    new Country { Id = 203, NameEn = "Sweden", NameAr = "السويد", Nationalities = "Swedish", iso_alpha2_code = "SE", Code = 514, IsActive = true },
    new Country { Id = 204, NameEn = "Switzerland", NameAr = "سويسرا", Nationalities = "Swiss", iso_alpha2_code = "CH", Code = 515, IsActive = true },
    new Country { Id = 205, NameEn = "Syrian Arab Republic", NameAr = "الجمهورية العربية السورية", Nationalities = "Syrian", iso_alpha2_code = "SY", IsActive = true, Code = 104 },
    new Country { Id = 206, NameEn = "Taiwan", NameAr = "تايوان", Nationalities = "Taiwanese", iso_alpha2_code = "TW", IsActive = true },
    new Country { Id = 207, NameEn = "Tajikistan", NameAr = "طاجيكستان", Nationalities = "Tajik", iso_alpha2_code = "TJ", Code = 339, IsActive = true },
    new Country { Id = 208, NameEn = "Tanzania, United Republic of", NameAr = "جمهورية تنزانيا المتحدة", Nationalities = "Tanzanian", iso_alpha2_code = "TZ", IsActive = true, Code = 406 },
    new Country { Id = 209, NameEn = "Thailand", NameAr = "تايلاند", Nationalities = "Thai", iso_alpha2_code = "TH", Code = 308, IsActive = true },
    new Country { Id = 61, NameEn = "Timor-Leste", NameAr = "تيمور الشرقية", Nationalities = "of Timor-Leste", iso_alpha2_code = "TL", IsActive = true },
    new Country { Id = 210, NameEn = "Togo", NameAr = "توغو", Nationalities = "Togolese", iso_alpha2_code = "TG", Code = 407, IsActive = true },
    new Country { Id = 211, NameEn = "Tokelau", NameAr = "توكيلاو", Nationalities = "Tokelauan", iso_alpha2_code = "TK", Code = 707, IsActive = true },
    new Country { Id = 212, NameEn = "Tonga", NameAr = "تونغا", Nationalities = "Tongan", iso_alpha2_code = "TO", Code = 805, IsActive = true },
    new Country { Id = 213, NameEn = "Trinidad and Tobago", NameAr = "ترينيداد وتوباغو", Nationalities = "of Trinidad and Tobago", iso_alpha2_code = "TT", Code = 606, IsActive = true },
    new Country { Id = 214, NameEn = "Tunisia", NameAr = "تونس", Nationalities = "Tunisian", iso_alpha2_code = "TN", Code = 201, IsActive = true },
    new Country { Id = 215, NameEn = "Turkey", NameAr = "تركيا", Nationalities = "Turkish", iso_alpha2_code = "TR", Code = 309, IsActive = true },
    new Country { Id = 216, NameEn = "Turkmenistan", NameAr = "تركمانستان", Nationalities = "Turkmen", iso_alpha2_code = "TM", Code = 338, IsActive = true },
    new Country { Id = 217, NameEn = "Turks and Caicos Islands", NameAr = "جزر توركس وكايكوس", Nationalities = "of the Turks and Caicos Islands", iso_alpha2_code = "TC", IsActive = true },
    new Country { Id = 218, NameEn = "Tuvalu", NameAr = "توفالو", Nationalities = "Tuvaluan", iso_alpha2_code = "TV", Code = 806, IsActive = true },
    new Country { Id = 219, NameEn = "Uganda", NameAr = "أوغندا", Nationalities = "Ugandan", iso_alpha2_code = "UG", Code = 402, IsActive = true },
    new Country { Id = 220, NameEn = "Ukraine", NameAr = "أوكرانيا", Nationalities = "Ukrainian", iso_alpha2_code = "UA", Code = 536, IsActive = true },
    new Country { Id = 221, NameEn = "United Arab Emirates", NameAr = "الإمارات العربية المتحدة", Nationalities = "Emirati", iso_alpha2_code = "AE", IsActive = true, Code = 101 },
    new Country { Id = 222, NameEn = "United Kingdom", NameAr = "المملكة المتحدة", Nationalities = "British", iso_alpha2_code = "GB", Code = 506, IsActive = true },
    new Country { Id = 224, NameEn = "United States Minor Outlying Islands", NameAr = "جزر الولايات المتحدة الصغيرة النائية", Nationalities = "of United States Minor Outlying Islands", iso_alpha2_code = "UM", IsActive = true },
    new Country { Id = 223, NameEn = "United States of America", NameAr = "الولايات المتحدة الأمريكية", Nationalities = "American", iso_alpha2_code = "US", IsActive = true, Code = 601 },
    new Country { Id = 225, NameEn = "Uruguay", NameAr = "أوروغواي", Nationalities = "Uruguayan", iso_alpha2_code = "UY", IsActive = true },
    new Country { Id = 226, NameEn = "Uzbekistan", NameAr = "أوزبكستان", Nationalities = "Uzbek", iso_alpha2_code = "UZ", Code = 337, IsActive = true },
    new Country { Id = 227, NameEn = "Vanuatu", NameAr = "فانواتو", Nationalities = "Vanuatuan", iso_alpha2_code = "VU", IsActive = true },
    new Country { Id = 229, NameEn = "Venezuela", NameAr = "فنزويلا", Nationalities = "Venezuelan", iso_alpha2_code = "VE", Code = 609, IsActive = true },
    new Country { Id = 230, NameEn = "Vietnam", NameAr = "فيتنام", Nationalities = "Vietnamese", iso_alpha2_code = "VN", Code = 316, IsActive = true },
    new Country { Id = 231, NameEn = "Virgin Islands (British)", NameAr = "جزر العذراء (البريطانية)", Nationalities = "of the British Virgin Islands", iso_alpha2_code = "VG", IsActive = true },
    new Country { Id = 232, NameEn = "Virgin Islands (U.S.)", NameAr = "جزر العذراء (الأمريكية)", Nationalities = "of the US Virgin Islands", iso_alpha2_code = "VI", IsActive = true },
    new Country { Id = 233, NameEn = "Wallis and Futuna Islands", NameAr = "جزر واليس وفوتونا", Nationalities = "of the Wallis and Futuna Islands", iso_alpha2_code = "WF", IsActive = true },
    new Country { Id = 234, NameEn = "Western Sahara", NameAr = "الصحراء الغربية", Nationalities = "Sahrawi", iso_alpha2_code = "EH", IsActive = true },
    new Country { Id = 235, NameEn = "Yemen", NameAr = "اليمن", Nationalities = "Yemeni", iso_alpha2_code = "YE", Code = 111, IsActive = true },
    new Country { Id = 236, NameEn = "Yugoslavia", NameAr = "يوغوسلافيا", Nationalities = "Yugoslavian", iso_alpha2_code = "YU", Code = 520, IsActive = true },
    new Country { Id = 237, NameEn = "Zaire", NameAr = "زائير", Nationalities = "of Zaire", iso_alpha2_code = "ZR", Code = 416, IsActive = true },
    new Country { Id = 238, NameEn = "Zambia", NameAr = "زامبيا", Nationalities = "Zambian", iso_alpha2_code = "ZM", Code = 417, IsActive = true },
    new Country { Id = 239, NameEn = "Zimbabwe", NameAr = "زيمبابوي", Nationalities = "Zimbabwean", iso_alpha2_code = "ZW", Code = 415, IsActive = true },
    new Country { Id = 249, NameEn = "Åland Islands", NameAr = "جزر آلاند", Nationalities = "Finnish (Åland Islands)", iso_alpha2_code = "AX", IsActive = true },
    new Country { Id = 259, NameEn = "Southern Yemen", NameAr = "اليمن الجنوبي", Nationalities = "Southern Yemeni", iso_alpha2_code = "AX", IsActive = true, Code = 112 },
    new Country { Id = 260, NameEn = "Yemeni the sultans", NameAr = "يمني جنوبي-السلاطين", Nationalities = "Southern Yemeni", iso_alpha2_code = "AX", IsActive = true, Code = 114 },
    new Country { Id = 261, NameEn = "Other", NameAr = "اخرى", Nationalities = "", iso_alpha2_code = "", Code = 901, IsActive = true },
    new Country { Id = 262, NameEn = "Alien KSA Passprt", NameAr = "اجنبي بجواز سعودي", Nationalities = "Alien  KSA Passprt", iso_alpha2_code = "", Code = 120, IsActive = true },
    new Country { Id = 263, NameEn = "Unknown", NameAr = "غير معروف", Nationalities = "Unknown", iso_alpha2_code = "", Code = 900, IsActive = true },
    new Country { Id = 264, NameEn = "ALMNAHIL AND ALMAHRH", NameAr = "المناهيل والمهرة", Nationalities = "ALMNAHIL AND ALMAHRH", iso_alpha2_code = "", Code = 146, IsActive = true },
    new Country { Id = 265, NameEn = "Guinea Bissau", NameAr = "غينيابيساو", Nationalities = "", iso_alpha2_code = "", Code = 423, IsActive = true },
    new Country { Id = 266, NameEn = "Gyude Lube", NameAr = "جيودي لوب", Nationalities = "", iso_alpha2_code = "", Code = 644, IsActive = true },
    new Country { Id = 267, NameEn = "Palestinian Egyptian", NameAr = "فلسطيني بوثيقة مصرية", Nationalities = "", iso_alpha2_code = "", Code = 121, IsActive = true },
    new Country { Id = 268, NameEn = "Palestinian Iraqi", NameAr = "فلسطيني بوثيقةعراقية", Nationalities = "", iso_alpha2_code = "", Code = 124, IsActive = true },
    new Country { Id = 269, NameEn = "Palestinian Jordan", NameAr = "فلسطيني بوثيقةاردنية", Nationalities = "", iso_alpha2_code = "", Code = 123, IsActive = true },
    new Country { Id = 270, NameEn = "Palestinian Lebanese", NameAr = "فلسطيني بوثيقةلبناني", Nationalities = "", iso_alpha2_code = "", Code = 122, IsActive = true },
    new Country { Id = 271, NameEn = "Palestinian Syria", NameAr = "فلسطيني بوثيقة سورية", Nationalities = "", iso_alpha2_code = "", Code = 125, IsActive = true },
    new Country { Id = 272, NameEn = "Resident", NameAr = "مقيم", Nationalities = "", iso_alpha2_code = "", Code = 350, IsActive = true },
    new Country { Id = 273, NameEn = "Saba", NameAr = "سابا", Nationalities = "", iso_alpha2_code = "", Code = 650, IsActive = true },
    new Country { Id = 274, NameEn = "Saint Helena", NameAr = "سانت هيلانة", Nationalities = "", iso_alpha2_code = "", Code = 451, IsActive = true },
    new Country { Id = 275, NameEn = "Saint Kitts & Nevis", NameAr = "سانت كيتس ونافيس", Nationalities = "", iso_alpha2_code = "", Code = 663, IsActive = true },
    new Country { Id = 276, NameEn = "Saint Pierre Miquel", NameAr = "س  بييري وميكويلن ", Nationalities = "", iso_alpha2_code = "", Code = 633, IsActive = true },
    new Country { Id = 277, NameEn = "Saintt Vincent", NameAr = "سان فينسنت", Nationalities = "", iso_alpha2_code = "", Code = 625, IsActive = true },
    new Country { Id = 278, NameEn = "San Astatios", NameAr = "سان استاتيوس", Nationalities = "", iso_alpha2_code = "", Code = 649, IsActive = true },
    new Country { Id = 279, NameEn = "San Cristovernivz", NameAr = "سان كريستوفرنيفز", Nationalities = "", iso_alpha2_code = "", Code = 638, IsActive = true },
    new Country { Id = 280, NameEn = "San Martin", NameAr = "سان مارتين", Nationalities = "", iso_alpha2_code = "", Code = 651, IsActive = true },
    new Country { Id = 281, NameEn = "San Moreno", NameAr = "سان مورينو", Nationalities = "", iso_alpha2_code = "", Code = 532, IsActive = true },
    new Country { Id = 282, NameEn = "Swaziland", NameAr = "سوزيلاند", Nationalities = "", iso_alpha2_code = "", Code = 444, IsActive = true },
    new Country { Id = 283, NameEn = "United Nations", NameAr = "الامم المتحدة", Nationalities = "", iso_alpha2_code = "", Code = 656, IsActive = true },
    new Country { Id = 284, NameEn = "Us Minor Islands", NameAr = "جزر مينور", Nationalities = "", iso_alpha2_code = "", Code = 824, IsActive = true },
    new Country { Id = 285, NameEn = "Vanuoto", NameAr = "فانيوتو", Nationalities = "", iso_alpha2_code = "", Code = 807, IsActive = true },
    new Country { Id = 286, NameEn = "Vatican City", NameAr = "مدينة الفاتيكان", Nationalities = "", iso_alpha2_code = "", Code = 533, IsActive = true },
    new Country { Id = 287, NameEn = "Venda", NameAr = "فيندا", Nationalities = "", iso_alpha2_code = "", Code = 448, IsActive = true },
    new Country { Id = 288, NameEn = "Virgin Islands Of Us", NameAr = "ج فيرجن الامريكية", Nationalities = "", iso_alpha2_code = "", Code = 653, IsActive = true },
    new Country { Id = 289, NameEn = "Western Samoa", NameAr = "ساموا الغربية", Nationalities = "", iso_alpha2_code = "", Code = 808, IsActive = true },
    new Country { Id = 290, NameEn = "Chechnya", NameAr = "الشاشان", Nationalities = "", iso_alpha2_code = "", Code = 344, IsActive = true },
    new Country { Id = 291, NameEn = "Dagestan", NameAr = "داغستان", Nationalities = "", iso_alpha2_code = "", Code = 345, IsActive = true },
    new Country { Id = 292, NameEn = "Central Africa", NameAr = "افريقيا الوسطى", Nationalities = "", iso_alpha2_code = "", Code = 437, IsActive = true },
    new Country { Id = 293, NameEn = "Fiji Islands", NameAr = "جزر فيجي", Nationalities = "", iso_alpha2_code = "", Code = 801, IsActive = true },
    new Country { Id = 294, NameEn = "France Metropolitan", NameAr = "ميتروبوليتان فرنسية ", Nationalities = "", iso_alpha2_code = "", Code = 555, IsActive = true },
    new Country { Id = 295, NameEn = "French Guyana", NameAr = "جيانا الفرنسية", Nationalities = "", iso_alpha2_code = "", Code = 655, IsActive = true },
    new Country { Id = 296, NameEn = "French South", NameAr = "فرنسا الجنوب القطبية", Nationalities = "", iso_alpha2_code = "", Code = 710, IsActive = true },
    new Country { Id = 297, NameEn = "Granada", NameAr = "جرانادا", Nationalities = "", iso_alpha2_code = "", Code = 618, IsActive = true },
    new Country { Id = 298, NameEn = "Ivory Coast", NameAr = "ساحل العاج", Nationalities = "", iso_alpha2_code = "", Code = 418, IsActive = true }
);

        }

        private static void SeedMilitaryJobTitles(ModelBuilder builder)
        {
            builder.Entity<MilitaryJobTitle>().HasData(
                new MilitaryJobTitle { Id = 1, Code = 1, NameAr = "جندي", NameEn = "Soldier", IsActive = true, RetirementAge = 44 },
                new MilitaryJobTitle { Id = 2, Code = 2, NameAr = "جندي أول", NameEn = "First Soldier", IsActive = true, RetirementAge = 44 },
                new MilitaryJobTitle { Id = 3, Code = 3, NameAr = "عريف", NameEn = "Corporal", IsActive = true, RetirementAge = 46 },
                new MilitaryJobTitle { Id = 4, Code = 4, NameAr = "وكيل رقيب", NameEn = "Sergeant Deputy", IsActive = true, RetirementAge = 48 },
                new MilitaryJobTitle { Id = 5, Code = 5, NameAr = "رقيب", NameEn = "Sergeant", IsActive = true, RetirementAge = 50 },
                new MilitaryJobTitle { Id = 6, Code = 6, NameAr = "رقيب أول", NameEn = "First Sergeant", IsActive = true, RetirementAge = 50 },
                new MilitaryJobTitle { Id = 7, Code = 7, NameAr = "رئيس رقباء", NameEn = "Chief of Sergeants", IsActive = true, RetirementAge = 52 },
                new MilitaryJobTitle { Id = 8, Code = 8, NameAr = "ملازم", NameEn = "Lieutenant", IsActive = true, RetirementAge = 44 },
                new MilitaryJobTitle { Id = 9, Code = 9, NameAr = "ملازم أول", NameEn = "First Lieutenant", IsActive = true, RetirementAge = 44 },
                new MilitaryJobTitle { Id = 10, Code = 10, NameAr = "نقيب", NameEn = "Captain", IsActive = true, RetirementAge = 48 },
                new MilitaryJobTitle { Id = 11, Code = 11, NameAr = "رائد", NameEn = "Major", IsActive = true, RetirementAge = 50 },
                new MilitaryJobTitle { Id = 12, Code = 12, NameAr = "مقدم", NameEn = "Lieutenant Colonel", IsActive = true, RetirementAge = 52 },
                new MilitaryJobTitle { Id = 13, Code = 13, NameAr = "عقيد", NameEn = "Colonel", IsActive = true, RetirementAge = 54 },
                new MilitaryJobTitle { Id = 14, Code = 14, NameAr = "عميد", NameEn = "Brigadier General", IsActive = true, RetirementAge = 56 },
                new MilitaryJobTitle { Id = 15, Code = 15, NameAr = "لواء", NameEn = "Major General", IsActive = true, RetirementAge = 58 },
                new MilitaryJobTitle { Id = 16, Code = 16, NameAr = "فريق", NameEn = "Lieutenant General", IsActive = true, RetirementAge = null },
                new MilitaryJobTitle { Id = 17, Code = 17, NameAr = "فريق أول", NameEn = "General", IsActive = true, RetirementAge = null },
                new MilitaryJobTitle { Id = 18, Code = 18, NameAr = "ملازم - طيار", NameEn = "Lieutenant - Pilot", IsActive = true, RetirementAge = 42 },
                new MilitaryJobTitle { Id = 19, Code = 19, NameAr = "ملازم أول - طيار", NameEn = "First Lieutenant - Pilot", IsActive = true, RetirementAge = 42 },
                new MilitaryJobTitle { Id = 20, Code = 20, NameAr = "نقيب - طيار", NameEn = "Captain - Pilot", IsActive = true, RetirementAge = 46 },
                new MilitaryJobTitle { Id = 21, Code = 21, NameAr = "رائد - طيار", NameEn = "Major - Pilot", IsActive = true, RetirementAge = 48 },
                new MilitaryJobTitle { Id = 22, Code = 22, NameAr = "مقدم - طيار", NameEn = "Lieutenant Colonel - Pilot", IsActive = true, RetirementAge = 50 },
                new MilitaryJobTitle { Id = 23, Code = 23, NameAr = "عقيد - طيار", NameEn = "Colonel - Pilot", IsActive = true, RetirementAge = 52 },
                new MilitaryJobTitle { Id = 24, Code = 24, NameAr = "عميد - طيار", NameEn = "Brigadier General - Pilot", IsActive = true, RetirementAge = 54 },
                new MilitaryJobTitle { Id = 25, Code = 25, NameAr = "لواء - طيار", NameEn = "Major General - Pilot", IsActive = true, RetirementAge = 56 },
                new MilitaryJobTitle { Id = 26, Code = 26, NameAr = "فريق - طيار", NameEn = "Lieutenant General - Pilot", IsActive = true, RetirementAge = null },
                new MilitaryJobTitle { Id = 27, Code = 27, NameAr = "فريق أول - طيار", NameEn = "General - Pilot", IsActive = true, RetirementAge = null }
                );
        }

        private static void SeedMilitaryJobTitlesRiyadhBank(ModelBuilder builder)
        {
            builder.Entity<MilitaryJobTitleRiaydhBank>().HasData(
                 new MilitaryJobTitleRiaydhBank { Id = 1, Code = 1, NameAr = "ملازم وملازم أول", NameEn = "Lieutenant and First Lieutenan", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 2, Code = 2, NameAr = "نقيب", NameEn = "Captain", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 3, Code = 3, NameAr = "رائد", NameEn = "Major", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 4, Code = 4, NameAr = "مقدم", NameEn = "Lieutenant Colonel", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 5, Code = 5, NameAr = "عقيد", NameEn = "Colonel", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 6, Code = 6, NameAr = "عميد", NameEn = "Brigadier General", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 7, Code = 7, NameAr = "لواء", NameEn = "Major General", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 8, Code = 8, NameAr = "ملازم وملازم أول طيار", NameEn = "Pilot - Lieut and First Lieut", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 9, Code = 9, NameAr = "نقيب - طيار", NameEn = "Captain - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 10, Code = 10, NameAr = "رائد - طيار", NameEn = "Major - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 11, Code = 11, NameAr = "مقدم - طيار", NameEn = "Lieutenant Colonel - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 12, Code = 12, NameAr = "عقيد - طيار", NameEn = "Colonel - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 13, Code = 13, NameAr = "عميد - طيار", NameEn = "Brigadier General - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 14, Code = 14, NameAr = "لواء - طيار", NameEn = "Major General - Pilot", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 15, Code = 15, NameAr = "جندي وجندي أول", NameEn = "Private and 1st private", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 16, Code = 16, NameAr = "عريف", NameEn = "Corporal", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 17, Code = 17, NameAr = "مساعد رقيب", NameEn = "Assistant Sergeant", IsActive = true },
                 new MilitaryJobTitleRiaydhBank { Id = 18, Code = 18, NameAr = "رقيب ورقيب أول", NameEn = "Sergeant and 1st Sergeant", IsActive = true }

                 //new MilitaryJobTitleRiaydhBank { Id = 7, Code = 7,   NameAr = "رئيس رقباء", NameEn = "Chief of Sergeants", IsActive = true },                
                 //new MilitaryJobTitleRiaydhBank { Id = 16, Code = 16, NameAr = "فريق", NameEn = "Lieutenant General", IsActive = true },
                 //new MilitaryJobTitleRiaydhBank { Id = 17, Code = 17, NameAr = "فريق أول", NameEn = "General", IsActive = true },                
                 //new MilitaryJobTitleRiaydhBank { Id = 26, Code = 26, NameAr = "فريق - طيار", NameEn = "Lieutenant General - Pilot", IsActive = true },
                 //new MilitaryJobTitleRiaydhBank { Id = 27, Code = 27, NameAr = "فريق أول - طيار", NameEn = "General - Pilot", IsActive = true }
                 );

            builder.Entity<MilitaryJobTitleRiaydhBankMapping>().HasData(
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 8, MilitaryJobTitleRiaydhBankId = 1 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 9, MilitaryJobTitleRiaydhBankId = 1 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 10, MilitaryJobTitleRiaydhBankId = 2 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 11, MilitaryJobTitleRiaydhBankId = 3 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 12, MilitaryJobTitleRiaydhBankId = 4 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 13, MilitaryJobTitleRiaydhBankId = 5 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 14, MilitaryJobTitleRiaydhBankId = 6 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 15, MilitaryJobTitleRiaydhBankId = 7 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 18, MilitaryJobTitleRiaydhBankId = 8 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 19, MilitaryJobTitleRiaydhBankId = 8 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 20, MilitaryJobTitleRiaydhBankId = 9 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 21, MilitaryJobTitleRiaydhBankId = 10 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 22, MilitaryJobTitleRiaydhBankId = 11 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 23, MilitaryJobTitleRiaydhBankId = 12 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 24, MilitaryJobTitleRiaydhBankId = 13 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 25, MilitaryJobTitleRiaydhBankId = 14 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 1, MilitaryJobTitleRiaydhBankId = 15 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 2, MilitaryJobTitleRiaydhBankId = 15 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 3, MilitaryJobTitleRiaydhBankId = 16 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 4, MilitaryJobTitleRiaydhBankId = 17 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 5, MilitaryJobTitleRiaydhBankId = 18 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 6, MilitaryJobTitleRiaydhBankId = 18 },

              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 16, MilitaryJobTitleRiaydhBankId = 7 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 17, MilitaryJobTitleRiaydhBankId = 7 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 26, MilitaryJobTitleRiaydhBankId = 14 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 27, MilitaryJobTitleRiaydhBankId = 14 },
              new MilitaryJobTitleRiaydhBankMapping { MilitaryJobTitleId = 7, MilitaryJobTitleRiaydhBankId = 18 }
             );
        }

        private static void SeedProviders(ModelBuilder builder)
        {
            string QuotaionUrl = "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation";
            string ApprovalUrl = "http://37.224.26.67:8099/api/FundingRequest/FakeApproval";
            string InitialQuotaionUrl = "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation";
            string SubmitAttachmentUrl = "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment";
            builder.Entity<Provider>().HasData(new Provider
            {
                Id = 1,
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                NameAr = "بنك البلاد",
                NameEn = "albilad bank",
                Key = "albilad",
                BankCode = "01",
                DescriptionAr = "al bilad",
                DescriptionEn = "al bilad",
                MaxTrials = 1,
                Token = "test",
                IsActive = true,
                IsBank = true,

                PLQuotaionUrl = QuotaionUrl,
                PLApprovalUrl = ApprovalUrl,
                PLInitialQuotaionUrl = InitialQuotaionUrl,
                PLSubmitAttachmentUrl = SubmitAttachmentUrl,

                ALQuotaionUrl = QuotaionUrl.Replace("8099", "8073"),
                AlApprovalUrl = ApprovalUrl.Replace("8099", "8073"),
                ALInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8073"),
                ALSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8073"),

                CrdQuotaionUrl = QuotaionUrl.Replace("8099", "8088"),
                CrdApprovalUrl = ApprovalUrl.Replace("8099", "8088"),
                CrdInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8088"),
                CrdSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8088"),

                HLQuotaionUrl = QuotaionUrl.Replace("8099", "8055"),
                HLApprovalUrl = ApprovalUrl.Replace("8099", "8055"),
                HLInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8055"),
                HLSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8055")
            });
            builder.Entity<Provider>().HasData(new Provider
            {
                Id = 2,
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                NameAr = "بنك ساب",
                NameEn = "sab bank",
                Key = "sab",
                BankCode = "02",
                DescriptionAr = "sab",
                DescriptionEn = "sab",
                MaxTrials = 1,
                Token = "test",
                IsActive = true,
                IsBank = true,

                PLQuotaionUrl = QuotaionUrl,
                PLApprovalUrl = ApprovalUrl,
                PLInitialQuotaionUrl = InitialQuotaionUrl,
                PLSubmitAttachmentUrl = SubmitAttachmentUrl,

                ALQuotaionUrl = QuotaionUrl.Replace("8099", "8073"),
                AlApprovalUrl = ApprovalUrl.Replace("8099", "8073"),
                ALInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8073"),
                ALSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8073"),

                CrdQuotaionUrl = QuotaionUrl.Replace("8099", "8088"),
                CrdApprovalUrl = ApprovalUrl.Replace("8099", "8088"),
                CrdInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8088"),
                CrdSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8088"),

                HLQuotaionUrl = QuotaionUrl.Replace("8099", "8055"),
                HLApprovalUrl = ApprovalUrl.Replace("8099", "8055"),
                HLInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8055"),
                HLSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8055")
            });
            builder.Entity<Provider>().HasData(new Provider
            {
                Id = 3,
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                NameAr = "الانماء",
                NameEn = "alinma bank",
                Key = "alinma",
                BankCode = "02",
                DescriptionAr = "alinma",
                DescriptionEn = "alinma",
                MaxTrials = 1,
                Token = "test",
                IsActive = true,
                IsBank = true,

                PLQuotaionUrl = QuotaionUrl,
                PLApprovalUrl = ApprovalUrl,
                PLInitialQuotaionUrl = InitialQuotaionUrl,
                PLSubmitAttachmentUrl = SubmitAttachmentUrl,

                ALQuotaionUrl = QuotaionUrl.Replace("8099", "8073"),
                AlApprovalUrl = ApprovalUrl.Replace("8099", "8073"),
                ALInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8073"),
                ALSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8073"),

                CrdQuotaionUrl = QuotaionUrl.Replace("8099", "8088"),
                CrdApprovalUrl = ApprovalUrl.Replace("8099", "8088"),
                CrdInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8088"),
                CrdSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8088"),

                HLQuotaionUrl = QuotaionUrl.Replace("8099", "8055"),
                HLApprovalUrl = ApprovalUrl.Replace("8099", "8055"),
                HLInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8055"),
                HLSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8055")
            });
            builder.Entity<Provider>().HasData(new Provider
            {
                Id = 4,
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                NameAr = "البنك الاهلى السعودى",
                NameEn = "sbn bank",
                Key = "sbn",
                BankCode = "02",
                DescriptionAr = "sbn",
                DescriptionEn = "sbn",
                MaxTrials = 1,
                Token = "test",
                IsActive = true,
                IsBank = true,

                PLQuotaionUrl = QuotaionUrl,
                PLApprovalUrl = ApprovalUrl,
                PLInitialQuotaionUrl = InitialQuotaionUrl,
                PLSubmitAttachmentUrl = SubmitAttachmentUrl,

                ALQuotaionUrl = QuotaionUrl.Replace("8099", "8073"),
                AlApprovalUrl = ApprovalUrl.Replace("8099", "8073"),
                ALInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8073"),
                ALSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8073"),

                CrdQuotaionUrl = QuotaionUrl.Replace("8099", "8088"),
                CrdApprovalUrl = ApprovalUrl.Replace("8099", "8088"),
                CrdInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8088"),
                CrdSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8088"),

                HLQuotaionUrl = QuotaionUrl.Replace("8099", "8055"),
                HLApprovalUrl = ApprovalUrl.Replace("8099", "8055"),
                HLInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8055"),
                HLSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8055")
            });
            builder.Entity<Provider>().HasData(new Provider
            {
                Id = 5,
                CreateDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                NameAr = "بنك الجزيرة",
                NameEn = "aljazira bank",
                Key = "aljazira",
                BankCode = "02",
                DescriptionAr = "aljazira",
                DescriptionEn = "aljazira",
                MaxTrials = 1,
                Token = "test",
                IsActive = true,
                IsBank = true,

                PLQuotaionUrl = QuotaionUrl,
                PLApprovalUrl = ApprovalUrl,
                PLInitialQuotaionUrl = InitialQuotaionUrl,
                PLSubmitAttachmentUrl = SubmitAttachmentUrl,

                ALQuotaionUrl = QuotaionUrl.Replace("8099", "8073"),
                AlApprovalUrl = ApprovalUrl.Replace("8099", "8073"),
                ALInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8073"),
                ALSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8073"),

                CrdQuotaionUrl = QuotaionUrl.Replace("8099", "8088"),
                CrdApprovalUrl = ApprovalUrl.Replace("8099", "8088"),
                CrdInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8088"),
                CrdSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8088"),

                HLQuotaionUrl = QuotaionUrl.Replace("8099", "8055"),
                HLApprovalUrl = ApprovalUrl.Replace("8099", "8055"),
                HLInitialQuotaionUrl = InitialQuotaionUrl.Replace("8099", "8055"),
                HLSubmitAttachmentUrl = SubmitAttachmentUrl.Replace("8099", "8055")
            });
        }

        private static void SeedCreditCardTypes(ModelBuilder builder)
        {
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 1, Code = 1, NameEn = "Platinum Credit Card", NameAr = " بطاقة بلاتينيوم الائتمانية ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 2, Code = 2, NameEn = "Platinum Plus Card", NameAr = " بطاقة بلاتينيوم بلس ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 3, Code = 3, NameEn = "More Cash Recovery Card", NameAr = " بطاقة مزيد للاسترجاع النقدي ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 4, Code = 4, NameEn = "Infinite Card", NameAr = " بطاقة إنفينيت ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 5, Code = 5, NameEn = "Classic Visa Card", NameAr = " بطاقة فيزا الكلاسيكية ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 6, Code = 6, NameEn = "Mastercard Classic Card", NameAr = " بطاقة ماستر كارد كلاسيك ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 7, Code = 7, NameEn = "Visa Gold Card", NameAr = " بطاقة فيزا الذهبية ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 8, Code = 8, NameEn = "Master Cardold Card", NameAr = " بطاقة ماستر كارد الذهبية ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 9, Code = 9, NameEn = "Visa Gold Card Agrees", NameAr = " بطاقة فيزا الذهبية توافق ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 10, Code = 10, NameEn = "Visa Classic", NameAr = " Visa Classic ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 11, Code = 11, NameEn = "Master CardTitanium Card", NameAr = " بطاقة ماستر كارد تيتانيوم ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 12, Code = 12, NameEn = "Mastercard Platinum Card", NameAr = " بطاقة ماستر كارد بلاتينيوم ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 13, Code = 13, NameEn = "Visa Platinum Card", NameAr = " بطاقة فيزا بلاتينيوم ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 14, Code = 14, NameEn = "Visa Platinum Card", NameAr = " Agrees بطاقة فيزا بلاتينيوم توافق ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 15, Code = 15, NameEn = "Visa Signal Card", NameAr = " بطاقة فيزا سيجنتشر ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 16, Code = 16, NameEn = "Visa Infinite Card", NameAr = " بطاقة فيزا انفينيت ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 17, Code = 17, NameEn = "World Card", NameAr = " بطاقة ماستر كارد وورلد ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 18, Code = 18, NameEn = "Visa Infinite card agrees بطاقة فيزا انفينيت توافق ", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 19, Code = 19, NameEn = "Visa card for French and Royal Netherlands - Platinum Airlines", NameAr = "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - بلاتينيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 20, Code = 20, NameEn = "Visa card for French and Royal Dutch Airlines - Siegencher", NameAr = "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - سيجنتشر", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 21, Code = 21, NameEn = "Visa Infinite card for French and Royal Dutch Airlines", NameAr = "  بطاقة فيزا إنفينيت الخطوط الجوية الفرنسية و الملكية الهولندية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 22, Code = 22, NameEn = "Visa Platinum card approves French and Royal Dutch Airlines", NameAr = " بطاقة فيزا بلاتينيوم توافق الخطوط الجوية الفرنسية و الملكية الهولندية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 23, Code = 23, NameEn = "Visa Siegencher card agrees with French and Royal Dutch Airlines", NameAr = "  بطاقة فيزا سيجنتشر توافق الخطوط الجوية الفرنسية و الملكية الهولندية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 24, Code = 24, NameEn = "Visa Infinite card approves French and Royal Dutch Airlines", NameAr = " بطاقة فيزا إنفينيت توافق الخطوط الجوية الفرنسية و الملكية الهولندية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 25, Code = 25, NameEn = "Property Worker's Salary Card", NameAr = " - Your Wage	بطاقة رواتب العمالة المنزلية - أجرك", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 26, Code = 26, NameEn = "Gold Card", NameAr = " بطاقة الذهبية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 27, Code = 27, NameEn = "Titinium Card", NameAr = " بطاقة التايتينيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 28, Code = 28, NameEn = "Platinum Card", NameAr = " بطاقة البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 29, Code = 29, NameEn = "World Card", NameAr = "  بطاقة وورلد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 30, Code = 30, NameEn = "Platinum Cavalry Card", NameAr = " بطاقة الفرسان البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 31, Code = 31, NameEn = "Riders Visa has a low credit limit of less than 1000", NameAr = "  بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني اقل من ١٠٠٠", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 32, Code = 32, NameEn = "Titanium Hook Card", NameAr = "  بطاقة قطاف تيتانيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 33, Code = 33, NameEn = "Minimum Card", NameAr = " Titanium Hat بطاقة الحد الأدنى قطاف تيتانيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 34, Code = 34, NameEn = "Riders Visa Credit Low Credit Limit over 1000", NameAr = " بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني أكثر من ١٠٠٠", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 35, Code = 35, NameEn = "Mastercard Titanium Credit Card", NameAr = " بطاقة ماستركارد تيتانيوم الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 36, Code = 36, NameEn = "Mastercard Worldalet Credit Card", NameAr = "  بطاقة ماستر كارد ورلدإليت الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 37, Code = 37, NameEn = "Infinite Weather Credit Card", NameAr = "  بطاقة أجواء إنفينيت الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 38, Code = 38, NameEn = "Siegencher's Weather Credit Card", NameAr = "	بطاقة أجواء سيجنتشر الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 39, Code = 39, NameEn = "Platinum Weather Credit Card", NameAr = "  بطاقة أجواء البلاتينية الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 40, Code = 40, NameEn = "Island Infinite credit cards", NameAr = "  بطاقات الجزيرة إنفينبت الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 41, Code = 41, NameEn = "Island's Platinum Credit Cards", NameAr = "	بطاقات الجزيرة البلاتينية الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 42, Code = 42, NameEn = "Island Classic credit cards", NameAr = " بطاقات الجزيرة الكلاسيكية الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 43, Code = 43, NameEn = "Low Credit Limit Currency Card", NameAr = "  بطاقة العملات ذات الحد الائتماني المنخفض", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 44, Code = 45, NameEn = "An ambitious low - credit card", NameAr = "  بطاقة طموح ذات الحد الائتماني المنخفض", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 45, Code = 46, NameEn = "Saab Premier Card", NameAr = " بطاقة ساب بريميير", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 46, Code = 47, NameEn = "Saab UAE Card", NameAr = " بطاقة ساب الإمارات", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 47, Code = 48, NameEn = "Saab Advans Card", NameAr = "  بطاقة ساب أدفانس", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 48, Code = 49, NameEn = "Saab Platinum Card", NameAr = "  بطاقة ساب البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 49, Code = 50, NameEn = "Saab Titanium Card", NameAr = "  بطاقة ساب تيتانيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 50, Code = 51, NameEn = "Sap my card", NameAr = " ساب بطاقتي", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 51, Code = 52, NameEn = "SAP Classic Card", NameAr = "  بطاقة ساب الكلاسيكية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 52, Code = 53, NameEn = "Saab's card did my job.", NameAr = " بطاقة ساب عملتي", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 53, Code = 54, NameEn = "Mastercard Titanium ", NameAr = "ماستركارد تيتانيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 54, Code = 55, NameEn = "Basic Visa * for existing clients", NameAr = " فيزا الأساسية * للعملاء الحاليين", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 55, Code = 56, NameEn = "Mastercard Platinum ", NameAr = "ماستركارد بلاتينيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 56, Code = 57, NameEn = "Visa Platinum * for current customers", NameAr = "  فيزا بلاتينيوم * للعملاء الحاليين", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 57, Code = 58, NameEn = "Platinum Card", NameAr = " بطاقة بلاتينيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 58, Code = 59, NameEn = "Signitcher Card", NameAr = " بطاقة سيجنيتشر", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 59, Code = 60, NameEn = "Infinite Card", NameAr = " بطاقة انفينيت", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 60, Code = 61, NameEn = "Credit cards(monthly resolution)", NameAr = " البطاقات الإئتمانية(حسم شهري)", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 61, Code = 62, NameEn = "Low credit card(shopping)", NameAr = "  بطاقة ائتمانية منخفضة الرصيد(تسوق)", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 62, Code = 63, NameEn = "Low - balance credit card", NameAr = " بطاقة ائتمانية منخفضة الرصيد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 63, Code = 64, NameEn = "Low - balance cavalry card", NameAr = "  بطاقة الفرسان منخفضة الرصيد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 64, Code = 65, NameEn = "Paul's low-balance travel card", NameAr = "	بطاقة سفر بلس منخفضة الرصيد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 65, Code = 66, NameEn = "World Mastercard credit card ", NameAr = " بطاقة وورلد ماستركارد الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 66, Code = 67, NameEn = "Visa Seguncher Credit Card", NameAr = "  بطاقة فيزا سيغنتشر الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 67, Code = 68, NameEn = "World Ellet Mastercard credit card", NameAr = "  بطاقة وورلد إيليت ماستركارد الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 68, Code = 69, NameEn = "Visa Tech Cash Pak Credit Card", NameAr = "  بطاقة فيزا سيغنتشر كاش باك الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 69, Code = 70, NameEn = "Visa Singer Ladies Credit Card", NameAr = "  بطاقة فيزا سيغنتشر الائتمانية للسيدات", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 70, Code = 71, NameEn = "Visa Platinum Credit Card", NameAr = " بطاقة فيزا البلاتينية الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 71, Code = 72, NameEn = "Titanium Credit Card", NameAr = " Mastercard بطاقة تيتانيوم الائتمانية ماستركارد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 72, Code = 73, NameEn = "Pre - payment card", NameAr = "  بطاقة مسبقة الدفع", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 73, Code = 74, NameEn = "Digital Card", NameAr = "  البطاقة الرقمية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 74, Code = 75, NameEn = "Normal(platinum) ", NameAr = "  العادية(بلاتينية)", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 75, Code = 76, NameEn = "The Kingdom(Platinum)", NameAr = "  المملكة(بلاتينية)", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 76, Code = 77, NameEn = "Sony(Platinum)", NameAr = " سوني(بلاتينية)", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 77, Code = 78, NameEn = "Visa Silver Card", NameAr = "  بطاقة فيزا الفضية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 78, Code = 79, NameEn = "Visa Gold Card", NameAr = "  بطاقة فيزا الذهبية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 79, Code = 80, NameEn = "Visa Platinum Card", NameAr = "  بطاقة فيزا البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 80, Code = 81, NameEn = "Visa Seguncher", NameAr = "  فيزا سيغنتشر", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 81, Code = 82, NameEn = "Classic Mastercard Card", NameAr = " بطاقة ماستركارد الكلاسيكية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 82, Code = 83, NameEn = "Mastercard Titanium", NameAr = " ماستركارد تيتانيوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 83, Code = 84, NameEn = "Mastercard Platinum Card", NameAr = "  بطاقة ماستركارد البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 84, Code = 85, NameEn = "World Card", NameAr = "  بطاقة وورلد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 85, Code = 86, NameEn = "Platinum Card", NameAr = " البطاقة البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 86, Code = 87, NameEn = "Visa Silver Credit Card", NameAr = " بطاقة فيزا الفضية الائتمانية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 87, Code = 88, NameEn = "Visa Platinum Card", NameAr = "  بطاقة فيزا البلاتينية", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 88, Code = 89, NameEn = "Visa Seguncher Card", NameAr = " بطاقة فيزا سيغنتشر", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 89, Code = 90, NameEn = "Visa Infinite Card", NameAr = "  بطاقة فيزا انفينيت", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 90, Code = 91, NameEn = "Infinite Card", NameAr = " بطاقة انفينيت", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 91, Code = 92, NameEn = "Signitcher Card", NameAr = " بطاقة سيغنتشر", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 92, Code = 93, NameEn = "Arab World Miles Card", NameAr = " بطاقة أميال العربي ورلد", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 93, Code = 94, NameEn = "Arab Miles Card", NameAr = " بطاقة أميال العربي", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 94, Code = 95, NameEn = "Platinum Card", NameAr = " بطاقة بلاتينوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 95, Code = 96, NameEn = "Titanium Card", NameAr = " بطاقة تيتـانيــوم", IsActive = true });
            builder.Entity<CreditCardsProduct>().HasData(new CreditCardsProduct { Id = 96, Code = 97, NameEn = "Classic Card", NameAr = " and Gold بطاقة كلاسيك ", IsActive = true });

        }

    }
}
