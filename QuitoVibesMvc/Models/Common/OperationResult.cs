namespace QuitoVibesMvc.Models.Common
{
    /// <summary>Error de validación asociado a un campo (vacío = error general).</summary>
    public record ValidationError(string Campo, string Mensaje);

    /// <summary>
    /// Resultado uniforme de las operaciones de negocio. Reemplaza las tuplas (bool, string)
    /// y permite que MVC (ModelState) y la API (ProblemDetails) reporten los mismos errores.
    /// </summary>
    public class OperationResult
    {
        public List<ValidationError> Errors { get; } = new();
        public bool Success => Errors.Count == 0;
        public string? ErrorMessage => Success ? null : string.Join(" ", Errors.Select(e => e.Mensaje));

        public static OperationResult Ok() => new();

        public static OperationResult Fail(string campo, string mensaje)
        {
            var r = new OperationResult();
            r.Errors.Add(new ValidationError(campo, mensaje));
            return r;
        }

        public static OperationResult Fail(IEnumerable<ValidationError> errores)
        {
            var r = new OperationResult();
            r.Errors.AddRange(errores);
            return r;
        }
    }

    public class OperationResult<T> : OperationResult
    {
        public T? Value { get; private set; }

        public static OperationResult<T> Ok(T value) => new() { Value = value };

        public new static OperationResult<T> Fail(string campo, string mensaje)
        {
            var r = new OperationResult<T>();
            r.Errors.Add(new ValidationError(campo, mensaje));
            return r;
        }

        public new static OperationResult<T> Fail(IEnumerable<ValidationError> errores)
        {
            var r = new OperationResult<T>();
            r.Errors.AddRange(errores);
            return r;
        }
    }
}
