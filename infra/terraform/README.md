Enterprise Terraform layout for TechConcepts

Purpose
- Minimal, reusable Terraform layout to manage Azure resources for multiple environments (dev/prod).
- Uses small modules so resources can be reused across subscriptions/resource groups.

Structure
- modules/: reusable resource modules (vnet, sql, app_service, app_insights, log_analytics, private_endpoint)
- environments/: per-environment tfvars files and optional backend config
- providers.tf, main.tf, variables.tf, outputs.tf: root configuration
- backend.tf.example: example for azurerm remote state backend

Quick start (local)
1. Copy `backend.tf.example` -> `backend.tf` and fill backend settings (storage_account_name, container_name, key, resource_group_name, subscription_id) OR skip to use local backend.
2. terraform init
3. terraform plan -var-file=environments/dev/terraform.tfvars
4. terraform apply -var-file=environments/dev/terraform.tfvars

GitHub Actions
- Use the included pattern: configure `AZURE_SUBSCRIPTION_ID`, `ARM_CLIENT_ID`, `ARM_CLIENT_SECRET`, `ARM_TENANT_ID` secrets and run `terraform init`/`plan`/`apply` from the workflow.

Notes
- This layout is intentionally minimal. Add remote state, locking, drift detection, and more granular modules as you iterate.
