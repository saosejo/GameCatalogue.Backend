using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Permit.API.ApiUtilities
{
    public class ModelValidationException: Exception
    {
        public ModelStateDictionary ModelStateDictionary { get; set; }

        public ModelValidationException()
        {
            this.ModelStateDictionary = new ModelStateDictionary();
        }
        public ModelValidationException(ModelStateDictionary modelStateDictionary)
        {
            this.ModelStateDictionary = modelStateDictionary;
        }

        public ModelValidationException(string key, string errorMessage)
        {
            this.ModelStateDictionary.AddModelError(key, errorMessage);
        }

    }
}
