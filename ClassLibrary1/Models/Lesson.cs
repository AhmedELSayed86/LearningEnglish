using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Lesson
    {
        public int LessonID { get; set; }

        /// <summary>
        /// رقم الدرس في الوحدة، مثلاً 1، 2، 3، ...
        /// </summary>
        public string LessonName { get; set; }

        /// <summary>
        /// معرف الوحدة التي ينتمي إليها هذا الدرس، يشير إلى الوحدة التي تحتوي هذا الدرس في المنهج الدراسي.
        /// </summary>
        public int UnitID { get; set; }

        /// <summary>
        /// ترتيب الدرس داخل الوحدة، يستخدم لترتيب الدروس بشكل منطقي داخل الوحدة، مثلاً 1 للدرس الأول، 2 للدرس الثاني، وهكذا. هذا يساعد في تنظيم الدروس وعرضها بشكل صحيح في الواجهة.
        /// </summary>
        public int OrderIndex { get; set; }
        public string Notes { get; set; }
    }
}
