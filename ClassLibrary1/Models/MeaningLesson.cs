using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class MeaningLesson
    {
        public int MeaningID { get; set; }
        public int LessonID { get; set; }

        public string Notes { get; set; }
    }
}
