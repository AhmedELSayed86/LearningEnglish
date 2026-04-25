// Business/clsLanguage.cs
using DataAccess.Repositories;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Business
{
    public class clsLanguage
    {
        private readonly LanguageRepository _repo = new LanguageRepository();
        private Language _language;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        public int LanguageID => _language.LanguageID;
        public string LanguageName
        {
            get => _language.LanguageName;
            set => _language.LanguageName = value;
        }
        public string LanguageDescription
        {
            get => _language.LanguageDescription;
            set => _language.LanguageDescription = value;
        }
        public string Notes
        {
            get => _language.Notes;
            set => _language.Notes = value;
        }

        public clsLanguage()
        {
            _language = new Language { LanguageID = -1 };
            Mode = enMode.AddNew;
        }

        private clsLanguage(Language lang)
        {
            _language = lang;
            Mode = enMode.Update;
        }

        public static async Task<clsLanguage> FindAsync(int id)
        {
            var repo = new LanguageRepository();
            var lang = await repo.GetByIdAsync(id);
            return lang != null ? new clsLanguage(lang) : null;
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_language);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _language.LanguageID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public Language GetDomainModel() => _language;
         
        public static async Task<List<clsLanguage>> GetAllAsync()
        {
            var repo = new LanguageRepository();
            var languages = await repo.GetAllAsync();
            var result = new List<clsLanguage>();
            foreach(var lang in languages)
                result.Add(new clsLanguage(lang));
            return result;
        }
    }
}
