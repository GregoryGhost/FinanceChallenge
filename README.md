# FinanceChallenge

## How to run
Open a terminal in the root solution folder. Run the docker compose file:
>docker compose --env-file ./Configs/Envs/dev.env build

>docker compose --env-file ./Configs/Envs/dev.env up

## How to run migrations
You have to run this commands from the FinanceChallenge solution folder.

## Run migrations for the Auth service
> dotnet ef migrations add InitialCreate --project FinanceChallenge.API.Auth.MigrationService --startup-project FinanceChallenge.API.Auth.MigrationService --output-dir Migrations

## Run migration for the Finance service
>dotnet ef migrations add InitialCreate --project FinanceChallenge.API.Finance.MigrationService --startup-project FinanceChallenge.API.Finance.MigrationService --output-dir Migrations