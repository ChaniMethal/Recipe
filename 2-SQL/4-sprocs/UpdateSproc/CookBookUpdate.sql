create or alter proc dbo.CookBookUpdate(
    @CookBookId int output,
    @CookBookName varchar(100),
    @UserId int,
    @DateCreated date,
    @Price decimal(6,2),
    @Active bit,
    @Message varchar(500) = '' output
)
as 
begin 
    declare @return int = 0

    if @CookBookName is null or LTRIM(RTRIM(@CookBookName)) = ''
    begin
    select @return = 1,
           @Message = 'Cookbook name cannot be blank.'
    goto finished
    end

    if @UserId = 0
    begin
        select @return = 1,
               @Message = 'User cannot be blank.'
        goto finished
    end

    select @CookBookId = nullif(@CookBookId, 0)

    if @CookBookId is null 
    BEGIN
        insert CookBook(CookBookName, UserId, DateCreated, Price, Active)
        values(@CookBookName, @UserId, @DateCreated, @Price, @Active)

        select @CookBookId = scope_identity()
    end 
    else 
    begin 
        update CookBook
        set 
            CookBookName = @CookBookName, 
            UserId = @UserId, 
            DateCreated = @DateCreated, 
            Price = @Price, 
            Active = @Active
        where CookBookId = @CookBookId
    end 

    finished:
    return @return
end 
go 

