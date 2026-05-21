using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ProjectDB
{
    public static class DatabaseManager
    {
        private static string conStr = "User Id=Reading; Password=123; Data Source=localhost:1521/xe;";


        private static OracleConnection sharedConn = new OracleConnection(conStr);

        private static void EnsureOpen()
        {
            if (sharedConn.State != ConnectionState.Open) sharedConn.Open();
        }

   
        public static string GetDbmsOutput()
        {
            string output = "";
            try
            {
                EnsureOpen();
                using (OracleCommand cmd = new OracleCommand("BEGIN DBMS_OUTPUT.GET_LINE(:line, :status); END;", sharedConn))
                {
                    cmd.Parameters.Add("line", OracleDbType.Varchar2, 32767).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("status", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    if (cmd.Parameters["status"].Value.ToString() == "0")
                        output = cmd.Parameters["line"].Value.ToString();
                }
            }
            catch { }
            return output;
        }

        
        public static string AddRecord(string tableName, int id, string p1, string p2, string p3, string p4)
        {
            EnsureOpen();
            using (OracleCommand cmd = new OracleCommand("add_record_proc", sharedConn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_table", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_id", OracleDbType.Int32).Value = id;
                cmd.Parameters.Add("p_p1", OracleDbType.Varchar2).Value = p1;
                cmd.Parameters.Add("p_p2", OracleDbType.Varchar2).Value = p2;
                cmd.Parameters.Add("p_p3", OracleDbType.Varchar2).Value = p3;
                int p4_num = 0; int.TryParse(p4, out p4_num);
                cmd.Parameters.Add("p_p4", OracleDbType.Int32).Value = p4_num;
                cmd.Parameters.Add("p_msg", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                try { cmd.ExecuteNonQuery(); return cmd.Parameters["p_msg"].Value.ToString(); }
                catch (Exception ex) { return "Error: " + ex.Message; }
            }
        }

        // --- دالة الحذف ---
        public static string DeleteRecord(string tableName, int id)
        {
            EnsureOpen();
            using (OracleCommand cmd = new OracleCommand("delete_record_proc", sharedConn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_table_name", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_id", OracleDbType.Int32).Value = id;
                cmd.Parameters.Add("p_msg", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                try { cmd.ExecuteNonQuery(); return cmd.Parameters["p_msg"].Value.ToString(); }
                catch (Exception ex) { return "Error: " + ex.Message; }
            }
        }

        // --- دالة التعديل ---
        public static string UpdateRecord(string tableName, int id, string columnName, string newValue)
        {
            EnsureOpen();
            using (OracleCommand cmd = new OracleCommand("update_record_proc", sharedConn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_table", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_record_id", OracleDbType.Int32).Value = id;
                cmd.Parameters.Add("p_column", OracleDbType.Varchar2).Value = columnName;
                cmd.Parameters.Add("p_value", OracleDbType.Varchar2).Value = newValue;
                cmd.Parameters.Add("p_msg", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                try { cmd.ExecuteNonQuery(); return cmd.Parameters["p_msg"].Value.ToString(); }
                catch (Exception ex) { return "Error: " + ex.Message; }
            }
        }

        public static string GetFunctionValueWithoutParam(string functionName)
        {
            EnsureOpen();
            // استدعاء الدالة باستخدام SELECT من Dual في أوراكل
            using (OracleCommand cmd = new OracleCommand($"SELECT {functionName}() FROM DUAL", sharedConn))
            {
                try
                {
                    object res = cmd.ExecuteScalar();
                    return res != null ? res.ToString() : "";
                }
                catch (Exception ex)
                {
                    return "خطأ في جلب البيانات: " + ex.Message;
                }
            }
        }
        // --- دالة العرض ---
        public static DataTable GetData(string tableName)
        {
            EnsureOpen();
            using (OracleCommand cmd = new OracleCommand("display_table_proc", sharedConn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_table_name", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                DataTable dt = new DataTable();
                using (OracleDataAdapter da = new OracleDataAdapter(cmd)) { da.Fill(dt); return dt; }
            }
        }

        // --- دالة البحث ---
        public static DataTable SearchData(string tableName, string searchText)
        {
            EnsureOpen();
            using (OracleCommand cmd = new OracleCommand("search_by_name_proc", sharedConn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_table_name", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_name", OracleDbType.Varchar2).Value = searchText;
                cmd.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                DataTable dt = new DataTable();
                using (OracleDataAdapter da = new OracleDataAdapter(cmd)) { da.Fill(dt); return dt; }
            }
        }

        // --- دوال الإحصائيات والفانكشنز ---
        public static int GetCounter(string functionName)
        {
            EnsureOpen();
            string sql = $"SELECT counters_pkg.{functionName}() FROM DUAL";
            using (OracleCommand cmd = new OracleCommand(sql, sharedConn)) return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int GetCounterWithParam(string functionName, int paramId)
        {
            EnsureOpen();
            string sql = $"SELECT {functionName}({paramId}) FROM DUAL";
            using (OracleCommand cmd = new OracleCommand(sql, sharedConn)) return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static string GetFunctionValue(string funcName, int id)
        {
            EnsureOpen();
            string sql = $"SELECT {funcName}({id}) FROM DUAL";
            using (OracleCommand cmd = new OracleCommand(sql, sharedConn))
            {
                object val = cmd.ExecuteScalar();
                return val != null ? val.ToString() : "N/A";
            }
        }

        
        public static int CheckIfVoted(int memberId, int bookId)
        {
            EnsureOpen();
            string sql = $"SELECT has_member_voted({memberId}, {bookId}) FROM DUAL";
            var res = new OracleCommand(sql, sharedConn).ExecuteScalar();
            return Convert.ToInt32(res);
        }

        
        public static bool CheckExistence(int id)
        {
            try
            {
                EnsureOpen();
                
                string sql = "BEGIN :res := CASE WHEN is_member_exist(:id) THEN 1 ELSE 0 END; END;";
                using (OracleCommand cmd = new OracleCommand(sql, sharedConn))
                {
                    cmd.Parameters.Add("res", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = id;
                    cmd.ExecuteNonQuery();
                    return cmd.Parameters["res"].Value.ToString() == "1";
                }
            }
            catch { return false; }
        }

        public static string AddVoteWithSysdate(int voteId, int bookId, int memberId)
        {
            EnsureOpen();
            string sql = "INSERT INTO votes (vote_id, book_id, member_id, vote_date) VALUES (:vid, :bid, :mid, SYSDATE)";
            using (OracleCommand cmd = new OracleCommand(sql, sharedConn))
            {
                cmd.Parameters.Add("vid", OracleDbType.Int32).Value = voteId;
                cmd.Parameters.Add("bid", OracleDbType.Int32).Value = bookId;
                cmd.Parameters.Add("mid", OracleDbType.Int32).Value = memberId;
                try
                {
                    cmd.ExecuteNonQuery();
                    return "تم تسجيل التصويت بنجاح مع تاريخ اليوم الحالي";
                }
                catch (Exception ex) { return "خطأ في الإضافة: " + ex.Message; }
            }
        }
    }
}