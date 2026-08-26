using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.EmployerInfo
{
    public class EmployerInfoCalc
    {
        public EmployerInfoOutputDto CalculateEmployerInfo(EmployerInfoInputDto input)
        {
            EmployerInfoOutputDto output = new EmployerInfoOutputDto();

            output.GrossSalary = GetGrossSalary(input);
            output.ServiceDaysLength = (DateTime.Now - input.JoinDate).Days;
            output.AgeInYear = GetAge(input.DOB);
            decimal NetSalaryApprox = GetNetSalaryApprox(input);
            output.Deductions = GetGosiDeductions(input);
            output.NetSalary = output.GrossSalary - output.Deductions;

            return output;
        }

        private static decimal GetGosiDeductions(EmployerInfoInputDto input)
        {
            if (!input.isSaudi)
                return 0;

            JobSectorEnum jobSector = (JobSectorEnum)input.JobSectorId;

            if (jobSector != JobSectorEnum.Military &&
                jobSector != JobSectorEnum.Government &&
                jobSector != JobSectorEnum.Private &&
                jobSector != JobSectorEnum.QuasiGovernmental)
                return 0;

            decimal ratio = abdullaDictionaries.gosiDeductionRatio.GetValueOrDefault(jobSector);
            return (input.BasicWage + input.HousingAllowance) * ratio;
        }

        private static decimal GetNetSalaryApprox(EmployerInfoInputDto input)
        {
            return input.MonthlySupportAmount * 0.25m;
        }

        private static decimal GetAge(DateTime dOB)
        {
            DateTime today = DateTime.Today;
            int monthsDifference = (today.Year - dOB.Year) * 12 + today.Month - dOB.Month;
            return monthsDifference / 12m;
        }

        private static decimal GetGrossSalary(EmployerInfoInputDto input)
        {
            return input.BasicWage + input.HousingAllowance +
                input.TransAllowance + input.OtherAllowance + input.NetAdditionalIncome / 12 + input.MonthlySupportAmount;
        }
    }
}
