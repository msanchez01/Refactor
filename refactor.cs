using System;
using System.Linq;
using System.Collections.Generic;

namespace RefactoringInterview
{
    // This is a simplified version of a real production class
    // The candidate should identify issues and propose refactoring solutions
    public class PaymentHelper
    {
        public const string AssistantPolicyShared = "shared";
        public const string AssistantPolicyProvider = "provider";
        public const string AssistantPolicyTogetherhood = "togetherhood";

        public static decimal CalculateInstructorPayment(
            CourseInfo course,
            SessionInfo session,
            string assistantPolicy,
            decimal baseAmount,
            decimal assistantPay,
            decimal spaceFee,
            decimal providerTakeRate,
            decimal punctualityMultiplier)
        {
            // Multiple calculation approaches based on policy
            var defaultEquation = (baseAmount - spaceFee) * providerTakeRate * punctualityMultiplier;

            switch (assistantPolicy)
            {
                case "shared":
                    return (baseAmount - assistantPay - spaceFee) * providerTakeRate * punctualityMultiplier;
                case "provider":
                    return defaultEquation - assistantPay;
                case "togetherhood":
                    return defaultEquation;
                case "etc etc etc":
                    return 0; // Assume potentially more payment scenarios in the future.
                default:
                    // Defaulting to shared calculation
                    return (baseAmount - assistantPay - spaceFee) * providerTakeRate * punctualityMultiplier;
            }
        }

        public static decimal GetAssistantPay(CourseInfo course, SessionInfo session, decimal punctualityMultiplier)
        {
            if (!course.AssistantRequired)
                return 0;


            decimal basePay = course.AssistantRate * course.ClassDurationMinutes / 60;

            if (punctualityMultiplier > 0)
            {
                return basePay * punctualityMultiplier;
            }
            else
            {
                return punctualityMultiplier;
            }
        }

        public static decimal GetSpaceFee(SessionInfo session, CourseInfo course)
        {
            if (session.SpaceFeeOverride != null)
            {
                return session.SpaceFeeOverride.Value;
            }

            if (course.SpaceFeePerSession != null)
            {
                return course.SpaceFeePerSession.Value;
            }

            return 0;
        }

        public static string GetLocalDateString(DateTime utcDateTime)
        {
            string timeZoneId = "Eastern Standard Time";

            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                timeZoneId = ConvertWindowsToIanaTimezone(timeZoneId);
            }

            var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var easternDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, localTimeZone);

            return easternDateTime.ToString("MM/dd/yyyy");
        }

        public static string GetLocalTimeString(DateTime utcDateTime)
        {
            string timeZoneId = "Eastern Standard Time";

            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                timeZoneId = ConvertWindowsToIanaTimezone(timeZoneId);
            }

            var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                timeZoneId = ConvertWindowsToIanaTimezone(timeZoneId);
            }

            var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var easternDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, localTimeZone);

            return easternDateTime.ToString("hh:mm tt");
        }

        private static string ConvertWindowsToIanaTimezone(string windowsTimezone)
        {
            if (windowsTimezone == "Eastern Standard Time")
                return "America/New_York";

            throw new NotSupportedException($"Timezone {windowsTimezone} not supported");
        }

        public static bool ValidateAndCalculateDiscount(CourseInfo course, out decimal discount)
        {
            discount = 0;

            if (course == null)
                return false;

            if (course.DiscountPercentage.HasValue && course.DiscountPercentage > 0)
            {
                if (course.DiscountPercentage > 100)
                {
                    return false;
                }

                discount = course.PricePerClass * (course.DiscountPercentage.Value / 100);
                return true;
            }

            if (course.DiscountAmount.HasValue && course.DiscountAmount > 0)
            {
                discount = course.DiscountAmount.Value;
                return true;
            }

            return false;
        }
    }

    // Supporting classes (simplified DTOs)
    public class CourseInfo
    {
        public string BillingStructure { get; set; }
        public string AssistantBillingStructure { get; set; }
        public decimal PricePerClass { get; set; }
        public decimal AssistantRate { get; set; }
        public int ClassDurationMinutes { get; set; }
        public bool AssistantRequired { get; set; }
        public decimal? SpaceFeePerSession { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
    }

    public class SessionInfo
    {
        public int StudentCount { get; set; }
        public decimal? SpaceFeeOverride { get; set; }
        public DateTime SessionDate { get; set; }
    }
}
