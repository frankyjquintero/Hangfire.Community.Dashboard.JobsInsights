using System;
using System.Security.Cryptography;
using System.Text;

namespace Hangfire.Community.Dashboard.JobsInsights.Services
{
    /// <summary>
    /// Builds the storage keys used for execution results and per-job-type summaries.
    /// Hangfire's SQL Server storage declares the Hash table Key column as nvarchar(100), so a
    /// long job type name (for example one with a deep namespace) pushed keys such as
    /// <c>hx:results:{jobType}:{yyyyMMdd}</c> past 100 characters and every state change failed
    /// to commit with "String or binary data would be truncated". Keys that fit are returned
    /// unchanged; longer ones replace the job type with a stable SHA-256 fingerprint so writes
    /// and reads still agree and the key stays well under the limit.
    /// </summary>
    internal static class InsightsKeys
    {
        internal const int MaxKeyLength = 100;

        public static string Results(string jobType, string dayKey = null)
        {
            string key = string.IsNullOrEmpty(dayKey)
                ? "hx:results:" + jobType
                : "hx:results:" + jobType + ":" + dayKey;
            return ShortenIfNeeded(key, "hx:results:", jobType, dayKey);
        }

        public static string Summary(string jobType)
        {
            string key = "hx:summary:" + jobType;
            return ShortenIfNeeded(key, "hx:summary:", jobType, null);
        }

        private static string ShortenIfNeeded(string key, string prefix, string jobType, string dayKey)
        {
            if (key.Length <= MaxKeyLength)
                return key;

            string shortened = prefix + "~" + Fingerprint(jobType);
            if (!string.IsNullOrEmpty(dayKey))
                shortened += ":" + dayKey;
            return shortened;
        }

        internal static string Fingerprint(string jobType)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(jobType ?? string.Empty));
                StringBuilder builder = new StringBuilder(32);
                for (int i = 0; i < 16; i++)
                    builder.Append(hash[i].ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
