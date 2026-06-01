using CMP175_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CMP175_Project.Controllers
{
    public class AccountController : Controller
    {
        private LanguageCenterDataContext db = new LanguageCenterDataContext();

        // GET: Account/Login
        [HttpGet]
        public ActionResult Login()
        {
            // Nếu đã đăng nhập rồi thì chuyển hướng về trang chủ
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng điền đầy đủ Email và Mật khẩu.";
                return View();
            }

            // Tìm kiếm tài khoản hoạt động khớp với Email
            var user = db.UserAccounts.FirstOrDefault(u => u.Email == email && u.IsActive == true);

            if (user != null)
            {
                // Kiểm tra mật khẩu (hỗ trợ cả so sánh trực tiếp hoặc mã hóa MD5)
                if (user.PasswordHash == password || VerifyMD5Hash(password, user.PasswordHash))
                {
                    // Lưu thông tin người dùng vào Session
                    Session["UserId"] = user.Id;
                    Session["Username"] = user.Username;
                    Session["UserEmail"] = user.Email;
                    Session["UserRole"] = user.Role;
                    Session["UserFullName"] = user.FullName;

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Email hoặc Mật khẩu không chính xác.";
            return View();
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // Hỗ trợ kiểm tra băm MD5 nếu mật khẩu trong DB được mã hóa
        private bool VerifyMD5Hash(string inputPassword, string storedHash)
        {
            try
            {
                using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
                {
                    byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(inputPassword);
                    byte[] hashBytes = md5.ComputeHash(inputBytes);
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("x2")); // chữ thường
                    }
                    string hash1 = sb.ToString();
                    
                    sb.Clear();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("X2")); // chữ hoa
                    }
                    string hash2 = sb.ToString();

                    return storedHash.Equals(hash1) || storedHash.Equals(hash2);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
