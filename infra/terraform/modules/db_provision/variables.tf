variable "subscription_id" { type = string }
variable "server_fqdn" { type = string }
variable "admin_user" { type = string }
variable "admin_password" { type = string }
variable "databases" { type = list(string) }
variable "sql_script_path" { type = string }
