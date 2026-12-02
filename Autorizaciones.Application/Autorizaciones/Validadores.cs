using FluentValidation;

namespace Autorizaciones.Application.Autorizaciones;

public class ServicioRequestValidator : AbstractValidator<ServicioRequest>
{
    public ServicioRequestValidator()
    {
        RuleFor(x => x.TipoServicioId).GreaterThan(0);
        RuleFor(x => x.Descripcion).MaximumLength(300);
        RuleFor(x => x.MontoReclamado)
            .GreaterThan(0).WithMessage("El monto reclamado debe ser mayor que cero.")
            .PrecisionScale(18, 2, true).WithMessage("El monto admite máximo 2 decimales.");
    }
}

public class AutorizacionRequestValidator : AbstractValidator<AutorizacionRequest>
{
    public AutorizacionRequestValidator()
    {
        RuleFor(x => x.AfiliadoId).GreaterThan(0);
        RuleFor(x => x.IntermediarioId).GreaterThan(0);
        RuleFor(x => x.PrestadorId).GreaterThan(0);
        RuleFor(x => x.ContratanteId).GreaterThan(0);
        RuleFor(x => x.FechaServicio).NotEqual(default(DateOnly)).WithMessage("La fecha de servicio es obligatoria.");
        RuleFor(x => x.Observaciones).MaximumLength(500);
        RuleFor(x => x.Servicios)
            .NotEmpty().WithMessage("La autorización debe tener al menos un servicio.")
            .Must(s => s is null || s.Count <= 50).WithMessage("Máximo 50 servicios por autorización.");
        RuleForEach(x => x.Servicios).SetValidator(new ServicioRequestValidator());
    }
}
