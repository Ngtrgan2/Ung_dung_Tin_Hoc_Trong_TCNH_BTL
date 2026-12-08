using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    // Các kiểm tra và thay đổi trong một thao tác dùng chung khóa/giao dịch.
    internal sealed class GiaoDichNghiepVu : IDisposable
    {
        private readonly SqlConnection connection;
        private readonly SqlTransaction transaction;
        public GiaoDichNghiepVu()
        {
            connection = new KetNoi().GetConnection();
            try { connection.Open(); transaction = connection.BeginTransaction(IsolationLevel.Serializable); }
            catch { connection.Dispose(); throw; }
        }
        private SqlCommand Command(string sql, object[] values)
        {
            var cmd = new SqlCommand(sql, connection, transaction);
            for (int i = 0; i < values.Length; i++) cmd.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
            return cmd;
        }
        public DataTable Query(string sql, params object[] values)
        {
            using (var cmd = Command(sql, values))
            using (var adapter = new SqlDataAdapter(cmd))
            { var table = new DataTable(); adapter.Fill(table); return table; }
        }
        public object Scalar(string sql, params object[] values)
        { using (var cmd = Command(sql, values)) return cmd.ExecuteScalar(); }
        public void Execute(string sql, params object[] values)
        { using (var cmd = Command(sql, values)) cmd.ExecuteNonQuery(); }
        public void Audit(string action, string table, object id, string before, string after)
        {
            Execute(@"INSERT INTO NhatKyHeThong(MaTK,NguoiThucHien,HanhDong,TenBang,MaBanGhi,DuLieuCu,DuLieuMoi)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",
                PhienDangNhap.MaTK > 0 ? (object)PhienDangNhap.MaTK : null,
                PhienDangNhap.HoTen ?? PhienDangNhap.TenDangNhap ?? "Hệ thống", action, table, Convert.ToString(id), before, after);
        }
        public void Commit() { transaction.Commit(); }
        public void Dispose() { transaction.Dispose(); connection.Dispose(); }
    }
}
