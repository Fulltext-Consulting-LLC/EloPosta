using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Globalization;
using System.Windows.Data;
using System.ComponentModel;
using ELOPosta.config;

namespace ELOPosta
{
    class RowDataInfoValidationRule : ValidationRule
    {
        public String trackno { get; set; }
        public String exptype { get; set; }
        public String barcode { get; set; }
        public Boolean greened { get; set; }

        private List<String> excludeList;
        private String cfgControlFieldText;
        private String cfgControlFieldExcludeName;

        public override ValidationResult Validate(object value,
                CultureInfo cultureInfo)
        {
            excludeList = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEVALUES").Value.Split(',').ToList<String>();
            cfgControlFieldText = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value;
            cfgControlFieldExcludeName = PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEFIELDNAME").Value;
            BindingGroup group = (BindingGroup)value;
            StringBuilder error = new StringBuilder();

            // iterate over all of the properties
            // of this object - aggregating any validation errors
            foreach (object item in group.Items)
            {
                if (item != null && item.GetType() == typeof(System.Data.DataRowView))
                {
                    try
                    {
                        System.Data.DataRowView drv = item as System.Data.DataRowView;
                        //System.Windows.MessageBox.Show(drv.DataView.Table.Columns.GetType().ToString());
                        System.Data.DataColumnCollection dc = drv.Row.Table.Columns;
                        for (int i = 0; i < dc.Count; i++)
                        {
                            //System.Windows.MessageBox.Show(dc[i].ColumnName);
                            if (dc[i].ColumnName.Equals("TRACKNO"))
                            {
                                trackno = drv.Row.ItemArray[i] as String;
                            }
                            if (dc[i].ColumnName.Equals("EXPTYPE"))
                            {
                                exptype = drv.Row.ItemArray[i] as String;
                            }
                            if (dc[i].ColumnName.Equals("BARCODE"))
                            {
                                barcode = drv.Row.ItemArray[i] as String;
                            }
                            if (dc[i].ColumnName.Equals("Greened"))
                            {
                                try
                                {
                                    greened = Boolean.Parse((drv.Row.ItemArray[i] as String));
                                }
                                catch (Exception)
                                {
                                    greened = false;
                                }
                            }
                            string propertyError = this[dc[i].ColumnName];
                            if (! String.IsNullOrEmpty(propertyError))
                            {
                                error.Append((error.Length != 0 ? ", " : "") + propertyError);
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show(ex.Source + ex.StackTrace + ex.Message);
                        return new ValidationResult(false, ex.Message);
                    }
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

            if (error != null)
                return new ValidationResult(false, error.ToString());

            return ValidationResult.ValidResult;
        }

        public string this[string columnName]
        {
            get
            {
                // apply property level validation rules
                if (columnName == "Greened")
                {
                    if (!greened)
                        return "Keresse ki a küldemény vonalkódját az Ellenőrzés ablakban";
                }
                return "";
            }
        }

    }
}
