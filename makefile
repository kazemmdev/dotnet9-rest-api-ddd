.DEFAULT_GOAL := compose

DIR			= $(shell pwd)
CONTAINERS 	= $(shell docker ps -aq)

.PHONY: compose
compose: ## Run the app with docker
	- @echo "Run the app with docker..."
	- docker stop $(CONTAINERS) && docker rm $(CONTAINERS)
	- docker compose down --remove-orphans && docker compose up --build -d
	- dotnet watch --project StudentApi.csproj run