using System;

namespace Tumakov14.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeveloperOrganizationAttribute : Attribute
    {
        private string _developerName;
        private string _organizationName;

        public DeveloperOrganizationAttribute(string developerName, string organizationName)
        {
            _developerName = developerName;
            _organizationName = organizationName;
        }

        public string DeveloperName
        {
            get { return _developerName; }
        }

        public string OrganizationName
        {
            get { return _organizationName; }
        }
    }
}
