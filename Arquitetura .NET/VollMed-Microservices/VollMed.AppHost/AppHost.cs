var builder = DistributedApplication.CreateBuilder(args);

builder.AddKubernetesEnvironment("k8s");

// keycloak + postgres
var pgUsername = builder.AddParameter("pgUsername", "keycloak");
var pgPassword = builder.AddParameter("pgPassword", "password");

var postgres = builder
    .AddPostgres("postgres", port: 5432, userName: pgUsername, password: pgPassword)
    .WithImageTag("15")
    .WithEnvironment("POSTGRES_DB", "keycloak")
    .WithDataVolume("keycloak-pgdata")
    .WithLifetime(ContainerLifetime.Persistent);

var keycloakDb = postgres.AddDatabase("keycloakDB");

// Ajuste do upgrade para Aspire 13.6: o Keycloak passou a usar o certificado de
// desenvolvimento e a porta 8080 virou HTTPS. O curso (Gateway e console admin)
// usa http://localhost:8080, então o HTTPS automático é desligado.
// WithoutHttpsCertificate ainda é experimental no Aspire (ASPIRECERTIFICATES001).
#pragma warning disable ASPIRECERTIFICATES001
var keycloak = builder.AddKeycloak("keycloak", port: 8080)
    .WithoutHttpsCertificate()
    .WithEnvironment("KC_DB", "postgres")
    .WithEnvironment("KC_DB_URL", $"jdbc:postgresql://postgres:5432/keycloakDB")
    .WithEnvironment("KC_DB_USERNAME", "keycloak")
    .WithEnvironment("KC_DB_PASSWORD", "password")
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin")
    .WithDataVolume("keycloak-pgdata")
    .WaitFor(postgres);
#pragma warning restore ASPIRECERTIFICATES001

// sqlserver
var sqlServer = builder
    .AddSqlServer("sqlserver")
    .WithImageTag("2022-latest")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var consultasDB = sqlServer.AddDatabase("consultasDB");
var medicosDB = sqlServer.AddDatabase("medicosDB");
var pacientesDB = sqlServer.AddDatabase("pacientesDB");

// rabbitmq
var rabbitMQ = builder
    .AddRabbitMQ("rabbitmq", port: 5672)
    .WithManagementPlugin(port: 15672);

// apis
var apiConsultas = builder.AddProject<Projects.VollMed_Consultas>("vollmed-consultas")
    .WithReference(consultasDB)
    .WithReference(rabbitMQ);

var apiMedicos = builder.AddProject<Projects.VollMed_Medicos>("vollmed-medicos")
    .WithReference(medicosDB);

var apiPacientes = builder.AddProject<Projects.VollMed_Pacientes>("vollmed-pacientes")
    .WithReference(pacientesDB)
    .WithReference(rabbitMQ);

// gateway
builder.AddProject<Projects.VollMed_Gateway>("vollmed-gateway")
    .WithReference(apiConsultas)
    .WithReference(apiPacientes)
    .WithReference(apiMedicos)
    .WithReference(keycloak);

builder.Build().Run();
