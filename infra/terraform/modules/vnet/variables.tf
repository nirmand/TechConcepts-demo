variable "name" { type = string }
variable "address_space" { type = list(string) }
variable "location" { type = string }
variable "resource_group_name" { type = string }
variable "tags" { type = map(string) }

variable "subnets" {
  description = "List of subnet objects (name and address_prefixes required; other fields optional)."
  type = list(object({
    name                                 = string
    address_prefixes                     = list(string)
    default_outbound_access_enabled      = optional(bool)
    delegation                           = optional(list(object({
      name             = string
      service_delegation = optional(list(object({
        name    = string
        actions = list(string)
      })))
    })))
    private_endpoint_network_policies    = optional(string)
    private_link_service_network_policies_enabled = optional(bool)
    route_table_id                       = optional(string)
    security_group                       = optional(string)
    service_endpoint_policy_ids          = optional(list(string))
    service_endpoints                    = optional(list(string))
  }))
  default = []
}
