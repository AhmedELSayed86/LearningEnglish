using System;
using static Domain.Models.Meaning;

namespace Domain.Models
{
    public class User
    {
        public int UserID { set; get; }
        public string UserName { set; get; } = string.Empty;
        public string UserPassword { set; get; } = string.Empty;

        // public string UserSalt { set; get; } = string.Empty;
        //public string UserEmail { set; get; }
        //public string UserPhone { set; get; }
        //public string UserFullName { set; get; }
        //public string UserProfilePicture { set; get; }
        //public string UserAddress { set; get; } 
        //public string UserCity { set; get; }
        //public string UserRegion { set; get; }

        public int GradeLevelID { get; set; }          // لا يدعم عدة صفوف (قيمة واحدة)

        public DateTime CreationDate { get; set; }

        /// <summary>
        /// ملاحظات حول المستخدم، يمكن استخدامها لتخزين معلومات إضافية تساعد في تذكر المستخدم أو فهمه بشكل أفضل.
        /// </summary>
        public string Notes { get; set; }
    }
}
