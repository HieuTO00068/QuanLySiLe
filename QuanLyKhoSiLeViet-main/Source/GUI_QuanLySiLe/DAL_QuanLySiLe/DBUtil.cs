using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient; 

namespace DAL_QuanLySiLe
{
    public class DBUtil
    {
        public static string connString = @"Data Source=DESKTOP-A8HBB9S\SQLEXPRESS;Initial Catalog=kho;Integrated Security=True;TrustServerCertificate=True";
        public static SqlCommand GetCommand(string sql, List<object> args, CommandType cmdType)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = cmdType;

            for (int i = 0; i < args.Count; i++)
            {
                cmd.Parameters.AddWithValue($"@{i}", args[i]);
            }

            return cmd;
        }

public static int Update(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            SqlCommand cmd = null;
            SqlTransaction transaction = null;
            int rowsAffected = 0; // Thêm biến để lưu số dòng bị ảnh hưởng

            try
            {
                cmd = GetCommand(sql, args, cmdType);
                cmd.Connection.Open();
                transaction = cmd.Connection.BeginTransaction();
                cmd.Transaction = transaction;

                rowsAffected = cmd.ExecuteNonQuery(); // Gán giá trị trả về vào biến
                transaction.Commit();

                return rowsAffected; // Trả về số dòng bị ảnh hưởng
            }
            catch (Exception)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }
                throw;
            }
            finally
            {
                if (cmd != null && cmd.Connection != null && cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
        }
        public static SqlDataReader Query(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            try
            {
                SqlCommand cmd = GetCommand(sql, args, cmdType);
                cmd.Connection.Open();
                return cmd.ExecuteReader();
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static T Value<T>(string sql, List<object> args, CommandType cmdType = CommandType.Text) where T : new()
        {
            try
            {
                SqlCommand cmd = GetCommand(sql, args, cmdType);
                cmd.Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    T result = new T();
                    Type type = typeof(T);

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string columnName = reader.GetName(i);
                        PropertyInfo propertyInfo = type.GetProperty(columnName);

                        if (propertyInfo != null && propertyInfo.CanWrite)
                        {
                            object value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            if (value != null)
                                propertyInfo.SetValue(result, Convert.ChangeType(value, propertyInfo.PropertyType));
                        }
                    }

                    return result;
                }

                return default;
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Đây chỉ là một ví dụ, bạn hãy so sánh với code của mình
        public static object ScalarQuery(string query, List<object> parameters = null)
        {
            object result = null;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // ***** Vòng lặp xử lý tham số là phần quan trọng nhất *****
                    if (parameters != null && parameters.Count > 0)
                    {
                        for (int i = 0; i < parameters.Count; i++)
                        {
                            cmd.Parameters.AddWithValue($"@{i}", parameters[i] ?? DBNull.Value);
                        }
                    }

                    conn.Open();
                    result = cmd.ExecuteScalar();
                }
            }
            return result;
        }
    }
}
