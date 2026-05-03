namespace WepAPI.Src.Shared.Files.Helper
{
    /// <summary>
    /// Diccionario de extensiones permitidas por tipo de archivo.
    /// </summary>
    public static class AllowedFileTypes
    {
        /// <summary>
        /// Extensiones permitidas para imágenes.
        /// </summary>
        public static readonly string[] Images = { ".jpg", ".jpeg", ".png" };

        /// <summary>
        /// Extensiones permitidas para documentos de Office.
        /// </summary>
        public static readonly string[] Office = { ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx" };

        /// <summary>
        /// Extensiones permitidas para archivos PDF.
        /// </summary>
        public static readonly string[] Pdf = { ".pdf" };

        /// <summary>
        /// Todas las extensiones combinadas.
        /// </summary>
        public static readonly Dictionary<string, string[]> All = new()
        {
            { "Images", Images },
            { "Office", Office },
            { "Pdf", Pdf }
        };
    }
}