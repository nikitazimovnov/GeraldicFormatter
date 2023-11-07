using System;

namespace Processing
{
    class GeraldicSign
    {
        internal string Name { get; } = string.Empty;

        internal string Type { get; } = string.Empty;

        internal string Picture { get; } = string.Empty;

        internal string Description { get; } = string.Empty;

        internal string Semantics { get; } = string.Empty;

        internal string CertificateHolderName { get; } = string.Empty;

        internal DateTime? RegistrationDate { get; } = null;

        internal int? RegistrationNumber { get; } = null;

        internal string GlobalID { get; } = string.Empty;

        internal GeraldicSign(string name, string type, string picture,
            string description, string semantics, string certificateHolderName,
            DateTime registrationDate, string registrationNumber, string globalID)
        {
            Name = name;
            Type = type;
            Picture = picture;
            Description = description;
            Semantics = semantics;
            CertificateHolderName = certificateHolderName;
            RegistrationDate = registrationDate;
            GlobalID = globalID;

            RegistrationNumber = int.Parse(registrationNumber[5..registrationNumber.IndexOf('/')]);
        }
    }
}
