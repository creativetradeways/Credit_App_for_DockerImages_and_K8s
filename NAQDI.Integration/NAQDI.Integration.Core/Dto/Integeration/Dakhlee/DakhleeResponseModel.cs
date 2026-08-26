using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using Serilog;
using System.Globalization;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee
{
    public class DakhleeResponseModel
    {
        public int Id { set; get; }
        public string ClientId { set; get; }
        public int JobSectorCode { set; get; }
        public string EducationCode { set; get; }
        public string CompanyName { set; get; }
        public string JobPosition { set; get; }
        public bool EmployeeStatus { set; get; }
        public decimal Totalcurrentloansdeduction { set; get; }
        public bool IsExpired { set; get; }
        public decimal OtherExpenses { set; get; }
        public bool IsGoverment { get; set; }

        #region GOSI

        public decimal BasicWage { get; set; }
        public string EmployerName { get; set; }
        public decimal HousingAllowance { get; set; }
        public decimal OtherAllowance { get; set; }
        public int WorkingMonths { get; set; }
        public string EmploymentStatus { get; set; }
        #endregion

        #region GOV
        public decimal BasicSalary { get; set; }
        public string PayMonth { set; get; }
        public decimal TotalAllownces { set; get; }
        public decimal TotalDeductions { set; get; }
        public decimal NetSalary { set; get; }
        public DateTime AgencyEmploymentDate { get; set; }

        #endregion

        public decimal CalculatedNetSalary
        {
            get
            {
                decimal salary = 0;
                if (IsGoverment)
                    //salary = BasicWage + HousingAllowance + OtherAllowance;
                    salary = (BasicSalary + TotalAllownces) - TotalDeductions;
                else
                    //salary = NetSalary;
                    salary = (BasicWage + HousingAllowance + OtherAllowance);

                //if (salary == 0)
                //    return Math.Max(BasicWage + HousingAllowance + OtherAllowance, NetSalary);

                return salary;
            }
        }

        public decimal CalculatedBasicSalary
        {
            get
            {
                decimal salary = IsGoverment? BasicSalary: BasicWage;
                return salary;
            }
        }

        public decimal CalculatedGrossSalary
        {
            get
            {
                decimal salary = 0;
                if (IsGoverment)
                    // For government: Gross = BasicSalary + TotalAllownces (before deductions)
                    salary = BasicSalary + TotalAllownces;
                else
                    // For GOSI: Gross = BasicWage + HousingAllowance + OtherAllowance
                    salary = BasicWage + HousingAllowance + OtherAllowance;

                return salary;
            }
        }

        /// <summary>
        /// for eithr Gov or Gosi Employee
        /// </summary>
        /// <param name="minSalary"> provider's credit assessment min accepted salary</param>
        /// <returns></returns>
        public bool SalaryIsAccepted(decimal minSalary)
        {
            decimal calculatedSalary = CalculatedNetSalary;
            bool isAccepted = calculatedSalary > minSalary;
            
            Log.Information("SalaryIsAccepted check for ClientId {ClientId}: " +
                "IsGovernment={IsGovernment}, " +
                "BasicSalary={BasicSalary}, TotalAllownces={TotalAllownces}, TotalDeductions={TotalDeductions}, " +
                "BasicWage={BasicWage}, HousingAllowance={HousingAllowance}, OtherAllowance={OtherAllowance}, " +
                "CalculatedNetSalary={CalculatedNetSalary}, MinSalary={MinSalary}, Result={Result}",
                ClientId, IsGoverment, BasicSalary, TotalAllownces, TotalDeductions,
                BasicWage, HousingAllowance, OtherAllowance, calculatedSalary, minSalary, isAccepted);
            
            return isAccepted;
        }

        public bool WorkingMonthsAccepted(int minWorkingMonths)
        {
            bool isAccepted;
            if (IsGoverment)
            {
                if (AgencyEmploymentDate == default(DateTime))
                {
                    Log.Warning("WorkingMonthsAccepted check for ClientId {ClientId}: AgencyEmploymentDate is default/invalid. Returning false.", ClientId);
                    return false;
                }
                
                double actualDays = DateTime.Now.Subtract(AgencyEmploymentDate).TotalDays;
                double requiredDays = minWorkingMonths * 30;
                isAccepted = actualDays > requiredDays;
                
                Log.Information("WorkingMonthsAccepted check for ClientId {ClientId} (Government): " +
                    "AgencyEmploymentDate={AgencyEmploymentDate}, " +
                    "ActualDays={ActualDays}, RequiredDays={RequiredDays} (MinWorkingMonths={MinWorkingMonths} * 30), " +
                    "Result={Result}",
                    ClientId, AgencyEmploymentDate.ToString("yyyy-MM-dd"), actualDays, requiredDays, minWorkingMonths, isAccepted);
                
                return isAccepted;
			}
			else
            {
                isAccepted = WorkingMonths > minWorkingMonths;
                
                Log.Information("WorkingMonthsAccepted check for ClientId {ClientId} (GOSI): " +
                    "WorkingMonths={WorkingMonths}, MinWorkingMonths={MinWorkingMonths}, Result={Result}",
                    ClientId, WorkingMonths, minWorkingMonths, isAccepted);
                
                return isAccepted;
            }
        }
        public bool DprAccepted(decimal dpr)
        {
			if (IsGoverment)
				return TotalDeductions / (BasicSalary + TotalAllownces) < dpr / 100;
			else
                return true;

            //todo: we don't have deductions of Gosi employee
        }
    }
}