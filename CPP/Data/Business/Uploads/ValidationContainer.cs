using System;

namespace CPP.Data.Business.Uploads
{
    public class ValidationContainer<T> where T : class
    {
        public object this[string propertyName] {
            get { return this.Data.GetType().GetProperty(propertyName)?.GetValue(this.Data, null); }
        }
        
        public T Data { get; set; }
        
        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; } = string.Empty;
        
        public ValidationContainer(T data)
        {
            this.Data = data;
        }
    }
}
