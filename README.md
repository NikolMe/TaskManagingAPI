Before running the application, you must start the PostgreSQL database container.
Use the following command:

`podman run -d --name todo-db-container -e POSTGRES_DB=TodoDatabase -e POSTGRES_USER=myuser -e POSTGRES_PASSWORD=mypassword -p 5432:5432 -v store_pgdata:/var/lib/postgresql docker.io/library/postgres:latest
b9f654f6823be5e80bb9144605f8c14f342785ab4fd4b001e8a491d07b398182`

The database includes the following predefined users for testing: 7e2b1c7a-2e2a-4c7e-9b6a-8e3f2a1b4c5d, 7e2b1c7a-2e2a-4c7e-9b6a-8e3f2a1b4c5d, 9a1b2c3d-4e5f-6a7b-8c9d-0e1f2a3b4c5d
