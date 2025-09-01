output "vnet_id" {
  value = azurerm_virtual_network.vnet.id
}

output "private_endpoint_subnet_id" {
  value       = try(azurerm_subnet.subnet["PrivateEndpoint-subnet"].id, null)
  description = "ID of 'PrivateEndpoint-subnet' if present; null if not created"
}
