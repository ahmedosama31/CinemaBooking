using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // The 7 reports (procedures in 05_reports.sql) and the audit trail search.
    public partial class Controller
    {
        // ===== Reports =====
        // Each one takes a date range; the To date is included.

        public DataTable ReportSalesByPeriod(DateTime from, DateTime to, bool weekly)
        {
            var p = new Dictionary<string, object>
            {
                { "@From", from.Date }, { "@To", to.Date }, { "@Grouping", weekly ? "WEEK" : "DAY" }
            };
            return dbMan.ExecuteReader("EXEC sp_Report_SalesByPeriod @From, @To, @Grouping;", p);
        }

        public DataTable ReportOccupancy(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_Occupancy", from, to);
        }

        public DataTable ReportSalesByMovie(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_SalesByMovie", from, to);
        }

        public DataTable ReportSalesByGenre(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_SalesByGenre", from, to);
        }

        public DataTable ReportPromotionUsage(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_PromotionUsage", from, to);
        }

        public DataTable ReportClerkActivity(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_ClerkActivity", from, to);
        }

        public DataTable ReportDashboard(DateTime from, DateTime to)
        {
            return RunReport("sp_Report_Dashboard", from, to);
        }

        // Runs a report procedure that only takes @From and @To
        DataTable RunReport(string procedure, DateTime from, DateTime to)
        {
            var p = new Dictionary<string, object> { { "@From", from.Date }, { "@To", to.Date } };
            return dbMan.ExecuteReader("EXEC " + procedure + " @From, @To;", p);
        }

        // ===== Audit trail =====

        // Clerks and admins, for the "done by" filter
        public DataTable GetStaffAccounts()
        {
            string query = "SELECT AccountID, FullName + ' (' + Role + ')' AS DisplayName FROM Account " +
                           "WHERE Role IN ('CLERK', 'ADMIN') ORDER BY FullName;";
            return dbMan.ExecuteReader(query);
        }

        // Audit log entries between two dates (To included), newest first.
        // actionType "" = every action, actorId 0 = everyone, text "" = no text filter
        // (the text is looked for in the old and new values, or is the affected record's number).
        public DataTable SearchAuditLog(DateTime from, DateTime to, string actionType, int actorId, string text)
        {
            string query =
                "SELECT al.ActionAt AS [When], a.FullName AS [Done By], a.Role, al.ActionType AS Action, " +
                "al.TargetType AS [Affected], al.TargetReference AS [Record No], al.OldValue AS [Old Value], al.NewValue AS [New Value] " +
                "FROM AuditLog al JOIN Account a ON al.ActorAccountID = a.AccountID " +
                "WHERE al.ActionAt >= @From AND al.ActionAt < DATEADD(DAY, 1, @To) " +
                "AND (@ActionType = '' OR al.ActionType = @ActionType) " +
                "AND (@ActorID = 0 OR al.ActorAccountID = @ActorID) " +
                "AND (@Text = '' OR al.OldValue LIKE '%' + @Text + '%' OR al.NewValue LIKE '%' + @Text + '%' " +
                "     OR CAST(al.TargetReference AS NVARCHAR(20)) = @Text) " +
                "ORDER BY al.ActionAt DESC, al.AuditID DESC;";
            var p = new Dictionary<string, object>
            {
                { "@From", from.Date }, { "@To", to.Date }, { "@ActionType", actionType },
                { "@ActorID", actorId }, { "@Text", text }
            };
            return dbMan.ExecuteReader(query, p);
        }
    }
}
