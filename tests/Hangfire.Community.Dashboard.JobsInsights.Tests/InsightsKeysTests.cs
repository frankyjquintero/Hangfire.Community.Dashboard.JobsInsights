using Hangfire.Community.Dashboard.JobsInsights.Services;
using Xunit;

namespace Hangfire.Community.Dashboard.JobsInsights.Tests
{
    public class InsightsKeysTests
    {
        // The job type from issue #5: "hx:results:" + 92 chars + ":yyyyMMdd" is 112 chars,
        // longer than Hangfire.SqlServer's Hash.Key nvarchar(100).
        private const string LongJobType =
            "Test.MyTestProject.Library.Hangfire.Commands.HangfireCommandsSynchronize.DatabaseMaintenance";

        [Fact]
        public void Results_ShortJobType_KeepsTheOriginalKey()
        {
            Assert.Equal("hx:results:MyApp.Jobs.SendEmail:20261006", InsightsKeys.Results("MyApp.Jobs.SendEmail", "20261006"));
            Assert.Equal("hx:results:MyApp.Jobs.SendEmail", InsightsKeys.Results("MyApp.Jobs.SendEmail"));
        }

        [Fact]
        public void Summary_ShortJobType_KeepsTheOriginalKey()
        {
            Assert.Equal("hx:summary:MyApp.Jobs.SendEmail", InsightsKeys.Summary("MyApp.Jobs.SendEmail"));
        }

        [Fact]
        public void Results_LongJobType_FitsHangfireSqlServerHashKeyLimit()
        {
            string key = InsightsKeys.Results(LongJobType, "20261006");

            Assert.True(key.Length <= InsightsKeys.MaxKeyLength, "results key length is " + key.Length);
            Assert.StartsWith("hx:results:~", key);
            Assert.EndsWith(":20261006", key);
            Assert.NotEqual("hx:results:" + LongJobType + ":20261006", key);
        }

        [Fact]
        public void Summary_LongJobType_FitsHangfireSqlServerHashKeyLimit()
        {
            string key = InsightsKeys.Summary(LongJobType);

            Assert.True(key.Length <= InsightsKeys.MaxKeyLength, "summary key length is " + key.Length);
            Assert.StartsWith("hx:summary:~", key);
            Assert.NotEqual("hx:summary:" + LongJobType, key);
        }

        [Fact]
        public void LongJobType_KeyIsDeterministic_AcrossCalls()
        {
            Assert.Equal(InsightsKeys.Results(LongJobType, "20261006"), InsightsKeys.Results(LongJobType, "20261006"));
            Assert.Equal(InsightsKeys.Summary(LongJobType), InsightsKeys.Summary(LongJobType));
            Assert.Equal(32, InsightsKeys.Fingerprint(LongJobType).Length);
        }

        [Fact]
        public void LongJobTypes_ThatDifferOnlyAtTheEnd_GetDifferentKeys()
        {
            string other = LongJobType + "2";

            Assert.NotEqual(InsightsKeys.Results(LongJobType, "20261006"), InsightsKeys.Results(other, "20261006"));
            Assert.NotEqual(InsightsKeys.Summary(LongJobType), InsightsKeys.Summary(other));
        }

        [Fact]
        public void Results_AndSummary_UseDistinctPrefixesForLongJobTypes()
        {
            string results = InsightsKeys.Results(LongJobType, "20261006");

            Assert.NotEqual(InsightsKeys.Summary(LongJobType), results);
            Assert.False(results.StartsWith("hx:summary:"));
        }
    }
}
