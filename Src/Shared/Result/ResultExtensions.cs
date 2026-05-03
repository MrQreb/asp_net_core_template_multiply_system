using Microsoft.AspNetCore.Mvc;

namespace WepAPI.Src.Shared.Result
{
    /// <summary>
    /// Métodos de extensión para convertir un <see cref="Result{T}"/>
    /// en una respuesta HTTP <see cref="IActionResult"/>.
    /// </summary>
    public static class ResultExtensions
    {
        /// <summary>
        /// Convierte un <see cref="Result{T}"/> en su <see cref="IActionResult"/> correspondiente,
        /// mapeando automáticamente el tipo de error al código de estado HTTP adecuado.
        /// </summary>
        /// <typeparam name="T">Tipo del valor encapsulado en el resultado.</typeparam>
        /// <param name="result">El resultado de la operación a convertir.</param>
        /// <returns>
        /// <list type="bullet">
        ///   <item><description><b>200 OK</b> con el valor, si <see cref="Result{T}.IsSuccess"/> es <c>true</c>.</description></item>
        ///   <item><description><b>404 Not Found</b> si el error es <see cref="ResultErrorType.NotFound"/>.</description></item>
        ///   <item><description><b>409 Conflict</b> si el error es <see cref="ResultErrorType.Conflict"/>.</description></item>
        ///   <item><description><b>401 Unauthorized</b> si el error es <see cref="ResultErrorType.Unauthorized"/>.</description></item>
        ///   <item><description><b>500 Internal Server Error</b> para cualquier otro tipo de error.</description></item>
        /// </list>
        /// </returns>
        /// <example>
        /// <code>
        /// public async Task&lt;IActionResult&gt; Create([FromBody] CreateUsuarioDto dto)
        /// {
        ///     var result = await _service.Create(dto);
        ///     return result.ToActionResult();
        /// }
        /// </code>
        /// </example>
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value);

            return result.ErrorType switch
            {

                ResultErrorType.Created => new ObjectResult(result.Value) { StatusCode = 201 },

                ResultErrorType.NoContent => new NoContentResult(),

                ResultErrorType.BadRequest => new BadRequestObjectResult(new { message = result.Error }),

                ResultErrorType.Unauthorized => new UnauthorizedObjectResult(new { message = result.Error }),

                ResultErrorType.Forbidden => new ObjectResult(new { message = result.Error }) { StatusCode = 403 },

                ResultErrorType.NotFound => new NotFoundObjectResult(new { message = result.Error }),

                ResultErrorType.Conflict => new ConflictObjectResult(new { message = result.Error }),

                ResultErrorType.UnprocessableEntity => new UnprocessableEntityObjectResult(new { message = result.Error }),

                _ => new ObjectResult(new { message = result.Error }) { StatusCode = 500 }
            };
        }
    }
}