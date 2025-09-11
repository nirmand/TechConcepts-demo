locals {
  common_tags = merge({ project = "TechConcepts" }, var.tags)
}

# module "log_analytics" {
#   source              = "./modules/log_analytics"
#   name                = var.log_analytics_name
#   location            = var.location
#   resource_group_name = var.resource_group_name
#   tags                = local.common_tags
# }

# module "app_insights" {
#   source              = "./modules/app_insights"
#   name                = var.app_insights_name
#   location            = var.location
#   resource_group_name = var.resource_group_name
#   tags                = local.common_tags
# }

module "vnet" {
  source              = "./modules/vnet"
  name                = var.vnet_name
  location            = var.location
  resource_group_name = var.resource_group_name
  address_space       = var.vnet_address_space
  tags                = local.common_tags
  subnets             = var.subnets
}

# module "private_dns" {
#   source              = "./modules/private_dns"
#   name                = "privatelink.database.windows.net"
#   resource_group_name = var.resource_group_name
#   vnet_id             = module.vnet.vnet_id
#   location            = var.location
#   tags                = local.common_tags
# }

# module "sql" {
#   source              = "./modules/sql"
#   server_name         = var.sql_server_name
#   administrator_login    = var.sql_admin_username
#   administrator_password = var.sql_admin_password
#   location            = var.location
#   resource_group_name = var.resource_group_name
#   databases           = var.sql_databases
#   tags                = local.common_tags
# }

module "app_service" {
  source              = "./modules/app_service"
  name                = var.app_service_name
  plan_name           = var.app_service_plan_name
  location            = var.location
  resource_group_name = var.resource_group_name
  tags                = local.common_tags
}

# module "db_role_assignments" {
#   source = "./modules/db_role_assignments"

#   database_ids = module.sql.database_ids
#   principal_id = module.app_service.identity_principal_id
#   role_definition_name = "SQL DB Contributor"
# }

# module "db_provision" {
#   source = "./modules/db_provision"

#   subscription_id = var.subscription_id
#   server_fqdn      = module.sql.server_fqdn
#   admin_user       = var.sql_admin_username
#   admin_password   = var.sql_admin_password
#   databases        = var.sql_databases
#   sql_script_path  = "${path.module}/scripts/create-contained-user-and-grants.sql"
# }

# // DB role grants are database-level and require creating a contained
# // database user for the App Service managed identity and running
# // T-SQL to add it to db_datareader/db_datawriter/db_ddladmin. See
# // `scripts/create-contained-user-and-grants.sql` for the commands and
# // run them as an Azure AD admin against each database.

# module "private_endpoint" {
#   source              = "./modules/private_endpoint"
#   name                = var.private_endpoint_name
#   location            = var.location
#   resource_group_name = var.resource_group_name
#   subnet_id           = module.vnet.private_endpoint_subnet_id
#   private_dns_zone_id = module.private_dns.private_dns_zone_id
#   target_resource_id  = module.sql.server_id
#   subresource_names   = ["sqlServer"]
#   tags                = local.common_tags
# }
