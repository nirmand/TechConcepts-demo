terraform {
  backend "azurerm" {
    resource_group_name  = "TechConcepts-IaC"
    storage_account_name = "techconceptsiacstate"
    container_name       = "tf-staging-iac"
    key                  = "techconcepts-staging.tfstate"
    subscription_id      = "b97a9d60-ce8d-4626-aa99-1788170797d4"
  }
}
