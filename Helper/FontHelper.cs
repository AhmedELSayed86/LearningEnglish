namespace LearningEnglish.Helper
{
    using System;
    using System.Drawing;
    using System.Drawing.Text;
    using System.IO;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public static class FontHelper
    {
        // سنقوم بتخزين الخط في الذاكرة لضمان عدم تحميله أكثر من مرة
        private static PrivateFontCollection _fontCollection = new PrivateFontCollection();
        public static Font AndikaFont { get; private set; }

        public static void LoadFont()
        {
            // 1. تحديد اسم المورد بالكامل
            // التنسيق يكون: [Namespace].[Folder].[FileName]
            // تأكد من استبدال YourProjectNamespace باسم مشروعك الحقيقي
            string resourceName = "LearningEnglish.Resources.Fonts.Andika-Regular.ttf";
                    // D:\repos\LearningEnglish\Resources\Fonts\Andika-Regular.ttf
            using(Stream fontStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if(fontStream == null)
                    throw new Exception($"خطأ: لم يتم العثور على الخط في المسار {resourceName}. تأكد من الـ Build Action.");

                // 2. تحويل الـ Stream إلى byte array
                byte[] fontData = new byte[fontStream.Length];
                fontStream.Read(fontData, 0, (int)fontStream.Length);

                // 3. بقية كود الـ Marshal كما هو في المثال السابق
                IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
                Marshal.Copy(fontData, 0, fontPtr, fontData.Length);

                _fontCollection.AddMemoryFont(fontPtr, fontData.Length);
                Marshal.FreeCoTaskMem(fontPtr);

                AndikaFont = new Font(_fontCollection.Families[0], 12f, FontStyle.Regular);
            }
        }

        // ميثود مساعدة لتطبيق الخط على أي Control برمجياً
        public static void ApplyAndika(Control control, float size)
        {
            control.Font = new Font(_fontCollection.Families[0], size, FontStyle.Regular);
        }
    }
}
