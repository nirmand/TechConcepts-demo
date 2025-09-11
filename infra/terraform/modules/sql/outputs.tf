output "server_fqdn" {
  value = azurerm_mssql_server.sql.fully_qualified_domain_name
}

output "server_id" {
  value = azurerm_mssql_server.sql.id
}

output "database_ids" {
  value = { for k, v in azurerm_mssql_database.db : k => v.id }
}
