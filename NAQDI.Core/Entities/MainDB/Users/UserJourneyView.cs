

namespace CREDIT.Core.Entities. Users
{
    public class UserJourneyView
    {
        public string Name { get; set; }
        public int ClientId { get; set; }
        public string Mobile { get; set; }
        public int? Age { get; set; }
        public string City { get; set; }
        public int CountOfInquiries { get; set; }
        public int CountOfPreliminaryOffers { get; set; }
        public int CountOfRequests { get; set; }
        public int CountOfApproved { get; set; }
        public int CountOfRejected { get; set; }
        public int CountOfFinalOffers { get; set; }
    }
}
