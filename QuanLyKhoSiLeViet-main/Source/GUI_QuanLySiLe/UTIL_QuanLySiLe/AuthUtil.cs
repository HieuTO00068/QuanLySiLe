using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_QuanLySiLe; 
using DAL_QuanLySiLe;

namespace UTIL_QuanLySiLe
{
    public class AuthUtil
    {
        public static NhanVien user = null;
        public static bool isLogin()
        {
            if (user == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(user.MaNhanVien))
            {
                return false;
            }
            return true;
        }

        public static void Logout()
        {
            user = null;
        }


        public static void ReloadUser(string maNhanVien)
        {
            DALNhanVien dalNhanVien = new DALNhanVien();
            user = dalNhanVien.selectById(maNhanVien);
        }
    }
}