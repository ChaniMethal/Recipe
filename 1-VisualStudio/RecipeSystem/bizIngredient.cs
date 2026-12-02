using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeSystem
{
    public class bizIngredient: bizObject<bizIngredient>
    {
        private int _ingredientid;
        private string _ingredientname = "";
        public List<bizIngredient> Search(string ingrednameval)
        {
            SqlCommand cmd = SQLUtility.GetSqlCommand(this.GetSprocName);
            SQLUtility.SetParamValues(cmd, "IngredientName", ingrednameval);
            DataTable dt = SQLUtility.GetDataTable(cmd);
            return this.GetListFromDataTable(dt);
        }
        public int IngredientId
        {
            get { return _ingredientid; }
            set
            {
                if (_ingredientid != value)
                {
                    _ingredientid = value;
                    InvokePropertyChanged();
                }
            }
        }
        public string IngredientName
        {
            get { return _ingredientname; }
            set
            {
                if (_ingredientname != value)
                {
                    _ingredientname = value;
                    InvokePropertyChanged();
                }
            }
        }
    }
}
