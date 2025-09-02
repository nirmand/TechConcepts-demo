variable "name" { type = string }
variable "address_space" { type = list(string) }
variable "location" { type = string }
variable "resource_group_name" { type = string }
variable "tags" { type = map(string) }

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