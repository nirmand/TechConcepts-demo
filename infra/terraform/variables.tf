variable "location" {
  type    = string
  default = "westeurope"
}

variable "resource_group_name" {
  type = string
}

variable "tags" {
  type    = map(string)
  default = {}
}

variable "log_analytics_name" { type = string }
variable "app_insights_name" { type = string }
variable "vnet_name" { type = string }
variable "vnet_address_space" { type = list(string) }
variable "sql_server_name" { type = string }
variable "sql_admin_username" { type = string }
variable "sql_admin_password" { type = string }
variable "sql_databases" { type = list(string) }
variable "app_service_name" { type = string }
variable "app_service_plan_name" { type = string }
variable "private_endpoint_name" { type = string }
variable "private_dns_zone_id" { type = string }
variable "subscription_id" { type = string }
variable "subnets" {
  type = list(object({
    name             = string
    address_prefixes = list(string)
    delegation       = optional(list(object({
      name             = string
      service_delegation = optional(list(object({
        name    = string
        actions = list(string)
      })))
    })))
  }))
  default = []
}
