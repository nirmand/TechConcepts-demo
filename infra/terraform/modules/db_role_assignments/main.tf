resource "azurerm_role_assignment" "db_role" {
  for_each = var.database_ids

  scope                = each.value
  role_definition_name = var.role_definition_name
  principal_id         = var.principal_id
}
