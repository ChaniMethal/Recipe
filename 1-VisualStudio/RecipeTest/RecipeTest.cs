
using NUnit.Framework.Internal;
using NUnit.Framework.Legacy;
using System.Configuration;
using System.Data;

namespace RecipeTest
{
    public class RecipeTest
    {
        //string connstring = ConfigurationManager.ConnectionStrings["devconn"].ConnectionString;
        string testconnstring = ConfigurationManager.ConnectionStrings["unittestconn"].ConnectionString;

        [SetUp]
        public void Setup()
        {
            DBManager.SetConnectionString(testconnstring, true);
        }

        private DataTable GetDataTable(string sql)
        {
            DataTable dt = new();
            DBManager.SetConnectionString(testconnstring, false);
            dt = SQLUtility.GetDataTable(sql);
            //DBManager.SetConnectionString(connstring, false);
            return dt;
        }
        private int GetFirstColumnFirstRowValue(string sql)
        {
            int n = 0;
            DBManager.SetConnectionString(testconnstring, false);
            n = SQLUtility.GetFirstColumnFirstRowValue(sql);
            //DBManager.SetConnectionString(connstring, false);
            return n;
        }
        private void ExecuteSQL(string sql)
        {
            DBManager.SetConnectionString(testconnstring, false);
            SQLUtility.ExecuteSQL(sql);
            //DBManager.SetConnectionString(connstring, false);
        }
        [Test]
        [TestCase("Yehuda", "Test1", "2015-01-01", 230)]
        [TestCase("Yisrael", "Test2", "2024-04-15", 180)]
        public void InsertNewRecipe(string firstname, string lastname,
    DateTime datecreated, int calories)
        {
            int userid = GetFirstColumnFirstRowValue(
                "select top 1 userid from users");

            int cuisineid = GetFirstColumnFirstRowValue(
                "select top 1 cuisineid from cuisine");

            Assume.That(userid > 0, "Can't run test no users in DB");
            Assume.That(cuisineid > 0, "Can't run test no cuisines in DB");

            string recipename = firstname + " " + lastname + " " +
                DateTime.Now.ToString("yyyMMddHHmmss");

            TestContext.Out.WriteLine("insert recipe with name = " + recipename);

            bizRecipe rec = new();

            rec.RecipeName = recipename;
            rec.UserId = userid;
            rec.CuisineId = cuisineid;
            rec.DateCreated = datecreated;
            rec.Calories = calories;

            rec.Save();

            int newid = GetFirstColumnFirstRowValue(
                "select top 1 recipeid from recipe where recipename = '" +
                recipename + "' order by recipeid desc");

            int pkid = rec.RecipeId;

            ClassicAssert.IsTrue(newid > 0,
                "recipe with name = " + recipename + " is not found in DB");

            ClassicAssert.IsTrue(pkid > 0,
                "Primary key not updated in property.");

            ClassicAssert.IsTrue(pkid == newid,
                "RecipeId does not match primary key in DB.");

            TestContext.Out.WriteLine("recipe with name " + recipename +
                " is found in db with pk value = " + newid);

            TestContext.Out.WriteLine("new primary key = " + pkid);
        }
        [Test]
        public void DeleteRecipeWithDraftStatus()
        {
            string sql = @"
        select top 1 r.*
        from Recipe r
        left join IngredientDesc i on i.RecipeId = r.RecipeId
        left join PrepSteps p on p.RecipeId = r.RecipeId
        left join MealCourseRecipe m on m.RecipeId = r.RecipeId
        left join CookBookRecipe c on c.RecipeId = r.RecipeId
        where r.RecipeStatus = 'draft'
        and i.IngredientId is null
        and p.PrepStepsId is null
        and m.MealCourseRecipeId is null
        and c.CookBookRecipeId is null";

            DataTable dt = GetDataTable(sql);

            int recipeid = 0;
            string recipedesc = "";

            if (dt.Rows.Count > 0)
            {
                recipeid = (int)dt.Rows[0]["RecipeId"];
                recipedesc = dt.Rows[0]["RecipeName"].ToString();
            }

            Assume.That(recipeid > 0, "No draft recipes in DB.");

            TestContext.Out.WriteLine("existing draft recipe, with id = " + recipeid + " " + recipedesc);
            TestContext.Out.WriteLine("ensure that app can delete draft recipe " + recipeid);

            bizRecipe rec = new();
            rec.Load(recipeid);
            rec.Delete();

            DataTable dtafterdelete = GetDataTable(
                "select * from Recipe where RecipeId = " + recipeid);

            ClassicAssert.IsTrue(dtafterdelete.Rows.Count == 0,
                "draft recipe was not deleted");

            TestContext.Out.WriteLine("Draft recipe with id = " + recipeid + " " + recipedesc + " was deleted");
        }
        [Test]
        public void DeleteRecipeWithArchivedRecipe()
        {
            string sql = @"
            select top 1 r.*
            from Recipe r
            left join IngredientDesc i on i.RecipeId = r.RecipeId
            left join PrepSteps p on p.RecipeId = r.RecipeId
            left join MealCourseRecipe m on m.RecipeId = r.RecipeId
            left join CookBookRecipe c on c.RecipeId = r.RecipeId
            where DateDiff(day, r.DateArchived, GETDATE()) > 30
            and i.IngredientId is null
            and p.PrepStepsId is null
            and m.MealCourseRecipeId is null
            and c.CookBookRecipeId is null";

            DataTable dt = GetDataTable(sql);
            int recipeid = 0;
            string recipedesc = "";

            if (dt.Rows.Count > 0)
            {
                recipeid = (int)dt.Rows[0]["RecipeId"];
                recipedesc = dt.Rows[0]["RecipeName"].ToString();
            }
            Assume.That(recipeid > 0, "No archived recipes in DB.");
            TestContext.Out.WriteLine("existing archived recipe, with id = " + recipeid + " " + recipedesc);
            TestContext.Out.WriteLine("ensure that app can delete archived recipe " + recipeid);
            Recipe.Delete(dt);
            DataTable dtafterdelete = GetDataTable("select * from Recipe where RecipeId = " + recipeid);
            ClassicAssert.IsTrue(dtafterdelete.Rows.Count == 0, "archived recipe was not deleted");
            TestContext.Out.WriteLine("Archived recipe with id = " + recipeid + " " + recipedesc + " was deleted");
        }

        [Test]
        public void GetFirstColumnFirstRowValueAsString()
        {
            string s = SQLUtility.GetFirstColumnFirstRowValueAsString(
                "select top 1 LastName from users where LastName is not null"
            );

            TestContext.Out.WriteLine("lastname = [" + s + "]");

            ClassicAssert.IsTrue(s != "", "Should return a lastname");
        }
        [Test]
        public void ChangeExistingRecipeToInvalidCuisineId()
        {
            int recipeid = GetExistingRecipeId();
            Assume.That(recipeid > 0, "No recipes in DB, can't run test");

            DataTable dt = Recipe.Load(recipeid);

            dt.Rows[0]["CuisineId"] = -1;

            Exception ex = Assert.Throws<Exception>(() => Recipe.Save(dt));

            TestContext.Out.WriteLine(ex.Message);
        }
        [Test]
        public void ChangeExistingRecipeDateCreatedToInvalidDate()
        {
            int recipeid = GetFirstColumnFirstRowValue(
                "select top 1 recipeid from recipe where DatePublished is not null");

            Assume.That(recipeid > 0, "No published recipes in DB, can't run test");

            bizRecipe rec = new();
            rec.Load(recipeid);

            DateTime datepublished = rec.DatePublished.Value;
            DateTime invalidDateCreated = datepublished.AddDays(1);

            TestContext.Out.WriteLine("DatePublished = " + datepublished);
            TestContext.Out.WriteLine("Change DateCreated to invalid date = " + invalidDateCreated);

            rec.DateCreated = invalidDateCreated;

            Exception ex = Assert.Throws<Exception>(() => rec.Save());

            TestContext.Out.WriteLine(ex.Message);
        }

        [Test]
        public void ChangeExistingDuplicateRecipeName()
        {
            int recipeid = GetExistingRecipeId();
            Assume.That(recipeid > 0, "No recipes in DB, can't run test");

            string recipename = SQLUtility.GetFirstColumnFirstRowValueAsString(
                "select top 1 recipename from recipe where recipeid <> " + recipeid
            );

            Assume.That(recipename != "", "No other recipe name found");

            TestContext.Out.WriteLine("change recipename to duplicate name " + recipename);

            DataTable dt = Recipe.Load(recipeid);

            dt.Rows[0]["RecipeName"] = recipename;

            Exception ex = Assert.Throws<Exception>(() => Recipe.Save(dt));

            TestContext.Out.WriteLine(ex.Message);
        }
        [Test]
        public void ChangeExistingRecipeCalories()
        {
            int recipeid = GetExistingRecipeId();

            Assume.That(recipeid > 0, "No recipes in DB, can't run test");

            int calories = GetFirstColumnFirstRowValue(
                "select calories from Recipe where recipeid = " + recipeid);

            TestContext.Out.WriteLine("Calories for recipeid " + recipeid + " is " + calories);

            calories = calories + 1;

            TestContext.Out.WriteLine("change calories to " + calories);

            bizRecipe rec = new();
            rec.Load(recipeid);
            rec.Calories = calories;
            rec.Save();

            int newcalories = GetFirstColumnFirstRowValue(
                "select calories from Recipe where recipeid = " + recipeid);

            ClassicAssert.IsTrue(newcalories == calories,
                "calories for recipe (" + recipeid + ") = " + newcalories);

            TestContext.Out.WriteLine("calories for recipe (" + recipeid + ") = " + newcalories);
        }
        [Test]
        public void DeleteRecipe()
        {
            DataTable dt = GetDataTable(
       "select top 1 r.* from recipe r " +
       "where isnull(r.RecipeStatus, '') <> 'draft' " +
       "and (r.DateArchived is null or datediff(day, r.DateArchived, getdate()) <= 30) " +
       "order by r.recipeid desc"
   );

            int recipeid = 0;
            string recipedesc = "";

            if (dt.Rows.Count > 0)
            {
                recipeid = (int)dt.Rows[0]["recipeid"];
                recipedesc = dt.Rows[0]["RecipeName"].ToString();
            }

            Assume.That(recipeid > 0, "No non-deletable recipes in DB, can't run test");

            TestContext.Out.WriteLine("existing non-deletable recipe, with id = " + recipeid + " " + recipedesc);
            TestContext.Out.WriteLine("ensure that app cannot delete recipe " + recipeid);

            bizRecipe recipe = new();
            Exception ex = Assert.Throws<Exception>(() => recipe.Delete(dt));

            TestContext.Out.WriteLine(ex.Message);

            DataTable dtafterdelete = GetDataTable(
                "select * from Recipe where RecipeId = " + recipeid
            );

            ClassicAssert.IsTrue(dtafterdelete.Rows.Count == 1, "non-deletable recipe was deleted");
        }

        [Test]
        public void LoadRecipe()
        {
            int recipeid = GetExistingRecipeId();

            Assume.That(recipeid > 0, "No recipes in DB, can't run test");

            TestContext.Out.WriteLine("existing recipe with id = " + recipeid);
            TestContext.Out.WriteLine("ensure that app loads recipe " + recipeid);

            bizRecipe rec = new();
            rec.Load(recipeid);

            int loadedid = rec.RecipeId;
            string recipename = rec.RecipeName;

            ClassicAssert.IsTrue(loadedid == recipeid && recipename != "",
                loadedid + " <> " + recipeid + " RecipeName = " + recipename);

            TestContext.Out.WriteLine("Loaded recipe (" + loadedid + ") RecipeName = " + recipename);
        }

        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void GetListOfRecipes(bool includeblank)
        {
            int recipecount = GetFirstColumnFirstRowValue("select total = count(*) from recipe");
            if(includeblank == true) { recipecount = recipecount + 1; }
            Assume.That(recipecount > 0, "No recipe in DB, can't test");
            TestContext.Out.WriteLine("Num of recipes in DB = " + recipecount);
            TestContext.Out.WriteLine("Ensure that num of rows return by app matches " + recipecount);

            bizRecipe r = new();
            var lst = r.GetList(includeblank);

            ClassicAssert.IsTrue(lst.Count == recipecount, "num rows returned by app (" + lst.Count + ") <> ");
            TestContext.Out.WriteLine("Number of rows in Recipes return by app = " + lst.Count);
        }
        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void GetListOfIngredients(bool includeblank)
        {
            int ingredientcount = GetFirstColumnFirstRowValue("select total = count(*) from Ingredient");
            if (includeblank == true) { ingredientcount = ingredientcount + 1; }
            Assume.That(ingredientcount > 0, "No ingredient in DB, can't test");
            TestContext.Out.WriteLine("Num of ingredients in DB = " + ingredientcount);
            TestContext.Out.WriteLine("Ensure that num of rows return by app matches " + ingredientcount);

            bizIngredient i = new();
            var lst = i.GetList(includeblank);

            ClassicAssert.IsTrue(lst.Count == ingredientcount, "num rows returned by app (" + lst.Count + ") <> ");
            TestContext.Out.WriteLine("Number of rows in Ingredients return by app = " + lst.Count);
        }
        [Test]
        public void SearchRecipe()
        {
            string recipename = "r";
            int recipecount = GetFirstColumnFirstRowValue($"select total = count(*) from recipe where recipename like '%{recipename}%'");
            TestContext.WriteLine("Num of search results in DB = " + recipecount);
            TestContext.WriteLine("Ensure that num of rows return by app matches " + recipecount);
            bizRecipe r = new();
            List<bizRecipe> lst = r.Search(recipename);
            ClassicAssert.IsTrue(lst.Count == recipecount, "num rows returned by search (" + lst.Count + ") <> " + recipecount);
            TestContext.WriteLine("Number of rows in search results return by app = " + lst.Count);
        }
        [Test]
        public void SearchIngredient()
        {
            string ingredientname = "i";
            int ingredientcount = GetFirstColumnFirstRowValue($"select total = count(*) from ingredient where ingredientname like '%{ingredientname}%'");
            TestContext.WriteLine("Num of search results in DB = " + ingredientcount);
            TestContext.WriteLine("Ensure that num of rows return by app matches " + ingredientcount);
            bizIngredient i = new();
            List<bizIngredient> lst = i.Search(ingredientname);
            ClassicAssert.IsTrue(lst.Count == ingredientcount, "num rows returned by search (" + lst.Count + ") <> " + ingredientcount);
            TestContext.WriteLine("Number of rows in search results return by app = " + lst.Count);
        }
        private int GetExistingRecipeId()
        {
            return GetFirstColumnFirstRowValue("select top 1 recipeid from recipe");
        }
    }
}