create or alter procedure dbo.IngredientGet(
    @IngredientId int = 0,
    @IngredientName varchar(100) = '',
    @All bit = 0,
    @Message varchar(500) = '' output,
    @IncludeBlank bit = 0
)
as
begin
    declare @return int = 0

    select @All = isnull(@All,0),
        @IngredientId = isnull(@IngredientId,0)

    select m.IngredientId, m.IngredientName
    from Ingredient m
    where m.IngredientId = @IngredientId
        or @All = 1
        or (
            @IngredientName <> ''
            and m.IngredientName like '%' + @IngredientName + '%'
        )

    union all

    select IngredientId = 0, IngredientName = ''
    where @IncludeBlank = 1

    order by IngredientName

    return @return
end
go