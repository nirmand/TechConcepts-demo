resource "azurerm_mssql_server" "sql" {
  name                = var.server_name
  resource_group_name = var.resource_group_name
  location            = var.location
  administrator_login = var.administrator_login
  administrator_login_password = var.administrator_password
  version             = "12.0"
  tags                = var.tags
}

resource "azurerm_mssql_database" "db" {
  for_each            = toset(var.databases)
  name                = each.value
  server_id           = azurerm_mssql_server.sql.id
}
