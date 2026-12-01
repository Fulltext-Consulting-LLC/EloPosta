using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using ELOPosta.config;

namespace ELOPosta
{
    class RowDataErrorInfo : IDataErrorInfo
    {
        public String trackno { get; set; }
        public String exptype { get; set; }
        public String barcode { get; set; }
        public Boolean greened { get; set; }

        private List<String> excludeList = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEVALUES").Value.Split(',').ToList<String>();
        private String cfgControlFieldText = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value;
        private String cfgControlFieldExcludeName = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEFIELDNAME").Value;

        #region IDataErrorInfo Members

        public string Error
        {
            get
            {
                StringBuilder error = new StringBuilder();
                System.Windows.MessageBox.Show("RowDataErrorInfo.error.get");

                // iterate over all of the properties
                // of this object - aggregating any validation errors
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(this);
                foreach (PropertyDescriptor prop in props)
                {
                    string propertyError = this[prop.Name];
                    if (! String.IsNullOrEmpty(propertyError))
                    {
                        error.Append((error.Length != 0 ? ", " : "") + propertyError);
                    }
                }

                // apply object level validation rules
                if (String.IsNullOrEmpty(trackno))
                {
                    if (excludeList.IndexOf(exptype) > 0)
                    {
                        error.Append((error.Length != 0 ? ", " : "") +
                                      "Kötelező RAGSZÁM-ot megadni");
                    }
                }

                return error.ToString();
            }
        }

        public string this[string columnName]
        {
            get
            {
                // apply property level validation rules
                if (columnName == "Greened")
                {
                    if (!greened )
                        return "Keresse ki a küldemény vonalkódját az Ellenőrzés ablakban";
                }
                return "";
            }
        }

        #endregion
    }
}
