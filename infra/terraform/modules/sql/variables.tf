variable "server_name" { type = string }
variable "administrator_login" { type = string }
variable "administrator_password" { type = string }
variable "location" { type = string }
variable "resource_group_name" { type = string }
variable "databases" { type = list(string) }
variable "tags" { type = map(string) }
