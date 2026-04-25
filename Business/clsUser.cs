using DataAccess.Repositories;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Business
{
    public class clsUser
    {
        private readonly UserRepository _repo = new UserRepository();
        private User _user;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        public int UserID => _user.UserID;
        public string UserName
        {
            get => _user.UserName;
            set => _user.UserName = value;
        }
        public string UserPassword
        {
            get => _user.UserPassword;
            set
            {
                if(value.Length >= 8)
                    _user.UserPassword = value;
                else
                    throw new ArgumentException("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
            }
        }

        public int GradeLevelID
        {
            get => _user.GradeLevelID;
            set => _user.GradeLevelID = value;
        }
        public DateTime CreationDate => _user.CreationDate;
        public string Notes
        {
            get => _user.Notes;
            set => _user.Notes = value;
        }

        public clsUser()
        {
            InitializeDatabase();
            _user = new User { UserID = -1, UserName = "", UserPassword = "", GradeLevelID = 0, CreationDate = DateTime.Now };
            Mode = enMode.AddNew;
        }

        private clsUser(User user)
        {
            InitializeDatabase();
            _user = user;
            Mode = enMode.Update;
        }

        private static void InitializeDatabase()
        {// تهيئة قاعدة البيانات هنا أولاً!
            if(!DataAccess.DatabaseManager.InitializeDatabase())
            {
                throw new InvalidOperationException("فشل في تهيئة قاعدة البيانات. راجع ملف السجل على سطح المكتب.");
            }
        }

        public static async Task<clsUser> FindAsync(int userId)
        {
            var repo = new UserRepository();
            var user = await repo.GetByIdAsync(userId);
            return user != null ? new clsUser(user) : null;
        }

        public static async Task<clsUser> FindByUserNameAsync(string userName)
        {
            var repo = new UserRepository();
            var user = await repo.GetByUserNameAsync(userName);
            return user != null ? new clsUser(user) : null;
        }

        public static async Task<clsUser> GetByUserNameAndUserPasswordAsync(string userName, string userPassword)
        {
            var repo = new UserRepository();
            var user = await repo.GetByUserNameAndUserPasswordAsync(userName, userPassword);
            return user != null ? new clsUser(user) : null;
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_user);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _user.UserID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public static async Task<bool> DeleteAsync(int userId)
        {
            var repo = new UserRepository();
            return await repo.DeleteAsync(userId).ConfigureAwait(false);
        }

        public User GetDomainModel() => _user;

        public static async Task<List<User>> GetAllWithMeaningsAsync()
        {
            var UserRepo = new UserRepository();
            var meaningRepo = new MeaningRepository();

            var Users = await UserRepo.GetAllAsync().ConfigureAwait(false);
            var result = new List<User>();

            foreach(var User in Users)
            {
                var meanings = await meaningRepo.GetAllAsync().ConfigureAwait(false);
                result.Add(new User { UserID = User.UserID, UserName = User.UserName, GradeLevelID = User.GradeLevelID, CreationDate = User.CreationDate, Notes = User.Notes });
            }
            return result;
        }
    }
}
