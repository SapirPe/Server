-- Meals
CREATE TABLE [MealsTable] (
	[id] int IDENTITY (1, 1) NOT NULL primary key,
    [name] nvarchar (255) NOT NULL ,
    [category] varchar (100) ,
    [area] varchar (100),
	[instructions] nvarchar (max) ,
    [image] varchar (500),
    [video] varchar (500),
	[source] varchar (500)
);


-- Ingredients (one row per ingredient per meal)
CREATE TABLE [IngredientTable] (
	[mealId] int NOT NULL, 
	[ingredientName] nvarchar (255)NOT NULL,

    CONSTRAINT PK_Ingredient PRIMARY KEY (mealId, ingredientName),
    CONSTRAINT FK_Ingredient_Meals FOREIGN KEY (mealId) REFERENCES MealsTable(id) ON DELETE CASCADE
);

-- User
CREATE TABLE [UsersTable] (
	[id] int IDENTITY (1, 1) primary key NOT NULL ,
    [name] nvarchar (255) NOT NULL ,
    [email] varchar (255) unique NOT NULL ,
    [password] nvarchar (255) NOT NULL ,
	[active] bit default 1 not null
);


-- Meal to a User
CREATE TABLE [UsersMealsTable] (
	[userId] int NOT NULL ,
	[mealId] int NOT NULL ,

    CONSTRAINT PK_UsersMealsTable primary key (userId,mealId),

    CONSTRAINT FK_UsersMeals_Users FOREIGN KEY (userId) REFERENCES UsersTable(id) ON DELETE CASCADE,
    CONSTRAINT FK_UsersMeals_Meals FOREIGN KEY (mealId) REFERENCES MealsTable(id) ON DELETE CASCADE
);





--DROP TABLE IF EXISTS [UsersMealsTable];
--DROP TABLE IF EXISTS [IngredientTable];
--DROP TABLE IF EXISTS [MealsTable];
--DROP TABLE IF EXISTS [UsersTable];



