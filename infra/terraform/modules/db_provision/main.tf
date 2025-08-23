resource "null_resource" "run_sql" {
  provisioner "local-exec" {
    command = <<EOT
az account set --subscription ${var.subscription_id}
# Get access token for Azure SQL
ACCESS_TOKEN=$(az account get-access-token --resource https://database.windows.net/ --query accessToken -o tsv)

# Run the SQL script against each database
for DB in ${join(" ", var.databases)}; do
  echo "Running SQL on $DB"
  sqlcmd -S ${var.server_fqdn} -d $DB -G -U ${var.admin_user} -P ${var.admin_password} -i ${var.sql_script_path}
done
EOT
    interpreter = ["bash", "-c"]
  }

  triggers = {
    databases = join(",", var.databases)
    script    = filebase64sha256(var.sql_script_path)
  }
}
