resource "azurerm_virtual_network" "vnet" {
  name                = var.name
  address_space       = var.address_space
  location            = var.location
  resource_group_name = var.resource_group_name
  tags                = var.tags
}

resource "azurerm_subnet" "subnet" {
  for_each = { for s in var.subnets : s["name"] => s }

  name                 = each.key
  resource_group_name  = var.resource_group_name
  virtual_network_name = azurerm_virtual_network.vnet.name
  address_prefixes     = lookup(each.value, "address_prefixes", [])

  dynamic "delegation" {
    for_each = lookup(each.value, "delegation", null)!= null ? [lookup(each.value, "delegation")] : []
    content {
      name = delegation.value.name
      dynamic "service_delegation" {
        for_each = lookup(delegation.value, "service_delegation")
        content {
          name    = service_delegation.value.name
          actions = lookup(service_delegation.value, "actions", [])
        }
      }      
    }
  }  
}
