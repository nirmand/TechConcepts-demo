# output "vnet_id" {
#   value = module.vnet.vnet_id
# }

# output "sql_server_fqdn" {
#   value = module.sql.server_fqdn
# }

output "app_service_default_host_name" {
  value = module.app_service.default_hostname
}