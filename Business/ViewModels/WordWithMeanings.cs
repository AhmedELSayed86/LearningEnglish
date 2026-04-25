using System.Collections.Generic;
using Domain.Models;

namespace Business.ViewModels
{
    public class WordWithMeanings
    {
        public Word Word { get; set; }
        public List<Meaning> Meanings { get; set; }

        // خاصية لعرض المعاني كنص واحد في الـ DataGridView
        public string MeaningsSummary
        {
            get
            {
                if(Meanings == null || Meanings.Count == 0)
                    return "---";
                return string.Join(" | ", Meanings.ConvertAll(m => m.MeaningText));
            }
        }
    }
}
