namespace Domain.Models
{
    public class Semester
    {
        public int SemesterID { get; set; }

        /// <summary>
        /// الفصل الدراسي، مثل: الفصل الأول، الفصل الثاني، الفصل الصيفي
        /// </summary>
        public string SemesterName { get; set; }

        public string SemesterDescription { get; set; }
        //public int GradeLevelMask { get; set; }
        public string Notes { get; set; }
    }
}
