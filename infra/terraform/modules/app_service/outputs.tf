output "default_hostname" {
  value = azurerm_linux_web_app.app.default_hostname
}

output "app_service_plan_id" {
  value = azurerm_service_plan.plan.id
}

output "identity_principal_id" {
  value = try(azurerm_linux_web_app.app.identity[0].principal_id, null)
}
