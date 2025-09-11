subscription_id     = "b97a9d60-ce8d-4626-aa99-1788170797d4"
resource_group_name = "techconcepts-rg-staging"
location            = "swedencentral"
tags = {
  environment = "staging"
}

log_analytics_name        = "DefaultWorkspace-a9aa8d98-fa1c-9173-cd14-1457011482d1-SEC"
app_insights_name         = "TechConcept-AppInsights-Staging"
sql_server_name           = "techconcepts-staging"
sql_admin_username        = "sqladminuser"
sql_admin_password        = "ChangeMe123!"
sql_databases             = ["products-db", "master"]
app_service_name          = "ProductStagingAPI"
app_service_plan_name     = "ProductStaging"
private_endpoint_name     = "techconcepts-staging-endpoint"
private_dns_zone_id       = "<privatednszone-resource-id>"
vnet_name                 = "productcatalog-vnet"
vnet_address_space        = ["10.0.0.0/16"]

subnets = [
  { name = "default", address_prefixes = ["10.0.0.0/24"] },
  {
    name = "ProductCatalog-subnet"
    address_prefixes = ["10.0.1.0/24"]
    delegation = [
      {
        name = "Microsoft.Web/serverFarms"
        service_delegation = [
          {
            name = "Microsoft.Web/serverFarms"
            actions = ["Microsoft.Network/virtualNetworks/subnets/action"]
          }
        ]
      }
    ]
  },
  { name = "PrivateEndpoint-subnet", address_prefixes = ["10.0.2.0/24"], private_endpoint_network_policies = "Disabled" }
]