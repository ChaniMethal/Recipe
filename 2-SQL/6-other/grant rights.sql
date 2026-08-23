use RecipeDB
go 
--select concat('grant execute on ', r.ROUTINE_NAME,' to approle')
--from INFORMATION_SCHEMA.ROUTINES r
--where r.ROUTINE_NAME not like '%gener%'
--and r.ROUTINE_NAME not like '%colna%'

grant execute on UsersUpdate to approle
grant execute on CourseGet to approle
grant execute on TestCourse to approle
grant execute on PrepStepsGet to approle
grant execute on RecipeGet to approle
grant execute on MealDesc to approle
grant execute on RecipeDelete to approle
grant execute on RecipeUpdate to approle
grant execute on CookBookDelete to approle
grant execute on CookBookRecipeDelete to approle
grant execute on CoursesDelete to approle
grant execute on CuisineDelete to approle
grant execute on IngredientDelete to approle
grant execute on MeasurementDelete to approle
grant execute on PrepStepsDelete to approle
grant execute on RecipeIngredientDelete to approle
grant execute on UsersDelete to approle
grant execute on CookBookGet to approle
grant execute on CookBookRecipeGet to approle
grant execute on CoursesGet to approle
grant execute on RecipeDashboardGet to approle
grant execute on IngredientGet to approle
grant execute on MealListGet to approle
grant execute on MeasurementTypeGet to approle
grant execute on RecipeIngredientGet to approle
grant execute on PresidentGet to approle
grant execute on RecipeStepsGet to approle
grant execute on CookBookAutoCreate to approle
grant execute on RecipeChangeStatus to approle
grant execute on RecipeClone to approle
grant execute on CookBookUpdate to approle
grant execute on CourseUpdate to approle
grant execute on CuisineUpdate to approle
grant execute on IngredientUpdate to approle
grant execute on RecipeDesc to approle
grant execute on MeasurementUpdate to approle
grant execute on PrepStepsUpdate to approle
grant execute on UserUpdate to approle
grant execute on UsersGet to approle
grant execute on CuisineGet to approle