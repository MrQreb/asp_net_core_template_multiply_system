using QuestPDF.Infrastructure;

namespace WepAPI.Src.Config
{
    /// <summary>
    /// Clase encargada de la configuracion de QuestPDF.
    /// </summary>
    public static class QuestPDFConfig
    {
        /// <summary>
        /// Configura la libreria, poniendo el tipo de licencia.
        /// </summary>
        public static void AddConfiguration()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }
    }
}