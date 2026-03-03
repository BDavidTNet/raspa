using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public abstract class ValidationEsAttribute : ValidationAttribute
    {

        protected string GetLabel(ValidationContext validationContext)
        {
            string propertyName = validationContext.MemberName ?? "";
            var displayAttr = validationContext.ObjectType.GetProperty(propertyName)?.GetCustomAttribute<DisplayAttribute>();
            return !string.IsNullOrWhiteSpace(displayAttr?.Name) ? $"{displayAttr.Name} [{propertyName}]" : propertyName;
        }

    }

}
