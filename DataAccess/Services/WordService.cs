using DataAccess.Repositories;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public class WordService
    {
        private readonly WordRepository _wordRepo = new WordRepository();
        private readonly MeaningRepository _meaningRepo = new MeaningRepository();

        public async Task<bool> AddWordWithMeaningsAsync(Word word, List<Meaning> meanings)
        {
            using(var conn = new SQLiteConnection(clsDataAccessSettings.ConnectionString))
            {
                await conn.OpenAsync();
                using(var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. حفظ الكلمة
                        int WordID = await _wordRepo.SaveAsync(word, transaction);
                        if(WordID <= 0) throw new Exception("فشل حفظ الكلمة");

                        // 2. حفظ كل المعاني المرتبطة
                        foreach(var meaning in meanings)
                        {
                            meaning.WordID = WordID; // ربط المعنى بالكلمة الجديدة
                            int meaningId = await _meaningRepo.SaveAsync(meaning, transaction);
                            if(meaningId <= 0) throw new Exception("فشل حفظ المعنى");
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
