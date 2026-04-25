// DataAccess/Repositories/MeaningRepository.cs
using DataAccess.Helpers;
using Domain.DTO;
using Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;
using static Domain.Models.Meaning;

namespace DataAccess.Repositories
{
    public class MeaningRepository : BaseRepository<Meaning>
    {
        protected override string TableName => "Meaning";
        protected override string PrimaryKeyColumn => "MeaningID";

        private const string InsertSql = @"
            INSERT INTO Meaning (WordID, MeaningText, ExampleSentence, ExampleSentenceTranslation,
                                 Pronunciation, DifficultyLevel, GradeLevelMask, WordType, IsCoreWord, Notes)
            VALUES (@WordID, @MeaningText, @ExampleSentence, @ExampleSentenceTranslation,
                    @Pronunciation, @DifficultyLevel, @GradeLevelMask, @WordType, @IsCoreWord, @Notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE Meaning SET
                WordID = @WordID,
                MeaningText = @MeaningText,
                ExampleSentence = @ExampleSentence,
                ExampleSentenceTranslation = @ExampleSentenceTranslation,  
                GradeLevelMask = @GradeLevelMask,
                WordType = @WordType,
                IsCoreWord = @IsCoreWord,
                Notes = @Notes
            WHERE MeaningID = @MeaningID";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override Meaning MapToEntity(IDataReader reader)
        {
            return new Meaning
            {
                MeaningID = SqliteHelper.GetValue<int>(reader["MeaningID"]),
                WordID = SqliteHelper.GetValue<int>(reader["WordID"]),
                MeaningText = SqliteHelper.GetValue<string>(reader["MeaningText"]),
                ExampleSentence = SqliteHelper.GetValue<string>(reader["ExampleSentence"]),
                ExampleSentenceTranslation = SqliteHelper.GetValue<string>(reader["ExampleSentenceTranslation"]),
                GradeLevelMask = (enGradeMask)SqliteHelper.GetValue<int>(reader["GradeLevelMask"]),
                WordTypeOfSpeech = (enWordType)SqliteHelper.GetValue<int>(reader["WordTypeOfSpeech"]),
                EducationalCategoryID = SqliteHelper.GetValue<int>(reader["EducationalCategoryID"]),
                IsCoreWord = SqliteHelper.GetValue<bool>(reader["IsCoreWord"]),
                WordRole = SqliteHelper.GetValue<string>(reader["WordRole"]),
                UnitID = SqliteHelper.GetValue<int>(reader["UnitID"]),
                LessonID = SqliteHelper.GetValue<int>(reader["LessonID"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected MeaningWordDTO MapToEntityDTO(IDataReader reader) => new MeaningWordDTO
        {
            MeaningID = SqliteHelper.GetValue<int>(reader["MeaningID"]),
            WordID = SqliteHelper.GetValue<int>(reader["WordID"]),
            MeaningText = SqliteHelper.GetValue<string>(reader["MeaningText"]),
            ExampleSentence = SqliteHelper.GetValue<string>(reader["ExampleSentence"]),
            ExampleSentenceTranslation = SqliteHelper.GetValue<string>(reader["ExampleSentenceTranslation"]),
            GradeLevelDescription = SqliteHelper.GetValue<string>(reader["GradeLevelDescription"]),
            WordTypeOfSpeech = (enWordType)SqliteHelper.GetValue<int>(reader["WordTypeOfSpeech"]),
            WordText = SqliteHelper.GetValue<string>(reader["WordText"]),
            IsCoreWord = SqliteHelper.GetValue<bool>(reader["IsCoreWord"]),
            LanguageName = SqliteHelper.GetValue<string>(reader["LanguageName"])
        };

        protected override void SetParameters(SQLiteCommand cmd, Meaning entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@WordID", entity.WordID);
            cmd.Parameters.AddWithValue("@MeaningText", entity.MeaningText ?? "");
            cmd.Parameters.AddWithValue("@ExampleSentence", entity.ExampleSentence ?? "");
            cmd.Parameters.AddWithValue("@ExampleSentenceTranslation", entity.ExampleSentenceTranslation ?? "");
            cmd.Parameters.AddWithValue("@GradeLevelMask", (int)entity.GradeLevelMask);
            cmd.Parameters.AddWithValue("@WordType", (int)entity.WordTypeOfSpeech);
            cmd.Parameters.AddWithValue("@EducationalCategoryID", (int)entity.EducationalCategoryID);
            cmd.Parameters.AddWithValue("@IsCoreWord", entity.IsCoreWord ? 1 : 0);
            cmd.Parameters.AddWithValue("@WordRole", entity.WordRole ?? "");
            cmd.Parameters.AddWithValue("@UnitID", entity.UnitID);
            cmd.Parameters.AddWithValue("@LessonID", entity.LessonID);
            cmd.Parameters.AddWithValue("@Notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@MeaningID", entity.MeaningID);
        }

        protected override int GetEntityId(Meaning entity) => entity.MeaningID;

        // دوال إضافية
        public async Task<List<Meaning>> GetMeaningsByWordIDAsync(int WordID)
        {
            var list = new List<Meaning>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Meaning WHERE WordID = @wid";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@wid", WordID);
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                            list.Add(MapToEntity(reader));
                    }
                }
            }
            return list;
        }

        public async Task<List<MeaningWordDTO>> GetMeaningsByWordTextAsync(string WordText)
        {
            var list = new List<MeaningWordDTO>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = @"SELECT      
                                    Word.WordID,
                                    Word.WordText,
                                    Meaning.WordTypeOfSpeech,
                                    Meaning.MeaningID, 
                                    Meaning.MeaningText,
                                    Meaning.IsCoreWord,
                                    GradeLevel.GradeLevelDescription,
                                    Meaning.ExampleSentence,
                                    Meaning.ExampleSentenceTranslation,
                                    Language.LanguageName
                                FROM Word
                                JOIN Meaning ON Word.WordID = Meaning.WordID 
                                LEFT JOIN Language ON Word.LanguageID = Language.LanguageID
								 LEFT JOIN GradeLevel ON Meaning.GradeLevelMask = GradeLevel.GradeLevelID
                                where WordText LIKE @WordText;";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@WordText", $"%{WordText}%");

                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                            list.Add(MapToEntityDTO(reader));
                    }
                }
            }
            return list;
        }
    }
}