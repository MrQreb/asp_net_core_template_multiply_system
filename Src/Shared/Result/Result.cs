namespace WepAPI.Src.Shared.Result
{

    /// <summary>
    /// Representa el resultado de una operación, encapsulando el valor de éxito
    /// o la información del error sin lanzar excepciones.
    /// </summary>
    /// <typeparam name="T">Tipo del valor retornado en caso de éxito.</typeparam>
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? Error { get; }
        public ResultErrorType ErrorType { get; }

        private Result(T value, ResultErrorType errorType, bool isSuccess)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorType = errorType;
        }

        private Result(string error, ResultErrorType errorType)
        {
            IsSuccess = false;
            Error = error;
            ErrorType = errorType;
        }


        /// <summary>Operación exitosa con valor. HTTP 200.</summary>
        public static Result<T> Success(T value) => new(value, default, true);

        /// <summary>Recurso creado exitosamente. HTTP 201.</summary>
        public static Result<T> Created(T value) => new(value, ResultErrorType.Created, true);

        /// <summary>Operación exitosa sin contenido. HTTP 204.</summary>
        public static Result<T> NoContent() => new(default!, ResultErrorType.NoContent, true);


        /// <summary>Datos de entrada inválidos. HTTP 400.</summary>
        public static Result<T> BadRequest(string error) => new(error, ResultErrorType.BadRequest);

        /// <summary>No autenticado o credenciales inválidas. HTTP 401.</summary>
        public static Result<T> Unauthorized(string error) => new(error, ResultErrorType.Unauthorized);

        /// <summary>Autenticado pero sin permisos suficientes. HTTP 403.</summary>
        public static Result<T> Forbidden(string error) => new(error, ResultErrorType.Forbidden);

        /// <summary>Recurso no encontrado. HTTP 404.</summary>
        public static Result<T> NotFound(string error) => new(error, ResultErrorType.NotFound);

        /// <summary>Conflicto con el estado actual del recurso. HTTP 409.</summary>
        public static Result<T> Conflict(string error) => new(error, ResultErrorType.Conflict);

        /// <summary>Datos bien formados pero con errores de validación de negocio. HTTP 422.</summary>
        public static Result<T> UnprocessableEntity(string error) => new(error, ResultErrorType.UnprocessableEntity);


        /// <summary>Error interno no controlado. HTTP 500.</summary>
        public static Result<T> Failure(string error) => new(error, ResultErrorType.Failure);
    }
    /// <summary>
    /// Clasifica el tipo de error de un <see cref="Result{T}"/> fallido,
    /// permitiendo mapear a códigos de estado HTTP correspondientes.
    /// </summary>
    public enum ResultErrorType
    {

        Created,
        NoContent,
        BadRequest,
        Unauthorized,
        Forbidden,
        NotFound,
        Conflict,
        UnprocessableEntity,
        // Errores servidor
        Failure
    }
}