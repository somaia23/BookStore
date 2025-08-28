using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // لإضافة التحقق من صحة البيانات

namespace LibiraryProject.DTOs
{
    public class CategoryCreateUpdateDto
    {
        // [Required] تعني أن هذا الحقل يجب ألا يكون فارغًا
        [Required(ErrorMessage = "اسم الفئة مطلوب.")]
        public string Name { get; set; }

        // قائمة بمعرفات الكتب (IDs) التي سيتم ربطها بهذه الفئة.
        // هذا يبسط الـJSON ويتجنب إرسال كائنات Book كاملة.
        public List<int> BookIds { get; set; } = new List<int>();
    }
}