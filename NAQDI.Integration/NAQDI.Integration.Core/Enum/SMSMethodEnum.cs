namespace CREDIT.Integration.Core.Enum
{
    public enum SMSMethodEnum
    {
        RegisterOTP = 0,
        LoginOTP = 1,
        ResendOTP = 2,
        ForgetPassword = 3,
        ResetPassword = 4,
        UpdateUserInfo = 5,
        SubmitFunding = 6,
        LoanDone = 7,
        AwarenessMSG = 8,
        DeleteAccount = 9,
        NewLoginLoc = 10,
        BlockAccount = 11,
        DeleteDevice = 12
    }

    public enum EN_MailMethodsEnum
    {
        ActivationEmail = 1,
        ReactivationEmail = 2,
        ForgetPassword = 3,
        ConfirmPasswordChange = 4,
        DecactivateEmail = 5,
        NewLogin = 6,
        ResendOTP = 7,
        LoanDone = 8,
        SubmittedLoanRequest = 9,
        UpdateUserInfo = 10,
        Complaint = 11,
        AccountLockedOut = 12,
        Awareness = 13,
        NewGeoLocation = 14,
        BlackList = 15,
        EmailActivated = 16,
        BlockAccount = 17,
        DeleteDevice = 18,
        MaxDevicesForUserReached = 19,
        Support = 20,
        EmailMessage = 21,
        AcceptLoanRequest = 22,
        RejectLoanRequest = 23,
        ModifyLoanRequest = 24,
        PendingRequestReminder = 25,
        NewDashboardRequest = 26,
        TicketAssigned = 27,
        TicketClosed = 28,
        EmailChangePassword = 29,
    }
}
