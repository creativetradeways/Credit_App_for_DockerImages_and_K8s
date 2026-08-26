

namespace CREDIT.Integration.Application.Services.Simah
{
    /// <summary>
    /// Parses ciSummary (payment status for last 24 months) from SIMAH reports into delinquency buckets.
    /// Uses official SIMAH payment status lookup codes (0-6, W, R, N, Q, C, M, F, D, V).
    /// </summary>
    public class DelinquencyBucketParser
    {
        /// <summary>
        /// Parses payment status summaries from multiple credit instruments into delinquency bucket counts.
        /// </summary>
        /// <param name="paymentStatusSummaries">List of ciSummary strings (up to 24 characters, latest month on left)</param>
        /// <returns>DelinquencyBucketData with counts and time-based tracking</returns>
        public static DelinquencyBucketData ParseDelinquencyBuckets(List<string> paymentStatusSummaries)
        {
            if (paymentStatusSummaries == null || !paymentStatusSummaries.Any())
            {
                return new DelinquencyBucketData();
            }

            var result = new DelinquencyBucketData
            {
                BucketOccurrencesByMonth = new Dictionary<int, List<int>>()
            };

            // Initialize all 24 months
            for (int month = 0; month < 24; month++)
            {
                result.BucketOccurrencesByMonth[month] = new List<int>();
            }

            // Process each credit instrument's payment status summary
            foreach (var summary in paymentStatusSummaries)
            {
                if (string.IsNullOrWhiteSpace(summary))
                    continue;

                // Parse each month (left to right = most recent to oldest)
                for (int monthIndex = 0; monthIndex < Math.Min(24, summary.Length); monthIndex++)
                {
                    char statusChar = summary[monthIndex];
                    if (statusChar == ' ' || statusChar == '\0')
                        continue;

                    int? bucket = ParseStatusToBucket(statusChar.ToString());
                    if (bucket.HasValue)
                    {
                        result.BucketOccurrencesByMonth[monthIndex].Add(bucket.Value);

                        // Update total counts
                        switch (bucket.Value)
                        {
                            case 1:
                                result.Bucket1Count++;
                                break;
                            case 2:
                                result.Bucket2Count++;
                                break;
                            case 3:
                                result.Bucket3Count++;
                                break;
                            case 4:
                                result.Bucket4PlusCount++;
                                break;
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Parses a single SIMAH payment status code to a delinquency bucket.
        /// Based on official SIMAH 'paymentstatuses' lookup (BureauStream V2.0 Tables).
        /// </summary>
        /// <param name="status">Single-character SIMAH payment status code</param>
        /// <returns>Bucket number (1-4) or null if not delinquent</returns>
        private static int? ParseStatusToBucket(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return null;

            status = status.ToUpper().Trim();

            switch (status)
            {
                // Not delinquent — no bucket
                case "0":  // Payment on time
                case "N":  // New Product (not yet activated)
                case "Q":  // No transactions this cycle
                case "C":  // Closed Product
                case "M":  // No data/update provided this cycle
                case "F":  // Due amount paid in full
                case "D":  // Deferred Payment
                case "V":  // Vacation Deferred Payment
                    return null;

                // Bucket 1: 1-30 days overdue
                case "1":
                    return 1;

                // Bucket 2: 31-60 days overdue
                case "2":
                    return 2;

                // Bucket 3: 61-90 days overdue
                case "3":
                    return 3;

                // Bucket 4+: 91+ days overdue
                case "4":  // 91-120 days overdue
                case "5":  // 121-150 days overdue
                case "6":  // 151-180 days overdue
                case "W":  // Default Product (more than 180 days)
                case "R":  // More than 180 days overdue
                    return 4;

                default:
                    Serilog.Log.Warning("DelinquencyBucketParser: Unknown SIMAH payment status code '{StatusCode}'", status);
                    return null;
            }
        }
    }

    /// <summary>
    /// Data structure containing delinquency bucket counts and time-based tracking.
    /// </summary>
    public class DelinquencyBucketData
    {
        /// <summary>
        /// Total count of accounts in Bucket 1 (1-30 days past due) across all instruments
        /// </summary>
        public int Bucket1Count { get; set; }

        /// <summary>
        /// Total count of accounts in Bucket 2 (31-60 days past due) across all instruments
        /// </summary>
        public int Bucket2Count { get; set; }

        /// <summary>
        /// Total count of accounts in Bucket 3 (61-90 days past due) across all instruments
        /// </summary>
        public int Bucket3Count { get; set; }

        /// <summary>
        /// Total count of accounts in Bucket 4+ (91+ days past due) across all instruments
        /// </summary>
        public int Bucket4PlusCount { get; set; }

        /// <summary>
        /// Time-based tracking: Key = Month index (0 = most recent, 23 = oldest), Value = List of bucket numbers that occurred in that month
        /// </summary>
        public Dictionary<int, List<int>> BucketOccurrencesByMonth { get; set; }

        /// <summary>
        /// Checks if a specific bucket occurred in the past N months.
        /// </summary>
        /// <param name="bucket">Bucket number (1-4)</param>
        /// <param name="months">Number of months to check (e.g., 1, 3, 12)</param>
        /// <returns>True if bucket occurred at least once in the specified time period</returns>
        public bool HasBucketInPastMonths(int bucket, int months)
        {
            if (BucketOccurrencesByMonth == null)
                return false;

            for (int month = 0; month < Math.Min(months, 24); month++)
            {
                if (BucketOccurrencesByMonth.ContainsKey(month) &&
                    BucketOccurrencesByMonth[month].Contains(bucket))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the count of occurrences of a specific bucket in the past N months.
        /// </summary>
        /// <param name="bucket">Bucket number (1-4)</param>
        /// <param name="months">Number of months to check (e.g., 1, 3, 12)</param>
        /// <returns>Count of occurrences</returns>
        public int GetBucketCountInPastMonths(int bucket, int months)
        {
            if (BucketOccurrencesByMonth == null)
                return 0;

            int count = 0;
            for (int month = 0; month < Math.Min(months, 24); month++)
            {
                if (BucketOccurrencesByMonth.ContainsKey(month) &&
                    BucketOccurrencesByMonth[month].Contains(bucket))
                {
                    count += BucketOccurrencesByMonth[month].Count(b => b == bucket);
                }
            }

            return count;
        }
    }
}
