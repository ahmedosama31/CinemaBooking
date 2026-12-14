using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    public partial class Controller
    {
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

        DataTable RunReport(string procedure, DateTime from, DateTime to)
        {
            var p = new Dictionary<string, object> { { "@From", from.Date }, { "@To", to.Date } };
            return dbMan.ExecuteReader("EXEC " + procedure + " @From, @To;", p);
        }

        public DataTable GetStaffAccounts()
        {
            string query = "SELECT AccountID, FullName + ' (' + Role + ')' AS DisplayName FROM Account " +
                           "WHERE Role IN ('CLERK', 'ADMIN') ORDER BY FullName;";
            return dbMan.ExecuteReader(query);
        }

        // actionType "" = all actions, actorId 0 = all staff, text "" = no text filter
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
