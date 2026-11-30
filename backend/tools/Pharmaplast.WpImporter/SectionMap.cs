namespace Pharmaplast.WpImporter
{
    /// <summary>
    /// Old ACF field(s) -> new product info section. The first non-empty field in MetaKeys wins.
    /// Arabic titles are written here because the WordPress translation tables hold almost none.
    /// </summary>
    public record SectionDef(string Key, string Title, string ArTitle, params string[] MetaKeys);

    public static class SectionMap
    {
        public static readonly SectionDef[] All =
        {
            new("description", "Description", "الوصف",
                "product_info_description", "Description_custom", "product_info_Description1", "product_info_descripition", "product_info_introduction"),
            new("features", "Features", "المميزات", "product_info_Features"),
            new("indications", "Indications", "دواعي الاستعمال", "product_info_Indications"),
            new("intended-use", "Intended use", "الاستخدام المقصود", "Intended_Use"),
            new("contraindications", "Contraindications", "موانع الاستعمال", "product_info_contra", "product_info_Contraindications"),
            new("how-it-works", "How does it work?", "كيف يعمل؟", "How_does"),
            new("mechanism-of-action-of-silver", "Mechanism of action of silver", "آلية عمل الفضة", "Mechanism of action of silver"),
            new("application", "Application", "طريقة الاستخدام", "Application"),
            new("frequency-of-change", "Frequency of change", "معدل التغيير", "product_info_frequency_of_change"),
            new("precautions", "Precautions", "الاحتياطات", "Precautions"),
            new("warnings", "Warnings", "تحذيرات", "warnings"),
            new("cautions", "Cautions", "تنبيهات", "product_info_Cautions"),
            new("ingredients", "Ingredients", "المكونات", "product_info_Ingredients"),
            new("specifications", "Specifications", "المواصفات", "Specifications"),
            new("product-range", "Product range", "تشكيلة المنتج", "Product range"),
            new("how-supplied", "How supplied", "طريقة التوريد", "how_supplied"),
            new("storage-conditions", "Storage conditions", "ظروف التخزين", "product_info_Storage_conditions"),
            new("shelf-life", "Shelf life", "مدة الصلاحية", "product_info_Shelf_life"),
            new("layer-diagram", "Layer diagram", "مخطط الطبقات", "product_info_layer_Diagram", "layer_diagram", "Layer_diagram"),
            new("other-information", "Other information", "معلومات أخرى", "Other_information"),
        };

        public static IEnumerable<string> AllMetaKeys => All.SelectMany(s => s.MetaKeys).Distinct();
    }
}
