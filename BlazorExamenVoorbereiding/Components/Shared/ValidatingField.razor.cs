using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorExamenVoorbereiding.Components.Shared
{
    public class ValidationRule<T>
    {
        public string Description { get; set; } = string.Empty;

        public Func<T, bool> Validate { get; set; } = _ => false;

        public bool IsValid { get; set; }
    }
    public partial class ValidatingField<T>
    {
        [Parameter]
        public T Field { get; set; } = default!;
        [Parameter]
        public int MinLength { get; set; } = 20;
        [Parameter]
        public IList<ValidationRule<T>> ValidationRules { get; set; }
       = new List<ValidationRule<T>>();
        private bool HasValue
        {
            get
            {
                object? value = Field;

                if (value is null)
                    return false;

                if (value is string str)
                    return !string.IsNullOrWhiteSpace(str);

                return true;
            }
        }
        protected override void OnParametersSet()
        {
            Validate();
        }
        public virtual void Validate()
        {
            foreach (var rule in ValidationRules)
            {
                rule.IsValid = HasValue && rule.Validate(Field);
            }
        }
        public virtual int GetStrengthPercentage()
        {
            if (ValidationRules.Count == 0)
                return 0;

            int validRules = ValidationRules.Count(r => r.IsValid);

            return (int)Math.Round(
                (double)validRules / ValidationRules.Count * 100
            );
        }
        public virtual Color GetStrengthColor()
        {
            return GetStrengthPercentage() switch
            {
                <= 20 => Color.Error,
                <= 60 => Color.Warning,
                <= 80 => Color.Info,
                _ => Color.Success
            };

        }
        public virtual string GetStrengthText()
        {
            return GetStrengthPercentage() switch
            {
                <= 20 => "Zwak",
                <= 60 => "Matig",
                <= 80 => "Goed",
                _ => "Sterk"
            };
        }

    }
}
