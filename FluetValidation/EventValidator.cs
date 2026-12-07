using System.Linq.Expressions;
using FluentValidation;
using завдання2.Dtos;
using завдання2.Models;

namespace завдання2.FluetValidation
{
    internal static class EventValidationRules
    {
        public static void ApplyEventRules<T>(
            this AbstractValidator<T> validator,
            Expression<Func<T, string>> name,
            Expression<Func<T, string>> description,
            Expression<Func<T, EventStatus>> status,
            Expression<Func<T, DateTime>> date,
            Expression<Func<T, string>> venue)
        {
            validator.RuleFor(name)
                .NotEmpty().WithMessage("Назва події є обов'язковою.")
                .MinimumLength(2).WithMessage("Назва події повинна містити щонайменше 2 символи.")
                .MaximumLength(100).WithMessage("Назва події не може перевищувати 100 символів.");

            validator.RuleFor(description)
                .NotEmpty().WithMessage("Опис події є обов'язковим.");

            validator.RuleFor(status)
                .IsInEnum().WithMessage("Статус події повинен бути дійсним значенням перерахування EventStatus.");

            validator.RuleFor(date)
                .GreaterThan(DateTime.UtcNow).WithMessage("Дата події повинна бути в майбутньому.");

            validator.RuleFor(venue)
                .NotEmpty().WithMessage("Місце проведення події є обов'язковим.")
                .MinimumLength(5).WithMessage("Місце проведення події повинно містити щонайменше 5 символів.");
        }
    }

    public class CreateEventDtoValidator : AbstractValidator<CreateEventDto>
    {
        public CreateEventDtoValidator()
        {
            this.ApplyEventRules(
                e => e.Name,
                e => e.Description,
                e => e.EventStatus,
                e => e.EventDate,
                e => e.Venue);
        }
    }

    public class UpdateEventDtoValidator : AbstractValidator<UpdateEventDto>
    {
        public UpdateEventDtoValidator()
        {
            this.ApplyEventRules(
                e => e.Name,
                e => e.Description,
                e => e.EventStatus,
                e => e.EventDate,
                e => e.Venue);
        }
    }
}
