using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Unit
    {
        public int UnitID { get; set; }

        /// <summary>
        /// اسم الوحدة الدراسية في المنهج الدراسي، مثل: "الوحدة الأولى: مقدمة في البرمجة" أو "الوحدة الثانية: هياكل البيانات". هذا الحقل يصف محتوى الوحدة الدراسية بشكل موجز.
        /// </summary>
        public string UnitName { get; set; }

        /// <summary>
        /// ترتيب الوحدة الدراسية في المنهج الدراسي. هذا الحقل يستخدم لتحديد ترتيب عرض الوحدات الدراسية في المنهج، حيث يتم عرض الوحدات بترتيب تصاعدي بناءً على قيمة OrderIndex. على سبيل المثال، إذا كانت الوحدة الأولى لها OrderIndex = 1، والوحدة الثانية لها OrderIndex = 2، فسيتم عرض الوحدة الأولى قبل الوحدة الثانية في المنهج الدراسي.
        /// </summary>
        public int OrderIndex { get; set; }

        /// <summary>
        /// ملاحظات إضافية حول الوحدة الدراسية. هذا الحقل يمكن استخدامه لتخزين أي معلومات إضافية أو ملاحظات تتعلق بالوحدة الدراسية، مثل تفاصيل حول المحتوى، أو نصائح للطلاب، أو أي معلومات أخرى ذات صلة بالوحدة الدراسية. هذا الحقل اختياري ويمكن تركه فارغًا إذا لم يكن هناك حاجة لإضافة ملاحظات إضافية.
        /// </summary>
        public string Notes { get; set; }
    }
}
