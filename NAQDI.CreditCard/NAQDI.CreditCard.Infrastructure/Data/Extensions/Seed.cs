using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NAQDI.CreditCard.Core.Entities.CreditCard.Lookups;
using NAQDI.CreditCard.Core.Entities.CreditCard.Lookups;
using Org.BouncyCastle.Tsp;
using StackExchange.Redis;
using static StackExchange.Redis.Role;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text.RegularExpressions;

namespace NAQDI.CreditCard.Infrastructure.Data.Extensions
{
    public static class SeedData
    {
        public static void AddSeedData(this ModelBuilder builder)
        {
            builder.Entity<Gender>().HasData(new Gender { Id = 1, Code = "M", NameEn = "Male", NameAr = "ذكر", IsActive = true });
            builder.Entity<Gender>().HasData(new Gender { Id = 2, Code = "F", NameEn = "Female", NameAr = "انثى", IsActive = true });

            builder.Entity<ClientIdType>().HasData(new ClientIdType { Id = 1, Code = 1, NameEn = "Citizen", NameAr = "مواطن", IsActive = true });
            builder.Entity<ClientIdType>().HasData(new ClientIdType { Id = 2, Code = 2, NameEn = "Resident", NameAr = "مقيم", IsActive = true });
            builder.Entity<ClientIdType>().HasData(new ClientIdType { Id = 3, Code = 3, NameEn = "Company", NameAr = "شركة", IsActive = true });

            builder.Entity<ProductType>().HasData(new ProductType { Id = 1, Code = 1, NameEn = "Personal Loans", NameAr = "القروض الشخصية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 2, Code = 2, NameEn = "Property Loans", NameAr = "القروض السكنية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 3, Code = 3, NameEn = "Car Loans", NameAr = "قروض السيارات", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 4, Code = 4, NameEn = "Credit Cards", NameAr = "البطاقة الائتمانية", IsActive = true });
            builder.Entity<ProductType>().HasData(new ProductType { Id = 5, Code = 5, NameEn = "Point Of Sales", NameAr = "نقاط بيع", IsActive = true });


            builder.Entity<JobSector>().HasData(new JobSector { Id = 1, Code = 1, NameEn = "Goverment", NameAr = "حطومى", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 2, Code = 2, NameEn = "Private", NameAr = "خاص", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 3, Code = 3, NameEn = "Military", NameAr = "عسكرى", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 4, Code = 4, NameEn = "Retired", NameAr = "متقاعد", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 5, Code = 5, NameEn = "Officer", NameAr = "ضابط", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 6, Code = 6, NameEn = "Banker", NameAr = "موظف بنك", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 7, Code = 7, NameEn = "Corporation", NameAr = "مؤسسة", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 8, Code = 8, NameEn = "Student", NameAr = "طالب", IsActive = true });
            builder.Entity<JobSector>().HasData(new JobSector { Id = 9, Code = 9, NameEn = "Other", NameAr = "أخرى", IsActive = true });


            builder.Entity<LoanType>().HasData(new LoanType { Id = 1, Code = 1, NameEn = "Tawarruq", NameAr = "تورق", IsActive = true });
            builder.Entity<LoanType>().HasData(new LoanType { Id = 2, Code = 2, NameEn = "Murabaha", NameAr = "مرابحة", IsActive = true });


            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 1, Code = 1, NameEn = "owned", NameAr = "ملك", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 2, Code = 2, NameEn = "rent", NameAr = "ايجار", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 3, Code = 3, NameEn = "With others", NameAr = "مع اخرين", IsActive = true });
            builder.Entity<DwellingType>().HasData(new DwellingType { Id = 4, Code = 4, NameEn = "Housing from the employer", NameAr = "سكن من جهة العمل", IsActive = true });


            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 1, Id = 1, NameEn = "Statement of account for last 6 months", NameAr = "كشف حساب لاخر 6 شهور", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 2, Id = 2, NameEn = "Salary introduction letter", NameAr = "خطاب تعريف راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 3, Id = 3, NameEn = "Salary transfer letter", NameAr = "خطاب تحويل راتب", IsActive = true });
            builder.Entity<AttachmentFormat>().HasData(new AttachmentFormat { Code = 5, Id = 4, NameEn = "Other", NameAr = "اخرى", IsActive = true });

            builder.Entity<Education>().HasData(new Education { Id = 1, Code = 1, NameEn = "None", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 2, Code = 2, NameEn = "Primary", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 3, Code = 3, NameEn = "Secondary", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 4, Code = 4, NameEn = "Academic", NameAr = "لا يوجد", IsActive = true });
            builder.Entity<Education>().HasData(new Education { Id = 5, Code = 5, NameEn = "High Education", NameAr = "لا يوجد", IsActive = true });


            builder.Entity<Nationality>().HasData(new Nationality { Id = 1, Code = 101, NameEn = "ARAB EMIRATES", NameAr = "الامارات العربية", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality { Id = 2, Code = 102, NameEn = "JORDAN", NameAr = "الاردن", IsActive = true });
            builder.Entity<Nationality>().HasData(new Nationality { Id = 3, Code = 103, NameEn = "Bahrain", NameAr = "البحرين", IsActive = true });

            builder.Entity<City>().HasData(new City { Id = 1, Code = 1, ArabicRegion = "منطقة الرياض", EnglishRegion = "RIYADH REGION", NameEn = "RIYADH", NameAr = "الرياض ", IsActive = true });
            builder.Entity<City>().HasData(new City { Id = 2, Code = 2, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION ", NameEn = "JEDDAH", NameAr = "جدة", IsActive = true });
            builder.Entity<City>().HasData(new City { Id = 3, Code = 3, ArabicRegion = "منطقة مكة المكرمة", EnglishRegion = "MAKKAH REGION", NameEn = "MAKKAH", NameAr = "مكه", IsActive = true });

            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 1, Code = 1, NameEn = "Single Male", NameAr = "اعزب ", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 2, Code = 2, NameEn = "Married Male ", NameAr = "متزوج", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 3, Code = 3, NameEn = "Single Female", NameAr = " غير متزوجة", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 4, Code = 4, NameEn = "Married Female", NameAr = "متزوجة ", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 5, Code = 5, NameEn = "Divorced Female", NameAr = "مطلقة", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 6, Code = 6, NameEn = "Widowed Female", NameAr = "ارمله", IsActive = true });
            builder.Entity<SocialStatus>().HasData(new SocialStatus { Id = 7, Code = 7, NameEn = "Other", NameAr = "اخرى", IsActive = true });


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
