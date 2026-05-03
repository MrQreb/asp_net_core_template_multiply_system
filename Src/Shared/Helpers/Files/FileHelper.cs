
namespace WepAPI.Src.Shared.Files.Helper
{
   /// <summary>
    /// Utilidad para guardar archivos usando patrón Builder para una configuración fluida y legible.
    /// </summary>
    /// <example>
    /// Ejemplo de uso para guardar una imagen:
    /// <code>
    /// var url = await FileHelper.Builder()
    ///     .WithFile(file)
    ///     .WithDestination("wwwroot/images")
    ///     .WithAllowedExtensions(AllowedFileTypes.Images)
    ///     .WithMaxSize(2 * 1024 * 1024) // 2MB
    ///     .WithOldFile(oldImageUrl)
    ///     .SaveAsync();
    /// </code>
    /// 
    /// Ejemplo para guardar un PDF:
    /// <code>
    /// var url = await FileHelper.Builder()
    ///     .WithFile(file)
    ///     .WithDestination("wwwroot/docs")
    ///     .WithAllowedExtensions(AllowedFileTypes.Pdf)
    ///     .SaveAsync();
    /// </code>
    /// </example>
    public static class FileHelper
    {
        /// <summary>
        /// Crea una nueva instancia del builder de archivos.
        /// </summary>
        /// <returns>Instancia de <see cref="FileBuilder"/>.</returns>
        public static FileBuilder Builder() => new();

        /// <summary>
        /// Builder fluido para configurar y guardar archivos.
        /// </summary>
        public class FileBuilder
        {
            private IFormFile? _file;
            private string? _destinationFolder;
            private string[]? _allowedExtensions;
            private string? _oldFileUrl;
            private long _maxSize = 2 * 1024 * 1024;

            /// <summary>
            /// Establece el archivo a guardar.
            /// </summary>
            public FileBuilder WithFile(IFormFile file)
            {
                _file = file;
                return this;
            }

            /// <summary>
            /// Establece la carpeta destino.
            /// </summary>
            public FileBuilder WithDestination(string folder)
            {
                _destinationFolder = folder;
                return this;
            }

            /// <summary>
            /// Establece las extensiones permitidas.
            /// </summary>
            public FileBuilder WithAllowedExtensions(string[] extensions)
            {
                _allowedExtensions = extensions;
                return this;
            }

            /// <summary>
            /// Establece el archivo anterior a eliminar.
            /// </summary>
            public FileBuilder WithOldFile(string? oldFileUrl)
            {
                _oldFileUrl = oldFileUrl;
                return this;
            }

            /// <summary>
            /// Establece el tamaño máximo permitido en bytes.
            /// </summary>
            public FileBuilder WithMaxSize(long maxSizeBytes)
            {
                _maxSize = maxSizeBytes;
                return this;
            }

            /// <summary>
            /// Ejecuta el guardado del archivo con las configuraciones establecidas.
            /// </summary>
            /// <returns>Ruta relativa del archivo guardado.</returns>
            public async Task<string?> SaveAsync()
            {
                if (_file == null)
                    return _oldFileUrl;

                Validate();

                DeleteOldFileIfExists();

                Directory.CreateDirectory(_destinationFolder!);

                var extension = GetFileExtension(_file.FileName);
                var fileName = GenerateFileName(extension);
                var fullPath = Path.Combine(_destinationFolder!, fileName);

                await SaveToDiskAsync(_file, fullPath);

                return BuildRelativePath(_destinationFolder!, fileName);
            }

            /// <summary>
            /// Valida la configuración del builder.
            /// </summary>
            private void Validate()
            {
                if (string.IsNullOrWhiteSpace(_destinationFolder))
                    throw new ArgumentException("La carpeta destino es obligatoria");

                if (_allowedExtensions == null || !_allowedExtensions.Any())
                    throw new ArgumentException("Debe especificar extensiones permitidas");

                var extension = GetFileExtension(_file!.FileName);

                if (!_allowedExtensions.Contains(extension))
                    throw new InvalidOperationException($"Extensión no permitida: {extension}");

                if (_file.Length > _maxSize)
                    throw new InvalidOperationException($"El archivo excede {_maxSize / 1024 / 1024} MB");
            }

            /// <summary>
            /// Guarda el archivo físicamente en disco.
            /// </summary>
            private static async Task SaveToDiskAsync(IFormFile file, string path)
            {
                using var stream = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(stream);
            }

            /// <summary>
            /// Elimina el archivo anterior si existe.
            /// </summary>
            private void DeleteOldFileIfExists()
            {
                if (string.IsNullOrWhiteSpace(_oldFileUrl))
                    return;

                var oldPath = Path.Combine("wwwroot", _oldFileUrl.Replace("/", "\\"));

                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            /// <summary>
            /// Genera un nombre único para el archivo.
            /// </summary>
            private static string GenerateFileName(string extension)
            {
                return $"{Guid.NewGuid()}{extension}";
            }

            /// <summary>
            /// Obtiene la extensión del archivo en minúsculas.
            /// </summary>
            private static string GetFileExtension(string fileName)
            {
                return Path.GetExtension(fileName).ToLower();
            }

            /// <summary>
            /// Construye la ruta relativa del archivo.
            /// </summary>
            private static string BuildRelativePath(string folder, string fileName)
            {
                var relativeFolder = folder
                    .Replace("wwwroot", "")
                    .TrimStart('\\', '/')
                    .Replace("\\", "/");

                return Path.Combine(relativeFolder, fileName).Replace("\\", "/");
            }
        }
    }
}