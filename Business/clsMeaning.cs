using DataAccess.Repositories;
using Domain.DTO;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using static Domain.Models.Meaning;

namespace Business
{
    public class clsMeaning
    {
        private readonly MeaningRepository _repo = new MeaningRepository();
        private Meaning _meaning;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        // خصائص المعنى
        public int MeaningID => _meaning.MeaningID;
        public int WordID
        {
            get => _meaning.WordID;
            set => _meaning.WordID = value;
        }
        public string MeaningText
        {
            get => _meaning.MeaningText;
            set => _meaning.MeaningText = value;
        }
        public string ExampleSentence
        {
            get => _meaning.ExampleSentence;
            set => _meaning.ExampleSentence = value;
        }
        public string ExampleSentenceTranslation
        {
            get => _meaning.ExampleSentenceTranslation;
            set => _meaning.ExampleSentenceTranslation = value;
        }

        public enGradeMask GradeLevelMask
        {
            get => _meaning.GradeLevelMask;
            set => _meaning.GradeLevelMask = value;
        }
        public enWordType WordType
        {
            get => _meaning.WordTypeOfSpeech;
            set => _meaning.WordTypeOfSpeech = value;
        }
        public bool IsCoreWord
        {
            get => _meaning.IsCoreWord;
            set => _meaning.IsCoreWord = value;
        }
        public string Notes
        {
            get => _meaning.Notes;
            set => _meaning.Notes = value;
        }

        public clsMeaning()
        {
            _meaning = new Meaning { MeaningID = -1, WordID = 0, MeaningText = "", GradeLevelMask = enGradeMask.None, WordTypeOfSpeech = enWordType.None };
            Mode = enMode.AddNew;
        }

        private clsMeaning(Meaning meaning)
        {
            _meaning = meaning;
            Mode = enMode.Update;
        }

        private clsMeaning(MeaningWordDTO meaning)
        {
            _meaning = meaning;
            new MeaningWordDTO
            {
                MeaningID = meaning.MeaningID,
                WordID = meaning.WordID,
                MeaningText = meaning.MeaningText,
                WordText = meaning.WordText,
                ExampleSentence = meaning.ExampleSentence,
                ExampleSentenceTranslation = meaning.ExampleSentenceTranslation,
                GradeLevelMask = meaning.GradeLevelMask,
                WordTypeOfSpeech = meaning.WordTypeOfSpeech,
                LanguageName = meaning.LanguageName,
                IsCoreWord = meaning.IsCoreWord,
            };
        }

        public static async Task<clsMeaning> FindAsync(int meaningId)
        {
            var repo = new MeaningRepository();
            var meaning = await repo.GetByIdAsync(meaningId);
            return meaning != null ? new clsMeaning(meaning) : null;
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_meaning);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _meaning.MeaningID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public static async Task<bool> DeleteAsync(int meaningId)
        {
            var repo = new MeaningRepository();
            return await repo.DeleteAsync(meaningId);
        }

        public static async Task<List<clsMeaning>> GetMeaningsByWordIDAsync(int WordID)
        {
            var repo = new MeaningRepository();
            var meanings = await repo.GetMeaningsByWordIDAsync(WordID);
            var result = new List<clsMeaning>();
            foreach(var m in meanings)
                result.Add(new clsMeaning(m));
            return result;
        }

        public static async Task<List<MeaningWordDTO>> GetMeaningsByWordTextAsync(string wordText)
        {
            var repo = new MeaningRepository();
            var meanings = await repo.GetMeaningsByWordTextAsync(wordText);
            var result = new List<MeaningWordDTO>();
            foreach(var m in meanings)
                result.Add(m);
            return result;
        }

        public static async Task<DataTable> GetMeaningsDataTableByWordIDAsync(int WordID)
        {
            var meanings = await GetMeaningsByWordIDAsync(WordID);
            var dt = new DataTable();
            dt.Columns.Add("MeaningID", typeof(int));
            dt.Columns.Add("MeaningText", typeof(string));
            dt.Columns.Add("ExampleSentence", typeof(string));
            dt.Columns.Add("DifficultyLevel", typeof(int));
            foreach(var m in meanings)
            {
                dt.Rows.Add(m.MeaningID, m.MeaningText, m.ExampleSentence);
            }
            return dt;
        }

        public Meaning GetDomainModel() => _meaning;

        // === قائمة بجميع الكلمات (مع إمكانية إرجاع DataTable للتوافق مع القديم) ===
        public static async Task<DataTable> GetAllAsDataTableAsync()
        {
            var repo = new MeaningRepository();
            var words = await repo.GetAllAsync();
            var dt = new DataTable();
            dt.Columns.Add("MeaningId", typeof(int));
            dt.Columns.Add("WordText", typeof(string));
            dt.Columns.Add("ExampleSentence", typeof(string));
            dt.Columns.Add("DifficultyLevel", typeof(int));

            dt.Columns.Add("Notes", typeof(string));
            foreach(var w in words)
            {
                dt.Rows.Add(w.MeaningID, w.MeaningText, w.ExampleSentence, w.Notes);
            }
            return dt;
        }
    }
}
