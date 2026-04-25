using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class EducationalCategory
    {
        public int CategoryID { get; set; }

        /// <summary>
        /// اسم الفئة التعليمية
        /// </summary>
        public string CategoryName { get; set; }
    }
}
