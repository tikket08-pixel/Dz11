using System;

namespace Tumakov14.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        private string _developerName;
        private string _developmentDate;

        public DeveloperInfoAttribute(string developerName) : this(developerName, "не указана")
        {
        }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            _developerName = developerName;
            _developmentDate = developmentDate;
        }

        public string DeveloperName
        {
            get { return _developerName; }
        }

        public string DevelopmentDate
        {
            get { return _developmentDate; }
        }
    }
}
