using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Departments;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Auth.Infrastructure.Data.Extensions
{
    public static class SeedData
    {
        public static void AddSeedData(this ModelBuilder builder)
        {
            builder.Entity<TicketType>().HasData(new TicketType { Id = 1, Code = 1, NameEn = "Unable to download files", NameAr = "تعذر تنزيل الملفات", IsActive = true });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 2, Code = 2, NameEn = "Unable to get quotations", NameAr = "تعذر الحصول على العروض", IsActive = true });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 3, Code = 3, NameEn = "OTP issue", NameAr = "مشاكل رسائل التحقق", IsActive = true });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 4, Code = 4, NameEn = "Account issue", NameAr = "مشاكل الحساب", IsActive = true });

            builder.Entity<UserType>().HasData(new UserType { Id = 1, Name = "Credit User", NameAr = "مستخدم كردت", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 2, Name = "Credit Admin User", NameAr = "مدير النظام بكردت", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 3, Name = "Provider Admin User", NameAr = "مدير النظام للجهة التمويلية", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 4, Name = "Provider User", NameAr = "مستخدم بالجهة التمويلية", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 5, Name = "Finance User", NameAr = "مستخدم قسم المالية", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 6, Name = "Provider Sales Manager User", NameAr = "مدير مبيعات", IsActive = true });
            builder.Entity<UserType>().HasData(new UserType { Id = 7, Name = "Provider Sales Employee User", NameAr = "موظف مبيعات", IsActive = true });

            // ✅ Seed Identity Roles
            builder.Entity<ApplicationRole<string>>().HasData(
                new ApplicationRole<string>
                {
                    Id = "1",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = false,
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR",
                },
                new ApplicationRole<string>
                {
                    Id = "2",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = true,
                    Name = "Business Development Department Manager",
                    NormalizedName = "BUSINESS DEVELOPMENT DEPARTMENT MANAGER",
                },
                new ApplicationRole<string>
                {
                    Id = "3",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = true,
                    Name = "Finance Department Manager",
                    NormalizedName = "FINANCE DEPARTMENT MANAGER",
                },
                new ApplicationRole<string>
                {
                    Id = "4",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = true,
                    Name = "Customer Service Department Manager",
                    NormalizedName = "CUSTOMER SERVICE DEPARTMENT MANAGER",

                },

                new ApplicationRole<string>
                {
                    Id = "5",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = false,
                    Name = "Finance Department User",
                    NormalizedName = "FINANCE DEPARTMENT USER",

                },
                new ApplicationRole<string>
                {
                    Id = "6",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = false,
                    Name = "Business Development Department User",
                    NormalizedName = "BUSINESS DEVELOPMENT DEPARTMENT USER",

                },
                new ApplicationRole<string>
                {
                    Id = "7",
                    CreateUserName = "System",
                    CreateDate = DateTime.Now,
                    IsDeleted = false,
                    IsAdmin = false,
                    Name = "Customer Service Department User",
                    NormalizedName = "CUSTOMER SERVICE DEPARTMENT USER",

                }
            );


            builder.Entity<IdentityRoleClaim<string>>().HasData(

            /*  Role 1  */
            new IdentityRoleClaim<string> { Id = 1, RoleId = "1", ClaimType = "Permission", ClaimValue = "/dashboard" },
            new IdentityRoleClaim<string> { Id = 2, RoleId = "1", ClaimType = "Permission", ClaimValue = "/adduser" },
            new IdentityRoleClaim<string> { Id = 3, RoleId = "1", ClaimType = "Permission", ClaimValue = "/userdata" },
            new IdentityRoleClaim<string> { Id = 4, RoleId = "1", ClaimType = "Permission", ClaimValue = "/usertickets" },
            new IdentityRoleClaim<string> { Id = 5, RoleId = "1", ClaimType = "Permission", ClaimValue = "/invoices" },
            new IdentityRoleClaim<string> { Id = 6, RoleId = "1", ClaimType = "Permission", ClaimValue = "/emails" },
            new IdentityRoleClaim<string> { Id = 7, RoleId = "1", ClaimType = "Permission", ClaimValue = "/sms" },
            new IdentityRoleClaim<string> { Id = 8, RoleId = "1", ClaimType = "Permission", ClaimValue = "/providers" },
            new IdentityRoleClaim<string> { Id = 9, RoleId = "1", ClaimType = "Permission", ClaimValue = "/commissioncalculator" },
            new IdentityRoleClaim<string> { Id = 10, RoleId = "1", ClaimType = "Permission", ClaimValue = "/complaintslist" },
            new IdentityRoleClaim<string> { Id = 11, RoleId = "1", ClaimType = "Permission", ClaimValue = "/FinancingContractsReport" },
            new IdentityRoleClaim<string> { Id = 12, RoleId = "1", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportSubmitted" },
            new IdentityRoleClaim<string> { Id = 13, RoleId = "1", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportRejected" },
            new IdentityRoleClaim<string> { Id = 14, RoleId = "1", ClaimType = "Permission", ClaimValue = "/ActivitiesClassificationsReport" },
            new IdentityRoleClaim<string> { Id = 15, RoleId = "1", ClaimType = "Permission", ClaimValue = "/RevenueFeeCommissionReport" },
            new IdentityRoleClaim<string> { Id = 16, RoleId = "1", ClaimType = "Permission", ClaimValue = "/RequestsReport" },
            new IdentityRoleClaim<string> { Id = 17, RoleId = "1", ClaimType = "Permission", ClaimValue = "/UserJourneyReport" },
            new IdentityRoleClaim<string> { Id = 18, RoleId = "1", ClaimType = "Permission", ClaimValue = "/RptInvPopup" },
            new IdentityRoleClaim<string> { Id = 19, RoleId = "1", ClaimType = "Permission", ClaimValue = "/financeuserslist" },

            /*  Role 2  */
            new IdentityRoleClaim<string> { Id = 20, RoleId = "2", ClaimType = "Permission", ClaimValue = "/dashboard" },
            new IdentityRoleClaim<string> { Id = 21, RoleId = "2", ClaimType = "Permission", ClaimValue = "/adduser" },
            new IdentityRoleClaim<string> { Id = 22, RoleId = "2", ClaimType = "Permission", ClaimValue = "/userdata" },
            new IdentityRoleClaim<string> { Id = 23, RoleId = "2", ClaimType = "Permission", ClaimValue = "/emails" },
            new IdentityRoleClaim<string> { Id = 24, RoleId = "2", ClaimType = "Permission", ClaimValue = "/sms" },
            new IdentityRoleClaim<string> { Id = 25, RoleId = "2", ClaimType = "Permission", ClaimValue = "/providers" },
            new IdentityRoleClaim<string> { Id = 26, RoleId = "2", ClaimType = "Permission", ClaimValue = "/commissioncalculator" },
            new IdentityRoleClaim<string> { Id = 27, RoleId = "2", ClaimType = "Permission", ClaimValue = "/FinancingContractsReport" },
            new IdentityRoleClaim<string> { Id = 28, RoleId = "2", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportSubmitted" },
            new IdentityRoleClaim<string> { Id = 29, RoleId = "2", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportRejected" },
            new IdentityRoleClaim<string> { Id = 30, RoleId = "2", ClaimType = "Permission", ClaimValue = "/ActivitiesClassificationsReport" },
            new IdentityRoleClaim<string> { Id = 31, RoleId = "2", ClaimType = "Permission", ClaimValue = "/RevenueFeeCommissionReport" },
            new IdentityRoleClaim<string> { Id = 32, RoleId = "2", ClaimType = "Permission", ClaimValue = "/RequestsReport" },
            new IdentityRoleClaim<string> { Id = 33, RoleId = "2", ClaimType = "Permission", ClaimValue = "/UserJourneyReport" },
            new IdentityRoleClaim<string> { Id = 34, RoleId = "2", ClaimType = "Permission", ClaimValue = "/RptInvPopup" },
            new IdentityRoleClaim<string> { Id = 35, RoleId = "2", ClaimType = "Permission", ClaimValue = "/usertickets" },

            /*  Role 3  */
            new IdentityRoleClaim<string> { Id = 36, RoleId = "3", ClaimType = "Permission", ClaimValue = "/commissioncalculator" },
            new IdentityRoleClaim<string> { Id = 37, RoleId = "3", ClaimType = "Permission", ClaimValue = "/invoices" },
            new IdentityRoleClaim<string> { Id = 38, RoleId = "3", ClaimType = "Permission", ClaimValue = "/RevenueFeeCommissionReport" },
            new IdentityRoleClaim<string> { Id = 39, RoleId = "3", ClaimType = "Permission", ClaimValue = "/RptInvPopup" },
            new IdentityRoleClaim<string> { Id = 40, RoleId = "3", ClaimType = "Permission", ClaimValue = "/usertickets" },
          
            /*  Role 4  */
            new IdentityRoleClaim<string> { Id = 41, RoleId = "4", ClaimType = "Permission", ClaimValue = "/usertickets" },
            new IdentityRoleClaim<string> { Id = 42, RoleId = "4", ClaimType = "Permission", ClaimValue = "/complaintslist" },

            /*  Role 5  */
            new IdentityRoleClaim<string> { Id = 43, RoleId = "5", ClaimType = "Permission", ClaimValue = "/dashboard" },
            new IdentityRoleClaim<string> { Id = 44, RoleId = "5", ClaimType = "Permission", ClaimValue = "/adduser" },
            new IdentityRoleClaim<string> { Id = 45, RoleId = "5", ClaimType = "Permission", ClaimValue = "/userdata" },
            new IdentityRoleClaim<string> { Id = 46, RoleId = "5", ClaimType = "Permission", ClaimValue = "/usertickets" },
            new IdentityRoleClaim<string> { Id = 47, RoleId = "5", ClaimType = "Permission", ClaimValue = "/invoices" },
            new IdentityRoleClaim<string> { Id = 48, RoleId = "5", ClaimType = "Permission", ClaimValue = "/emails" },
            new IdentityRoleClaim<string> { Id = 49, RoleId = "5", ClaimType = "Permission", ClaimValue = "/sms" },
            new IdentityRoleClaim<string> { Id = 50, RoleId = "5", ClaimType = "Permission", ClaimValue = "/providers" },
            new IdentityRoleClaim<string> { Id = 51, RoleId = "5", ClaimType = "Permission", ClaimValue = "/commissioncalculator" },
            new IdentityRoleClaim<string> { Id = 52, RoleId = "5", ClaimType = "Permission", ClaimValue = "/complaintslist" },
            new IdentityRoleClaim<string> { Id = 53, RoleId = "5", ClaimType = "Permission", ClaimValue = "/FinancingContractsReport" },
            new IdentityRoleClaim<string> { Id = 54, RoleId = "5", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportSubmitted" },
            new IdentityRoleClaim<string> { Id = 55, RoleId = "5", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportRejected" },
            new IdentityRoleClaim<string> { Id = 56, RoleId = "5", ClaimType = "Permission", ClaimValue = "/ActivitiesClassificationsReport" },
            new IdentityRoleClaim<string> { Id = 57, RoleId = "5", ClaimType = "Permission", ClaimValue = "/RevenueFeeCommissionReport" },
            new IdentityRoleClaim<string> { Id = 58, RoleId = "5", ClaimType = "Permission", ClaimValue = "/RequestsReport" },
            new IdentityRoleClaim<string> { Id = 59, RoleId = "5", ClaimType = "Permission", ClaimValue = "/UserJourneyReport" },
            new IdentityRoleClaim<string> { Id = 60, RoleId = "5", ClaimType = "Permission", ClaimValue = "/RptInvPopup" },

            /*  Role 6  */
            new IdentityRoleClaim<string> { Id = 61, RoleId = "6", ClaimType = "Permission", ClaimValue = "/dashboard" },
            new IdentityRoleClaim<string> { Id = 62, RoleId = "6", ClaimType = "Permission", ClaimValue = "/adduser" },
            new IdentityRoleClaim<string> { Id = 63, RoleId = "6", ClaimType = "Permission", ClaimValue = "/userdata" },
            new IdentityRoleClaim<string> { Id = 64, RoleId = "6", ClaimType = "Permission", ClaimValue = "/emails" },
            new IdentityRoleClaim<string> { Id = 65, RoleId = "6", ClaimType = "Permission", ClaimValue = "/sms" },
            new IdentityRoleClaim<string> { Id = 66, RoleId = "6", ClaimType = "Permission", ClaimValue = "/providers" },
            new IdentityRoleClaim<string> { Id = 67, RoleId = "6", ClaimType = "Permission", ClaimValue = "/commissioncalculator" },
            new IdentityRoleClaim<string> { Id = 68, RoleId = "6", ClaimType = "Permission", ClaimValue = "/FinancingContractsReport" },
            new IdentityRoleClaim<string> { Id = 69, RoleId = "6", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportSubmitted" },
            new IdentityRoleClaim<string> { Id = 70, RoleId = "6", ClaimType = "Permission", ClaimValue = "/FinanceApplicationsReportRejected" },
            new IdentityRoleClaim<string> { Id = 71, RoleId = "6", ClaimType = "Permission", ClaimValue = "/ActivitiesClassificationsReport" },
            new IdentityRoleClaim<string> { Id = 72, RoleId = "6", ClaimType = "Permission", ClaimValue = "/RevenueFeeCommissionReport" },
            new IdentityRoleClaim<string> { Id = 73, RoleId = "6", ClaimType = "Permission", ClaimValue = "/RequestsReport" },
            new IdentityRoleClaim<string> { Id = 74, RoleId = "6", ClaimType = "Permission", ClaimValue = "/UserJourneyReport" },
            new IdentityRoleClaim<string> { Id = 75, RoleId = "6", ClaimType = "Permission", ClaimValue = "/RptInvPopup" },
            new IdentityRoleClaim<string> { Id = 76, RoleId = "6", ClaimType = "Permission", ClaimValue = "/usertickets" },

            /*  Role 7  */
            new IdentityRoleClaim<string> { Id = 77, RoleId = "7", ClaimType = "Permission", ClaimValue = "/usertickets" },
            new IdentityRoleClaim<string> { Id = 78, RoleId = "7", ClaimType = "Permission", ClaimValue = "/complaintslist" },

            /*  change password  */
            new IdentityRoleClaim<string> { Id = 79, RoleId = "1", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 80, RoleId = "2", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 81, RoleId = "3", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 82, RoleId = "4", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 83, RoleId = "5", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 84, RoleId = "6", ClaimType = "Permission", ClaimValue = "/changepassword" },
            new IdentityRoleClaim<string> { Id = 85, RoleId = "7", ClaimType = "Permission", ClaimValue = "/changepassword" },

            /*  Customer Invoices  */
            new IdentityRoleClaim<string> { Id = 86, RoleId = "1", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 87, RoleId = "2", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 88, RoleId = "3", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 89, RoleId = "4", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 90, RoleId = "5", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 91, RoleId = "6", ClaimType = "Permission", ClaimValue = "/customerinvoices" },
            new IdentityRoleClaim<string> { Id = 92, RoleId = "7", ClaimType = "Permission", ClaimValue = "/customerinvoices" },

            /*  Finance Report 1 */
            new IdentityRoleClaim<string> { Id = 93, RoleId = "1", ClaimType = "Permission", ClaimValue = "/FinanceRequestsReport" },
            new IdentityRoleClaim<string> { Id = 94, RoleId = "3", ClaimType = "Permission", ClaimValue = "/FinanceRequestsReport" },
            new IdentityRoleClaim<string> { Id = 95, RoleId = "5", ClaimType = "Permission", ClaimValue = "/FinanceRequestsReport" },

            /* Customer Fees*/
            new IdentityRoleClaim<string> { Id = 96, RoleId = "1", ClaimType = "Permission", ClaimValue = "/customerfees" },
            new IdentityRoleClaim<string> { Id = 97, RoleId = "3", ClaimType = "Permission", ClaimValue = "/customerfees" },
            new IdentityRoleClaim<string> { Id = 99, RoleId = "5", ClaimType = "Permission", ClaimValue = "/customerfees" },

            /* New Provider*/
            new IdentityRoleClaim<string> { Id = 100, RoleId = "1", ClaimType = "Permission", ClaimValue = "/addprovider" },
            new IdentityRoleClaim<string> { Id = 101, RoleId = "2", ClaimType = "Permission", ClaimValue = "/addprovider" },
            new IdentityRoleClaim<string> { Id = 102, RoleId = "6", ClaimType = "Permission", ClaimValue = "/addprovider" },
            new IdentityRoleClaim<string> { Id = 103, RoleId = "3", ClaimType = "Permission", ClaimValue = "/financeuserslist" },

            /*  Finance Report 2 */
            new IdentityRoleClaim<string> { Id = 104, RoleId = "1", ClaimType = "Permission", ClaimValue = "/CustomerFeeReport" },
            new IdentityRoleClaim<string> { Id = 105, RoleId = "3", ClaimType = "Permission", ClaimValue = "/CustomerFeeReport" },
            new IdentityRoleClaim<string> { Id = 106, RoleId = "5", ClaimType = "Permission", ClaimValue = "/CustomerFeeReport" }

            );

            //Departments
            builder.Entity<Department>().HasData(
                    new Department
                    {
                        Id = 1,
                        Code = 101,
                        NameAr = "قسم الإدارة",
                        NameEn = "Administrator Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 2,
                        Code = 102,
                        NameAr = "قسم تطوير الأعمال",
                        NameEn = "Business Development Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 3,
                        Code = 103,
                        NameAr = "قسم المالية",
                        NameEn = "Finance Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 4,
                        Code = 104,
                        NameAr = "قسم خدمة العملاء",
                        NameEn = "Customer Service Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 5,
                        Code = 105,
                        NameAr = "القسم الفني",
                        NameEn = "Technical Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 6,
                        Code = 106,
                        NameAr = "قسم ضمان الجودة",
                        NameEn = "Quality Assurance Department",
                        IsActive = true
                    },
                    new Department
                    {
                        Id = 7,
                        Code = 107,
                        NameAr = "إدارة الالتزام",
                        NameEn = "Compliance Department",
                        IsActive = true
                    }
                );

            //Ticket Source
            builder.Entity<UserTicketSource>().HasData(
            new UserTicketSource
            {
                Id = 1,
                Code = 201,
                NameAr = "تطبيق",
                NameEn = "App",
                IsActive = true
            },
            new UserTicketSource
            {
                Id = 2,
                Code = 202,
                NameAr = "داخلي",
                NameEn = "Internal",
                IsActive = true
            },
            new UserTicketSource
            {
                Id = 3,
                Code = 203,
                NameAr = "بوابة الويب",
                NameEn = "Web",
                IsActive = true
            }
            );

            //TicketStatus
            builder.Entity<UserTicketStatus>().HasData(
            new UserTicketStatus
            {
                Id = 1,
                Code = 1,
                NameAr = "مفتوح",
                NameEn = "Opened",
                IsActive = true
            },
            new UserTicketStatus
            {
                Id = 2,
                Code = 2,
                NameAr = "مخصص",
                NameEn = "Assigned",
                IsActive = true
            },
            new UserTicketStatus
            {
                Id = 3,
                Code = 3,
                NameAr = "قيد التنفيذ",
                NameEn = "In Progress",
                IsActive = true
            },
            new UserTicketStatus
            {
                Id = 4,
                Code = 4,
                NameAr = "قيد المراجعة",
                NameEn = "Pending Review",
                IsActive = true
            },
            new UserTicketStatus
            {
                Id = 5,
                Code = 5,
                NameAr = "تم الحل",
                NameEn = "Resolved",
                IsActive = true
            },
            new UserTicketStatus
            {
                Id = 6,
                Code = 6,
                NameAr = "مغلق",
                NameEn = "Closed",
                IsActive = true
            }
             );

            //Ticket Priority
            builder.Entity<UserTicketPriority>().HasData(
            new UserTicketPriority
            {
                Id = 1,
                Code = 1,
                NameAr = "منخفض",
                NameEn = "Low",
                IsActive = true
            },
            new UserTicketPriority
            {
                Id = 2,
                Code = 2,
                NameAr = "متوسط",
                NameEn = "Medium",
                IsActive = true
            },
            new UserTicketPriority
            {
                Id = 3,
                Code = 3,
                NameAr = "عالي",
                NameEn = "High",
                IsActive = true
            }
        );




        }
    }
}