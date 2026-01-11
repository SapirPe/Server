--------------Meals-------------------------
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	Insert Meals - it can be in the initialize(all 250 rows) or after(only one)
-- =============================================
CREATE OR ALTER PROCEDURE InsertMeal
    @name NVARCHAR(255),
    @category VARCHAR(100) = NULL,
    @area VARCHAR(100) = NULL,
    @instructions NVARCHAR(MAX) = NULL,
    @image VARCHAR(500) = NULL,
    @video VARCHAR(500) = NULL,
    @source VARCHAR(500) = NULL,
    @ingredients NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        IF (@ingredients IS NULL OR LTRIM(RTRIM(@ingredients)) = '')
            THROW 50001, 'Ingredients are required', 1;

        INSERT INTO dbo.MealsTable ([name], [category], [area], [instructions], [image], [video], [source])
        VALUES (@name, @category, @area, @instructions, @image, @video, @source);

        DECLARE @mealId INT = CAST(SCOPE_IDENTITY() AS INT);

        ;WITH x AS
        (
            SELECT LTRIM(RTRIM(T.c.value('.', 'nvarchar(255)'))) AS ingredient
            FROM (
                SELECT CAST(
                    '<i>' + REPLACE(ISNULL(@ingredients, N''), ',', '</i><i>') + '</i>'
                    AS XML
                ) AS xm
            ) A
            CROSS APPLY A.xm.nodes('/i') T(c)
        )
        INSERT INTO dbo.IngredientTable (mealId, ingredientName)
        SELECT DISTINCT @mealId, ingredient
        FROM x
        WHERE ingredient <> N'';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	Returns all meals from DB (including ingredients as CSV)
-- =============================================
CREATE OR ALTER PROCEDURE GetAllMeals
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.id,
        m.name,
        m.category,
        m.area,
        m.instructions,
        m.image,
        m.video,
        m.source,

        -- Ingredients as CSV
        --STUFF בעצם מוחק את הפסיק הראשון שנוצר
        STUFF((
            SELECT ',' + i.ingredientName --אנחנו מייצרים פלטים עם פסיק לפני כל מרכיב
            FROM IngredientTable i
            WHERE i.mealId = m.id
            FOR XML PATH(''), TYPE --  מאחד את כל הפלטים לשורה אחת-מחרוזת
        ).value('.', 'nvarchar(max)'), 1, 1, '') AS ingredients

    FROM MealsTable m
    ORDER BY m.name;
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	Returns all meals that contains the written text
-- =============================================
CREATE OR ALTER PROCEDURE GetMealByName  @name NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.id,
        m.name,
        m.category,
        m.area,
        m.instructions,
        m.image,
        m.video,
        m.source,

        -- Ingredients as CSV
        --STUFF בעצם מוחק את הפסיק הראשון שנוצר
        STUFF((
            SELECT ',' + i.ingredientName --אנחנו מייצרים פלטים עם פסיק לפני כל מרכיב
            FROM IngredientTable i
            WHERE i.mealId = m.id
            FOR XML PATH(''), TYPE --  מאחד את כל הפלטים לשורה אחת-מחרוזת
        ).value('.', 'nvarchar(max)'), 1, 1, '') AS ingredients

    FROM MealsTable m
    where LOWER(m.name) like N'%' +LOWER(@name) + N'%'
    ORDER BY m.name
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	deletes a selected meal
-- =============================================
CREATE OR ALTER PROCEDURE DeleteMeal  @id int
AS
BEGIN
    delete from MealsTable
    where id=@id
     -- מחזיר כמה שורות נמחקו (0/1)
    SELECT @@ROWCOUNT AS Effected;
END
GO


--------------------------------------Users------------------------------------
-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	Insert user (register)
-- =============================================
CREATE OR ALTER PROCEDURE RegisterUser
    @name NVARCHAR(255),
    @email VARCHAR(255),
    @password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.UsersTable WHERE email = @email)
        RETURN;  -- לא מחזירים כלום => בשרת נקבל null

    INSERT INTO dbo.UsersTable ([name], [email], [password], [active])
    VALUES (@name, @email, @password, 1);

    DECLARE @newId INT = CAST(SCOPE_IDENTITY() AS INT);

    SELECT
        @newId AS id,
        @name  AS [name],
        @email AS email,
        CAST(1 AS bit) AS active;
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	Returns users info (Login)
-- =============================================
CREATE OR ALTER PROCEDURE LoginUser 
    @email VARCHAR(255),
    @password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Top 1
        id,
        [name],
        email,
        CAST([active] AS bit) AS active
    FROM UsersTable
    where email=@email and [password]=@password and [active] = 1;
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	SP for adding a meal to UsersMeals Create a row in UsersMeals table with the id of the user and the id of the meal.
                --The SP also handle inserting the ingredients into the Ingredient Table.
                -- Ingredients exist for all meals loaded initially; new meals use InsertMealAndAddToUser which inserts ingredients.
-- =============================================
CREATE OR ALTER PROCEDURE AddMealToUser
    @userId INT,
    @mealId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- אם כבר קיים - לא להכניס שוב
    IF EXISTS (
        SELECT 1
        FROM dbo.UsersMealsTable
        WHERE userId = @userId AND mealId = @mealId
    )
    BEGIN
        SELECT 0 AS Effected;
        RETURN;
    END

    INSERT INTO dbo.UsersMealsTable (userId, mealId)
    VALUES (@userId, @mealId);

    SELECT 1 AS Effected;
END
GO

-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	handles the option of adding a NEW meal and connect to a user
-- =============================================
CREATE OR ALTER PROCEDURE InsertMealAndAddToUser
    @userId INT,
    @name NVARCHAR(255),
    @category VARCHAR(100) = NULL,
    @area VARCHAR(100) = NULL,
    @instructions NVARCHAR(MAX) = NULL,
    @image VARCHAR(500) = NULL,
    @video VARCHAR(500) = NULL,
    @source VARCHAR(500) = NULL,
    @ingredients NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        IF (@ingredients IS NULL OR LTRIM(RTRIM(@ingredients)) = '')
            THROW 50001, 'Ingredients are required', 1;

        -- 1) Insert meal
        INSERT INTO dbo.MealsTable ([name], [category], [area], [instructions], [image], [video], [source])
        VALUES (@name, @category, @area, @instructions, @image, @video, @source);

        DECLARE @mealId INT = CAST(SCOPE_IDENTITY() AS INT);

        -- 2) Insert ingredients
        ;WITH x AS
        (
            SELECT LTRIM(RTRIM(T.c.value('.', 'nvarchar(255)'))) AS ingredient
            FROM (
                SELECT CAST(
                    '<i>' + REPLACE(ISNULL(@ingredients, N''), ',', '</i><i>') + '</i>'
                    AS XML
                ) AS xm
            ) A
            CROSS APPLY A.xm.nodes('/i') T(c)
        )
        INSERT INTO dbo.IngredientTable (mealId, ingredientName)
        SELECT DISTINCT @mealId, ingredient
        FROM x
        WHERE ingredient <> N'';

        -- 3) Link to user (UsersMeals)
        INSERT INTO dbo.UsersMealsTable (userId, mealId)
        VALUES (@userId, @mealId);

        COMMIT TRAN;

        -- return the new id
        SELECT @mealId AS mealId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO


-- =============================================
-- Author:		Sapir Persin
-- Create date: 10-01-2026
-- Description:	 receive meals only for a specific user
-- =============================================
CREATE OR ALTER PROCEDURE GetUserMeals
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.id,
        m.name,
        m.category,
        m.area,
        m.instructions,
        m.image,
        m.video,
        m.source,

        STUFF((
            SELECT ',' + i.ingredientName
            FROM IngredientTable i
            WHERE i.mealId = m.id
            FOR XML PATH(''), TYPE
        ).value('.', 'nvarchar(max)'), 1, 1, '') AS ingredients

    FROM UsersMealsTable um
    JOIN MealsTable m ON m.id = um.mealId
    WHERE um.userId = @userId
    ORDER BY m.name;
END
GO

-- =============================================
-- Author:		Sapir Persin
-- Create date: 11-01-2026
-- Description:	allow to edit the user's info
-- =============================================
CREATE OR ALTER PROCEDURE UpdateUserProfile
    @id INT,
    @name NVARCHAR(255),
    @email VARCHAR(255),
    @password NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- נבדוק שהאימייל שהמשתמש רוצה לעדכן אליו לא כבר שמור במערכת
    IF EXISTS (SELECT 1 FROM dbo.UsersTable WHERE email = @email AND id <> @id)
    BEGIN
        -- אם המייל החדש כבר קיים במערכת - לא נמשיך לעדכן את הפרטים.
        RETURN;
    END

    -- המשתמש לא חיב לעדכן את הסיסמה שלו, אם הוא שלח את העדכון עם סיסמה ריקה - 
    --מעדכן את השם והמייל לפי מה שהיה בשדות בעת שליחת הטופס ומשאיר את הסיסמה כמו שהיא .
    IF (@password IS NULL OR LTRIM(RTRIM(@password)) = '')
    BEGIN
        UPDATE dbo.UsersTable
        SET [name] = @name,
            [email] = @email
        WHERE id = @id;
    END
    ELSE -- אם הסיסמה לא ריקה
    BEGIN
        UPDATE dbo.UsersTable
        SET [name] = @name,
            [email] = @email,
            [password] = @password -- עדכון גם של הסיסמה
        WHERE id = @id;
    END

    SELECT TOP 1
        id,
        [name],
        email,
        CAST([active] AS bit) AS active -- מוודא שהמשתמש מוגדר כפעיל
    FROM dbo.UsersTable
    WHERE id = @id AND [active] = 1;
END
GO

-- =============================================
-- Author:		Sapir Persin
-- Create date: 11-01-2026
-- Description:	brings all the ingredient(to the filter part)
-- =============================================
CREATE OR ALTER PROCEDURE GetAllIngredients
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT ingredientName
    FROM dbo.IngredientTable
    WHERE ingredientName IS NOT NULL AND LTRIM(RTRIM(ingredientName)) <> ''
    ORDER BY ingredientName;
END
GO

-- =============================================
-- Author:		Sapir Persin
-- Create date: 11-01-2026
-- Description:	the filter by ingredient handle
-- =============================================
CREATE OR ALTER PROCEDURE GetMealsByIngredients
    @ingredients NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Wanted AS (
        SELECT LTRIM(RTRIM(T.c.value('.', 'nvarchar(255)'))) AS ingredient
        FROM (
            SELECT CAST('<i>' + REPLACE(ISNULL(@ingredients, N''), ',', '</i><i>') + '</i>' AS XML) AS xm
        ) A
        CROSS APPLY A.xm.nodes('/i') T(c)
        WHERE LTRIM(RTRIM(T.c.value('.', 'nvarchar(255)'))) <> N''
    )
    SELECT
        m.id, m.name, m.category, m.area, m.instructions, m.image, m.video, m.source,
        STUFF((
            SELECT ',' + i.ingredientName
            FROM IngredientTable i
            WHERE i.mealId = m.id
            FOR XML PATH(''), TYPE
        ).value('.', 'nvarchar(max)'), 1, 1, '') AS ingredients
    FROM MealsTable m
    WHERE m.id IN (
        SELECT i.mealId
        FROM IngredientTable i
        JOIN Wanted w ON LOWER(i.ingredientName) = LOWER(w.ingredient)
        GROUP BY i.mealId
        HAVING COUNT(DISTINCT LOWER(i.ingredientName)) = (SELECT COUNT(*) FROM Wanted)
    )
    ORDER BY m.name;
END
GO

-- =============================================
-- Author:		Sapir Persin
-- Create date: 11-01-2026
-- Description:	removes a meal from my cart only
-- =============================================
CREATE OR ALTER PROCEDURE RemoveMealFromUser
    @userId INT,
    @mealId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.UsersMealsTable
    WHERE userId = @userId AND mealId = @mealId;

    SELECT @@ROWCOUNT AS Effected;
END
GO
