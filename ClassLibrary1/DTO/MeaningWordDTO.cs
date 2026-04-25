using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.Models.Meaning;

namespace Domain.DTO
{
    public class MeaningWordDTO: Meaning
    {
        //string query = @"SELECT      
        //        Word.WordID,
        //        Word.WordText,
        //        Meaning.WordTypeOfSpeech,
        //        Meaning.MeaningID, 
        //        Meaning.MeaningText,
        //        Meaning.IsCoreWord,
        //        GradeLevel.GradeLevelDescription,
        //        Meaning.ExampleSentence,
        //        Meaning.ExampleSentenceTranslation,
        //        Language.LanguageName
        //    FROM Word
        //    JOIN Meaning ON Word.WordID = Meaning.WordID 
        //    LEFT JOIN Language ON Word.LanguageID = Language.LanguageID
		//    LEFT JOIN GradeLevel ON Meaning.GradeLevelMask = GradeLevel.GradeLevelID
        //                        where WordText LIKE @WordText;";
        public string WordText { get; set; }
        public string LanguageName { get; set; } 
        public string GradeLevelDescription { get; set; } 
    }
}
