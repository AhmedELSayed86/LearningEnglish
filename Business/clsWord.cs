using Business.ViewModels;
using DataAccess.Repositories;
using Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Business
{
    public class clsWord
    {
        private readonly WordRepository _repo = new WordRepository();
        private Word _word;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        // خصائص الكيان (مكشوفة للـ UI)
        public int WordID => _word.WordID;
        public string WordText
        {
            get => _word.WordText;
            set => _word.WordText = value;
        }
        public int LanguageID
        {
            get => _word.LanguageID;
            set => _word.LanguageID = value;
        }
        public string Notes
        {
            get => _word.Notes;
            set => _word.Notes = value;
        }

        // Constructor لإضافة جديدة
        public clsWord()
        {
            _word = new Word { WordID = -1, WordText = "", LanguageID = 1, Notes = "" };
            Mode = enMode.AddNew;
        }

        // Constructor لتحميل كائن موجود
        private clsWord(Word word)
        {
            _word = word;
            Mode = enMode.Update;
        }

        // === دوال البحث ===
        public static async Task<clsWord> FindAsync(int WordID)
        {
            var repo = new WordRepository();
            var word = await repo.GetByIdAsync(WordID);
            return word != null ? new clsWord(word) : null;
        }

        public static async Task<clsWord> FindByTextAsync(string wordText, int languageId = 1)
        {
            var repo = new WordRepository();
            var word = await repo.GetByTextAsync(wordText, languageId);
            return word != null ? new clsWord(word) : null;
        }

        // === حفظ الكيان (إدراج أو تحديث) ===
        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_word);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _word.WordID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        // === حذف ===
        public static async Task<bool> DeleteAsync(int WordID)
        {
            var repo = new WordRepository();
            return await repo.DeleteAsync(WordID);
        }

        // === وجود كلمة ===
        public static async Task<bool> ExistsAsync(int WordID)
        {
            var repo = new WordRepository();
            return await repo.ExistsAsync(WordID);
        }

        public static async Task<bool> ExistsByTextAsync(string wordText, int languageId = 1)
        {
            var repo = new WordRepository();
            var word = await repo.GetByTextAsync(wordText, languageId);
            return word != null;
        }

        // === قائمة بجميع الكلمات (مع إمكانية إرجاع DataTable للتوافق مع القديم) ===
        public static async Task<DataTable> GetAllAsDataTableAsync()
        {
            var repo = new WordRepository();
            var words = await repo.GetAllAsync();
            var dt = new DataTable();
            dt.Columns.Add("WordID", typeof(int));
            dt.Columns.Add("WordText", typeof(string));
            dt.Columns.Add("LanguageID", typeof(int));
            dt.Columns.Add("Notes", typeof(string));
            foreach(var w in words)
            {
                dt.Rows.Add(w.WordID, w.WordText, w.LanguageID, w.Notes);
            }
            return dt;
        }

        // === الحصول على كلمة كـ Domain Model (للاستخدام المتقدم) ===
        public Word GetDomainModel() => _word;


        // أضف هذه الدالة في Business/clsWord.cs
        public static async Task<List<WordWithMeanings>> GetAllWithMeaningsAsync()
        {
            var wordRepo = new WordRepository();
            var meaningRepo = new MeaningRepository();

            var words = await wordRepo.GetAllAsync();
            var result = new List<WordWithMeanings>();

            foreach(var word in words)
            {
                var meanings = await meaningRepo.GetMeaningsByWordIDAsync(word.WordID);
                result.Add(new WordWithMeanings { Word = word, Meanings = meanings });
            }
            return result;
        }
    }
}
