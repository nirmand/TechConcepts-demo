-- Run this T-SQL as an Azure AD admin on each target database (e.g., 'products-db')
-- Replace <managed_identity_client_id> with the App Service principal id (object id) and <user_name> appropriately.

-- Connect to the database (e.g., products-db)

-- CREATE USER [appsvc_mi] FROM EXTERNAL PROVIDER;

-- ALTER ROLE db_datareader ADD MEMBER [appsvc_mi];
-- ALTER ROLE db_datawriter ADD MEMBER [appsvc_mi];
-- ALTER ROLE db_ddladmin ADD MEMBER [appsvc_mi];

-- Note: For a user mapped to an Azure AD principal, you typically use 'CREATE USER [name] FROM EXTERNAL PROVIDER;'.
-- After running this, the App Service's managed identity with appropriate AAD authentication can connect to the DB using Azure AD auth.
