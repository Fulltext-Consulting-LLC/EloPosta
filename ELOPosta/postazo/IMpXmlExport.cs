using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo
{
    /// <summary>
    /// Attributes to manage ettual definitions of "Elektronikus feladójegyzék műszaki specifikáció"
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Property |
                       System.AttributeTargets.Class)]
    public class EfjAttribute : System.Attribute
    {
        /// <summary>
        /// Required or Optional
        /// </summary>
        public bool Required { get; set; }
        /// <summary>
        /// Min lenght if it not empty/null
        /// </summary>
        public int MinLength { get; set; }
        /// <summary>
        /// max length / truncate over limit
        /// </summary>
        public int MaxLength { get; set; }
        /// <summary>
        /// List or single data
        /// </summary>
        public bool IsList { get; set; }
        /// <summary>
        /// For ENUMs, use Description instead of ToString
        /// </summary>
        public bool UseDescription { get; set; }

        /// <summary>
        /// construct it
        /// </summary>
        public EfjAttribute()
        {
            Required = false;
            MinLength = 0;
            MaxLength = 0;
            IsList = false;
            UseDescription = false;
        }
    }

    /// <summary>
    /// Exception during the EFJ XML Export
    /// </summary>
    public class EfjAttributeException : Exception
    {
        public EfjAttributeException() : base() { }
        public EfjAttributeException(string msg) : base(msg) { }
        public EfjAttributeException(string msg, Exception inner) : base(msg, inner) { }
    }

    public abstract class IMpXmlExport
    {
        protected static readonly log4net.ILog log = log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public abstract StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors);

        protected StringBuilder AppendXmlData(string xmlName, string propertyName, StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            //Type myType = MethodBase.GetCurrentMethod().DeclaringType;
            Type myType = this.GetType();
            if (builder != null)
            {
                if (!string.IsNullOrWhiteSpace(xmlName))
                {
                    if (!string.IsNullOrWhiteSpace(propertyName))
                    {
                        PropertyInfo pInfo = myType.GetProperty(propertyName); //.GetValue();
                        if (pInfo != null)
                        {
                            EfjAttribute efjAttribute = Attribute.GetCustomAttribute(pInfo, typeof(EfjAttribute)) as EfjAttribute;
                            var propValue = pInfo.GetValue(this);

                            // test if the value is a colletcion
                            if (propValue is System.Collections.ICollection)
                            {
                                System.Collections.ICollection elements = propValue as System.Collections.ICollection;
                                if (elements.Count > 0)
                                {
                                    //builder = builder.Append($"<{xmlName}>");
                                    foreach (var e in elements)
                                    {
                                        try
                                        {
                                            builder = AppendXmlValue(xmlName, propertyName, builder, myType, efjAttribute, e, validation_errors);
                                        }
                                        catch (Exception)
                                        {
                                            validation_errors.Add(new EfjValidationError()
                                            {
                                                Lvl = ValidationErrorLevel.WARNING,
                                                Message = $"XML Hiba. {propertyName} hibás!"
                                            });
                                        }
                                    }
                                    //builder = builder.Append($"</{xmlName}>");
                                }
                                else if (efjAttribute.Required)
                                {
                                    log.Error($"No {propertyName} property in {myType.Name}, altought it's required");
                                    validation_errors.Add(new EfjValidationError()
                                    {
                                        Lvl = ValidationErrorLevel.ERROR,
                                        Message = $"XML Hiba. {propertyName} kötelező!"
                                    });
                                    throw new EfjAttributeException($"XML Serialization Error. {propertyName} is required");
                                }
                            }
                            else // Atomic
                            {
                                try
                                {
                                    builder = AppendXmlValue(xmlName, propertyName, builder, myType, efjAttribute, propValue, validation_errors);
                                }
                                catch (Exception)
                                {
                                    validation_errors.Add(new EfjValidationError()
                                    {
                                        Lvl = ValidationErrorLevel.WARNING,
                                        Message = $"XML Hiba. {propertyName} hibás!"
                                    });
                                }
                            }
                        }
                        else
                        {
                            log.Error($"No {propertyName} property in {myType.Name}. A valid property name is required for XML serializaton");
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.WARNING,
                                Message = $"XML Hiba. {propertyName} ismeretlen a {myType.Name} típusban"
                            });
                            //throw new EfjAttributeException("XML Serialization Error. Property name is invalid");
                        }
                    }
                    else
                    {
                        log.Error($"Property name is NULL. A valid property name is required for XML serializaton in {myType.Name}");
                        validation_errors.Add(new EfjValidationError()
                        {
                            Lvl = ValidationErrorLevel.INFO,
                            Message = $"XML Hiba. Üres attributum a {myType.Name} típusban"
                        });
                        //throw new EfjAttributeException("XML Serialization Error. Property name is NULL");
                    }
                }
                else
                {
                    log.Error($"Property name is NULL. A valid XmlName is required for XML serializaton in {myType.Name}");
                    validation_errors.Add(new EfjValidationError()
                    {
                        Lvl = ValidationErrorLevel.INFO,
                        Message = $"XML Hiba. Üres Xml attributum a {myType.Name} típusban"
                    });
                    //throw new EfjAttributeException("XML Serialization Error. XmlName name is NULL");
                }
            }
            else
            {
                log.Error($"StringBuilder is NULL. A StringBuilder instace is required for XML serializaton in {myType.Name}");
                validation_errors.Add(new EfjValidationError()
                {
                    Lvl = ValidationErrorLevel.CRITICAL,
                    Message = $"XML technikai hiba!"
                });
                throw new EfjAttributeException("XML Serialization Error. Stringbuilder is NULL");
            }
            return builder;
        }

        private StringBuilder AppendXmlValue(
            string xmlName,
            string propertyName,
            StringBuilder builder,
            Type myType,
            EfjAttribute efjAttribute,
            object propValue,
            List<EfjValidationError> validation_errors)
        {
            if (propValue != null)
            {
                string propValueStr;
                if (propValue is string)
                {
                    propValueStr = propValue as string;
                }
                else
                {
                    propValueStr = propValue.ToString();
                }
                //test for minLength
                if (propValueStr.Length < efjAttribute.MinLength)
                {
                    log.Info($"Minimum length of {propertyName} property in {efjAttribute.MinLength}.");
                    validation_errors.Add(new EfjValidationError()
                    {
                        Lvl = ValidationErrorLevel.WARNING,
                        Message = $"{propertyName} minimális hossza {efjAttribute.MinLength}!"
                    });
                    throw new EfjAttributeException($"XML Serialization Error. {propertyName} shorter than minimum!");
                }
                //test for maxLength
                if (efjAttribute.MaxLength > 0 && propValueStr.Length > efjAttribute.MaxLength)
                {
                    log.Error($"Maximum length of {propertyName} property is {efjAttribute.MaxLength}.");
                    validation_errors.Add(new EfjValidationError()
                    {
                        Lvl = ValidationErrorLevel.WARNING,
                        Message = $"{propertyName} maximális hossza {efjAttribute.MaxLength}!"
                    });
                    throw new EfjAttributeException($"XML Serialization Error. {propertyName} longer than maximum!");
                }
                builder = builder.Append($"<{xmlName}>{xmlEscape(propValueStr)}</{xmlName}>\n");
            }
            else if (efjAttribute != null && efjAttribute.Required)
            {
                log.Error($"No {propertyName} property in {myType.Name}, but required!");
                throw new EfjAttributeException($"XML Serialization Error. {propertyName} is required");
            }
            return builder;
        }

        /// <summary>
        /// A posta dokumentáció még szigorúbb mint az xml szabvány, nem engedi a kisebb/nagyobb jeleket még escape szekvenciaként sem
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private string xmlEscape(string data)
        {
            if (string.IsNullOrEmpty(data)) return data;
            data = data.Replace('<', '(').Replace('>', ')');
            data = System.Security.SecurityElement.Escape(data);
            return data;
        }
    }
}
