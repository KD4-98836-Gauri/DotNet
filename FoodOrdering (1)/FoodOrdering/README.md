# Food Ordering System
Swapnil Kailas Mohim | 260840820098 | Sunbeam Karad
PGCP-AC | .NET case study

## Run in Visual Studio

1. Extract the folder under `D:\CDAC\MyGit\DotNet\Case_Study_Food_Ordering` or any writable folder.
2. Open `FoodOrdering.slnx` in Visual Studio with .NET 10 and SQL Server Express LocalDB installed. Allow NuGet restore on the first build.
3. Press **Ctrl+F5**. Accept the local ASP.NET Core development certificate if prompted. The HTTPS profile opens `https://localhost:7167/menu.html`. Use View JSON to open the original API at `/food/menu`.

Four sample dishes include generated JPG images in wwwroot/foodImages. Startup adds missing dishes and fills blank image filenames for matching names. Existing uploaded photos and prices are preserved. No SQL import is required. The preview is read-only. Use Postman to place orders.

The app uses Windows authentication and `(localdb)\MSSQLLocalDB`. EF Core creates `onlinefoodordering_db` and the four tables on first launch. The SQL file is an optional alternative for an empty database. No scaffolding command is needed.

If an earlier version of this database has columns such as `image`, `odate` or `total_amount`, stop the app. In FoodOrdering/appsettings.json change just `Database=onlinefoodordering_db` to `Database=onlinefoodordering_db_260840820098` and run again. This leaves the previous database intact. If LocalDB is missing, install it with Visual Studio Installer or set Server to your installed SQL Server instance.

## Test in Postman

Import `FoodOrdering.postman_collection.json`. Use the example account only. Send requests 1–8 in order. Signin saves the bearer token and Add food saves the food ID. To upload an image, enable the image row in request 5 under Body > form-data and select a JPG, PNG or WebP up to 5 MB. Open `https://localhost:7167/foodImages/<imageFilename>` using the returned filename.

Two pizzas at Rs 250 each should total Rs 500. Check My orders before request 9, which deletes the signed-in test user and their orders. Menu items remain. If the test email exists, sign in or change the email collection variable. After restarting the app, sign in again because the local JWT signing key changes. A fixed key can be supplied through the Jwt__Key environment variable.

For Visual Studio's HTTP editor, open FoodOrdering/FoodOrdering.http. Paste the token from signin into @token and set @fid to the food ID from the menu. The HTTP example adds food without an image.

## Code walkthrough

- Program.cs registers the database context, JWT authentication, authorization and static files.
- UserController hashes passwords with BCrypt. The signed token contains the user ID.
- FoodController stores a unique image filename in Food. The public menu requires no token.
- OrdersController reads prices from Food and saves the order and its details together. It accepts quantity or Qty. The history query filters on the user ID from the token.
- Models contains the EF Core entities, AppDbContext and result helpers. DTOs contains the request classes.
