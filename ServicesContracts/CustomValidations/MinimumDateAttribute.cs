using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.CustomValidations
{
    public class MinimumDateAttribute : ValidationAttribute
    {
        private string DefaultMessage { get; set; } = "The date shoud not be older than {0}";
        private string OldDate { get; set; }
        public MinimumDateAttribute(string oldDate)
        {
            OldDate = oldDate;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return new ValidationResult("The date is Null");

            if (OldDate is null)
                return new ValidationResult("The old date is Null");

            if(DateTime.TryParse(value.ToString(), out DateTime date))
            {
                if (DateTime.TryParse(OldDate, out DateTime oldDate))
                {
                    if (date >= oldDate)
                        return ValidationResult.Success;

                    return new ValidationResult(string.Format(ErrorMessage ?? DefaultMessage, OldDate));
                }

                return new ValidationResult("Invalid old date");
            }

            return new ValidationResult("Invalid date");
        }
    }
}
